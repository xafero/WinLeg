using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using WinLeg.Lib;

// ReSharper disable PossibleNullReferenceException

// ReSharper disable LocalizableElement

namespace WinLeg
{
    internal static class Updater
    {
        private static string TempDir => Path.Combine(Path.GetTempPath(), "WinLeg");

        public static void RunUpdateHelper(string[] args)
        {
            try
            {
                var pid = int.Parse(args[1]);
                var zip = args[2];
                var installDir = args[3];
                var exePath = args[4];
                Log("Helper started for pid " + pid + ", zip " + zip);

                WaitForExit(pid, TimeSpan.FromSeconds(10));

                var sevenZip = FindSevenZip();
                if (sevenZip == null)
                {
                    Log("7z.exe not found, aborting update.");
                    return;
                }

                var psi = new ProcessStartInfo
                {
                    FileName = sevenZip,
                    Arguments = ProcTool.BuildArgs(new List<string>
                    {
                        "x", "-y", "-o" + installDir, zip
                    }),
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                using (var process = Process.Start(psi))
                {
                    process?.WaitForExit();
                    Log("7z exited with code " + process?.ExitCode);
                    if (process?.ExitCode != 0 || !File.Exists(exePath))
                    {
                        Log("Extraction failed, not starting new version.");
                        return;
                    }
                }

                var newVer = new ProcessStartInfo
                {
                    FileName = exePath, WorkingDirectory = installDir, UseShellExecute = true
                };
                Process.Start(newVer);
                Log("New version started.");
                File.Delete(zip);
            }
            catch (Exception ex)
            {
                Log("Helper failed: " + ex);
            }
        }

        public static void StartUpdate(string url, string sha256)
        {
            if (string.IsNullOrEmpty(url))
            {
                throw new InvalidOperationException("Update URL is required!");
            }

            Directory.CreateDirectory(TempDir);
            var zip = Path.Combine(TempDir, "update.7z");
            Download(url, zip);

            if (!string.IsNullOrEmpty(sha256) && !Sha256(zip).Equals(sha256, StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(zip);
                throw new InvalidOperationException("Update checksum mismatch!");
            }

            var helper = Path.Combine(TempDir, "WinLeg.Update.exe");
            var modName = Process.GetCurrentProcess().MainModule?.FileName ?? "WinLeg.exe";
            File.Copy(modName, helper, true);

            var installDir = AppDomain.CurrentDomain.BaseDirectory;
            foreach (var dll in new[] { "WinLeg.Lib.dll", "WinLeg.Common.dll", "Newtonsoft.Json.dll", "WinLeg.exe.config" })
            {
                var source = Path.Combine(installDir, dll);
                if (File.Exists(source))
                {
                    File.Copy(source, Path.Combine(TempDir, dll), true);
                }
            }
            var psi = new ProcessStartInfo
            {
                FileName = helper,
                Arguments = ProcTool.BuildArgs(new List<string>
                {
                    "--update",
                    Process.GetCurrentProcess().Id.ToString(),
                    zip,
                    installDir,
                    Path.Combine(installDir, "WinLeg.exe")
                }),
                UseShellExecute = true
            };
            Process.Start(psi);
        }

        private static void Download(string url, string destination)
        {
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.Timeout = 30000;
            request.ReadWriteTimeout = 30000;
            request.UserAgent = "WinLeg";
            using (var response = (HttpWebResponse)request.GetResponse())
            using (var source = response.GetResponseStream())
            using (var target = new FileStream(destination, FileMode.Create, FileAccess.Write))
            {
                var buffer = new byte[8192];
                int read;
                while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
                {
                    target.Write(buffer, 0, read);
                }
            }
        }

        private static string Sha256(string path)
        {
            using (var sha = SHA256.Create())
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                var hash = sha.ComputeHash(stream);
                var builder = new StringBuilder(hash.Length * 2);
                foreach (var b in hash)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private static string FindSevenZip()
        {
            var path = Environment.GetEnvironmentVariable("PATH");
            if (path != null)
            {
                foreach (var dir in path.Split(Path.PathSeparator))
                {
                    var candidate = Path.Combine(dir, "7z.exe");
                    if (File.Exists(candidate)) return candidate;
                }
            }
            foreach (var candidate in new[]
                     {
                         @"C:\Program Files\7-Zip\7z.exe",
                         @"C:\Program Files (x86)\7-Zip\7z.exe"
                     })
            {
                if (File.Exists(candidate)) return candidate;
            }
            return null;
        }

        private static void WaitForExit(int pid, TimeSpan timeout)
        {
            var deadline = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < deadline)
            {
                try
                {
                    using (var process = Process.GetProcessById(pid))
                    {
                        if (process.HasExited) return;
                    }
                }
                catch (ArgumentException)
                {
                    return;
                }
                Thread.Sleep(200);
            }
        }

        private static void Log(string message)
        {
            try
            {
                if (!Directory.Exists(TempDir)) Directory.CreateDirectory(TempDir);
                File.AppendAllText(Path.Combine(TempDir, "update.log"),
                    DateTime.Now + "  " + message + Environment.NewLine);
            }
            catch (Exception)
            {
                Console.Error.WriteLine(message);
            }
        }
    }
}