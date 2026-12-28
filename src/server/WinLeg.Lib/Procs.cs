using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using WinLeg.Common.Responses;
using static WinLeg.Lib.User32;

namespace WinLeg.Lib
{
    public static class Procs
    {
        public static List<ProcInfo> FindProcesses(string name, int? pid, long? handle, int? age)
        {
            var result = new List<ProcInfo>();
            foreach (var proc in Process.GetProcesses())
            {
                try
                {
                    if (pid.HasValue && proc.Id != pid.Value)
                    {
                        continue;
                    }
                    if (!string.IsNullOrEmpty(name) && !WildcardMatch(proc.ProcessName, name))
                    {
                        continue;
                    }
                    var hwnd = proc.MainWindowHandle.ToInt64();
                    if (handle.HasValue && hwnd != handle.Value)
                    {
                        continue;
                    }
                    var ageMinutes = 0.0;
                    try
                    {
                        ageMinutes = (DateTime.Now - proc.StartTime).TotalMinutes;
                    }
                    catch (Exception)
                    {
                        // Ignore!
                    }
                    if (age.HasValue && ageMinutes > age.Value)
                    {
                        continue;
                    }
                    var title = string.Empty;
                    if (hwnd != 0)
                    {
                        var buffer = new StringBuilder(256);
                        GetWindowText(new IntPtr(hwnd), buffer, buffer.Capacity);
                        title = buffer.ToString();
                    }
                    result.Add(new ProcInfo
                    {
                        P = proc.Id,
                        N = proc.ProcessName,
                        E = SafeMainModule(proc),
                        H = hwnd,
                        T = title,
                        A = ageMinutes,
                        W = SafeWorkingSet(proc)
                    });
                }
                catch (Exception)
                {
                    // Just ignore!
                }
                finally
                {
                    proc.Dispose();
                }
            }
            return result;
        }

        public static int StartProcess(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new InvalidOperationException("Missing process path!");
            }
            var proc = Process.Start(path);
            if (proc == null)
            {
                throw new InvalidOperationException("Failed to start process: " + path);
            }
            var id = proc.Id;
            proc.Dispose();
            return id;
        }

        public static bool KillProcess(int pid)
        {
            var proc = Process.GetProcessById(pid);
            proc.Kill();
            proc.WaitForExit(5000);
            proc.Dispose();
            return true;
        }

        public static RunResult RunProcess(string path, string[] args, string workingDir, int? timeoutMs, int? maxLines)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new InvalidOperationException("Missing process path!");
            }
            var lines = new List<string>();
            var psi = new ProcessStartInfo
            {
                FileName = path,
                Arguments = ProcTool.BuildArgs(new List<string>(args ?? new string[0])),
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            if (!string.IsNullOrEmpty(workingDir))
            {
                psi.WorkingDirectory = workingDir;
            }
            using (var proc = new Process())
            {
                proc.StartInfo = psi;
                proc.EnableRaisingEvents = true;
                proc.OutputDataReceived += delegate(object sender, DataReceivedEventArgs e)
                {
                    AddLine(lines, e.Data, maxLines);
                };
                proc.ErrorDataReceived += delegate(object sender, DataReceivedEventArgs e)
                {
                    AddLine(lines, e.Data, maxLines);
                };
                proc.Start();
                proc.BeginOutputReadLine();
                proc.BeginErrorReadLine();
                if (!proc.WaitForExit(timeoutMs ?? 60000))
                {
                    try
                    {
                        proc.Kill();
                    }
                    catch (Exception)
                    {
                        // Ignore!
                    }
                    throw new InvalidOperationException("Process timed out: " + path);
                }
                proc.WaitForExit();
                var truncated = maxLines.HasValue && maxLines.Value > 0 && lines.Count > maxLines.Value;
                if (truncated)
                {
                    lines.RemoveRange(maxLines.Value, lines.Count - maxLines.Value);
                }
                return new RunResult { L = lines.ToArray(), E = proc.ExitCode, T = truncated };
            }
        }

        private static void AddLine(List<string> lines, string data, int? maxLines)
        {
            if (data == null)
            {
                return;
            }
            lock (lines)
            {
                if (!maxLines.HasValue || maxLines.Value <= 0 || lines.Count < maxLines.Value)
                {
                    lines.Add(data);
                }
            }
        }

        private static string SafeMainModule(Process proc)
        {
            try
            {
                return proc.MainModule?.FileName ?? string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        private static long SafeWorkingSet(Process proc)
        {
            try
            {
                return proc.WorkingSet64;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        private static bool WildcardMatch(string value, string pattern)
        {
            if (!pattern.Contains("*"))
            {
                return value.IndexOf(pattern, StringComparison.OrdinalIgnoreCase) >= 0;
            }
            var parts = pattern.Split('*');
            var pos = 0;
            for (var i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length == 0)
                {
                    continue;
                }
                var found = value.IndexOf(parts[i], pos, StringComparison.OrdinalIgnoreCase);
                if (found < 0)
                {
                    return false;
                }
                if (i == 0 && found != 0)
                {
                    return false;
                }
                pos = found + parts[i].Length;
            }
            return pattern.EndsWith("*") || (pos == value.Length || value.Length >= pos);
        }
    }
}