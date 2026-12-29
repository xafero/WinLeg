using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

// ReSharper disable PossibleInvalidOperationException
// ReSharper disable LocalizableElement

namespace WinLeg.Net
{
    internal sealed class FtpSession
    {
        private const StringComparison Oc = StringComparison.OrdinalIgnoreCase;
        private const StringSplitOptions Sso = StringSplitOptions.RemoveEmptyEntries;
        private static readonly char Dc = Path.DirectorySeparatorChar;
        private static readonly char Ac = Path.AltDirectorySeparatorChar;

        private readonly FtpServer _server;
        private readonly TcpClient _client;
        private StreamReader _reader;
        private StreamWriter _writer;
        private TcpListener _passiveListener;
        private string _pendingUser;
        private string _pendingRename;
        private bool _loggedIn;
        private bool _ascii;
        private long _restartOffset;

        public FtpSession(FtpServer server, TcpClient client)
        {
            _server = server;
            _client = client;
            CurrentDir = _server.Root;
        }

        private string CurrentDir { get; set; }

        public void Run()
        {
            using (var stream = _client.GetStream())
            {
                _reader = new StreamReader(stream, Encoding.UTF8);
                _writer = new StreamWriter(stream, new UTF8Encoding(false))
                {
                    AutoFlush = true,
                    NewLine = "\r\n"
                };
                Reply(220, "FunFtp ready.");
                string line;
                while ((line = _reader.ReadLine()) != null)
                {
                    if (!Handle(line))
                    {
                        break;
                    }
                }
            }
        }

        private bool Handle(string line)
        {
            var space = line.IndexOf(' ');
            var command = (space < 0 ? line : line.Substring(0, space)).Trim().ToUpperInvariant();
            var argument = space < 0 ? string.Empty : line.Substring(space + 1).Trim();
            Console.WriteLine(">> " + command + (argument.Length > 0 ? " " + argument : ""));
            switch (command)
            {
                case "QUIT":
                    Reply(221, "Goodbye.");
                    return false;
                case "USER":
                    return User(argument);
                case "PASS":
                    return Pass(argument);
                case "NOOP":
                    Reply(200, "OK.");
                    return true;
                case "SYST":
                    Reply(215, "UNIX Type: L8");
                    return true;
                case "FEAT":
                    Reply(211, "No features.");
                    return true;
                case "OPTS":
                    if (argument.StartsWith("UTF8", Oc))
                    {
                        Reply(200, "UTF8 mode enabled.");
                    }
                    else
                    {
                        Reply(502, "Option not supported: " + argument);
                    }
                    return true;
                case "EPSV":
                    return ExtendedPassive(argument);
                case "HELP":
                    Reply(214,
                        "Commands: USER PASS QUIT NOOP SYST FEAT TYPE PASV PORT LIST NLST RETR STOR CWD CDUP PWD MKD RMD DELE RNFR RNTO SIZE REST");
                    return true;
                case "TYPE":
                    return Type(argument);
                case "PASV":
                    return Passive();
                case "PORT":
                    return Port(argument);
                case "LIST":
                    return List(argument);
                case "NLST":
                    return Names(argument);
                case "RETR":
                    return Retrieve(argument);
                case "STOR":
                    return Store(argument);
                case "CWD":
                    return ChangeDir(argument);
                case "CDUP":
                    return ChangeDir("..");
                case "PWD":
                    Reply(257, "\"" + ToRemote(CurrentDir) + "\" is the current directory.");
                    return true;
                case "MKD":
                    return MakeDir(argument);
                case "RMD":
                    return RemoveDir(argument);
                case "DELE":
                    return Delete(argument);
                case "RNFR":
                    return RenameFrom(argument);
                case "RNTO":
                    return RenameTo(argument);
                case "SIZE":
                    return Size(argument);
                case "REST":
                    return Restart(argument);
                default:
                    Reply(502, "Command not implemented: " + command);
                    return true;
            }
        }

        private bool NeedLogin()
        {
            if (!_loggedIn)
            {
                Reply(530, "Please login with USER and PASS.");
                return true;
            }
            return false;
        }

        private bool User(string argument)
        {
            _pendingUser = argument;
            _loggedIn = false;
            if (_server.User == null)
            {
                _loggedIn = true;
                Reply(230, "Anonymous login OK.");
            }
            else
            {
                Reply(331, "Password required for " + argument + ".");
            }
            return true;
        }

        private bool Pass(string argument)
        {
            if (_server.User == null)
            {
                Reply(230, "Anonymous login OK.");
                _loggedIn = true;
                return true;
            }
            if (_pendingUser == _server.User && argument == _server.Password)
            {
                _loggedIn = true;
                Reply(230, "Login successful.");
            }
            else
            {
                Reply(530, "Login incorrect.");
            }
            return true;
        }

        private bool Type(string argument)
        {
            if (NeedLogin()) return true;
            var parts = argument.Split(new[] { ' ' }, Sso);
            if (parts.Length >= 1 && parts[0].Equals("A", Oc))
            {
                _ascii = true;
                Reply(200, "Type set to A.");
            }
            else if (parts.Length >= 1 && parts[0].Equals("I", Oc))
            {
                _ascii = false;
                Reply(200, "Type set to I.");
            }
            else
            {
                Reply(504, "Unknown type: " + argument);
            }
            return true;
        }

        private bool Passive()
        {
            if (NeedLogin()) return true;
            ClosePassive();
            _passiveListener = CreatePassiveListener();
            _passiveListener.Start();
            var port = ((IPEndPoint)_passiveListener.LocalEndpoint).Port;
            var address = _client.Client.LocalEndPoint as IPEndPoint;
            var host = address != null ? address.Address.ToString() : "127.0.0.1";
            var octets = host.Split('.');
            Reply(227, "Entering Passive Mode (" + string.Join(",", octets)
                                                 + "," + (port >> 8) + "," + (port & 0xFF) + ").");
            return true;
        }

        private bool ExtendedPassive(string argument)
        {
            if (NeedLogin()) return true;
            if (!string.IsNullOrEmpty(argument) && !argument.Equals("all", Oc))
            {
                Reply(501, "Bad EPSV argument.");
                return true;
            }
            ClosePassive();
            _passiveListener = CreatePassiveListener();
            _passiveListener.Start();
            var port = ((IPEndPoint)_passiveListener.LocalEndpoint).Port;
            Reply(229, "Entering Extended Passive Mode (|||" + port + "|).");
            return true;
        }

        private TcpListener CreatePassiveListener()
        {
            var queue = new Queue<int>(_server.DataPorts);
            queue.Enqueue(0);

            var addr = IPAddress.Any;
            while (CollExt.TryDequeue(queue, out var port))
            {
                try
                {
                    var listen = new TcpListener(addr, port);
                    return listen;
                }
                catch (Exception)
                {
                    // Ignore!
                }
            }
            throw new InvalidOperationException("No port found!");
        }

        private bool Port(string argument)
        {
            if (NeedLogin()) return true;
            var parts = argument.Split(',');
            if (parts.Length != 6)
            {
                Reply(501, "Bad PORT argument.");
                return true;
            }
            try
            {
                var host = string.Join(".", parts[0], parts[1], parts[2], parts[3]);
                var port = (int.Parse(parts[4]) << 8) | int.Parse(parts[5]);
                ActiveEndPoint = new IPEndPoint(IPAddress.Parse(host), port);
                ClosePassive();
                Reply(200, "PORT command successful.");
            }
            catch (Exception)
            {
                Reply(501, "Bad PORT argument.");
            }
            return true;
        }

        private IPEndPoint ActiveEndPoint { get; set; }

        private TcpClient OpenDataConnection()
        {
            if (_passiveListener != null)
            {
                var client = _passiveListener.AcceptTcpClient();
                ClosePassive();
                return client;
            }
            if (ActiveEndPoint != null)
            {
                var client = new TcpClient();
                client.Connect(ActiveEndPoint);
                ActiveEndPoint = null;
                return client;
            }
            return null;
        }

        private void ClosePassive()
        {
            if (_passiveListener != null)
            {
                try
                {
                    _passiveListener.Stop();
                }
                catch (Exception)
                {
                    // Ignore!
                }
                _passiveListener = null;
            }
        }

        private string Resolve(string remote)
        {
            var combined = Path.IsPathRooted(remote)
                ? Path.Combine(_server.Root, remote.TrimStart('\\', '/'))
                : Path.Combine(CurrentDir, remote);
            var full = Path.GetFullPath(combined);
            var tmp = Path.GetFullPath(_server.Root);
            var root = tmp.TrimEnd(Dc, Ac);
            if (!string.Equals(full, root, Oc) &&
                !full.StartsWith(root + Dc, Oc))
            {
                return null;
            }
            return full;
        }

        private string ToRemote(string local)
        {
            var trimmed = Path.GetFullPath(_server.Root).TrimEnd(Dc, Ac);
            var full = Path.GetFullPath(local);
            if (string.Equals(full, trimmed, Oc))
            {
                return "/";
            }
            var root = trimmed + Dc;
            var relative = full.StartsWith(root, Oc)
                ? full.Substring(root.Length)
                : full;
            return "/" + relative.Replace(Dc, '/').Replace(Ac, '/').TrimEnd('/');
        }

        private static string ListingPath(string argument)
        {
            foreach (var token in argument.Split(new[] { ' ' }, Sso))
            {
                if (!token.StartsWith("-"))
                {
                    return token;
                }
            }
            return ".";
        }

        private bool List(string argument)
        {
            if (NeedLogin()) return true;
            var path = Resolve(ListingPath(argument));
            if (path == null || !Directory.Exists(path))
            {
                Reply(550, "No such directory.");
                return true;
            }
            var entries = Directory.GetFileSystemEntries(path);
            Array.Sort(entries, StringComparer.OrdinalIgnoreCase);
            using (var data = OpenDataConnection())
            {
                if (data == null)
                {
                    Reply(425, "No data connection.");
                    return true;
                }
                Reply(150, "Opening data connection for directory listing.");
                using (var stream = data.GetStream())
                using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
                {
                    writer.NewLine = "\r\n";
                    foreach (var entry in entries)
                    {
                        writer.WriteLine(FormatEntry(entry));
                    }
                }
            }
            Reply(226, "Directory send OK.");
            return true;
        }

        private bool Names(string argument)
        {
            if (NeedLogin()) return true;
            var path = Resolve(ListingPath(argument));
            if (path == null || !Directory.Exists(path))
            {
                Reply(550, "No such directory.");
                return true;
            }
            var entries = Directory.GetFileSystemEntries(path);
            Array.Sort(entries, StringComparer.OrdinalIgnoreCase);
            using (var data = OpenDataConnection())
            {
                if (data == null)
                {
                    Reply(425, "No data connection.");
                    return true;
                }
                Reply(150, "Opening data connection for name listing.");
                using (var stream = data.GetStream())
                using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
                {
                    writer.NewLine = "\r\n";
                    foreach (var entry in entries)
                    {
                        writer.WriteLine(Path.GetFileName(entry));
                    }
                }
            }
            Reply(226, "Name listing done.");
            return true;
        }

        private static string FormatEntry(string path)
        {
            var isDir = Directory.Exists(path);
            var info = isDir ? (FileSystemInfo)new DirectoryInfo(path) : new FileInfo(path);
            var type = isDir ? "d" : "-";
            var perms = isDir ? "rwxr-xr-x" : "rw-r--r--";
            var length = isDir ? 0 : ((FileInfo)info).Length;
            var when = info.LastWriteTime;
            var date = when.Year < DateTime.Now.Year - 1 || when.Year > DateTime.Now.Year
                ? when.ToString("MMM dd yyyy", CultureInfo.InvariantCulture)
                : when.ToString("MMM dd HH:mm", CultureInfo.InvariantCulture);
            return type + perms + " 1 owner group " + length.ToString(CultureInfo.InvariantCulture)
                   + " " + date + " " + Path.GetFileName(path);
        }

        private bool Retrieve(string argument)
        {
            if (NeedLogin()) return true;
            var path = Resolve(argument);
            if (path == null || !File.Exists(path))
            {
                Reply(550, "File not found.");
                return true;
            }
            using (var data = OpenDataConnection())
            {
                if (data == null)
                {
                    Reply(425, "No data connection.");
                    return true;
                }
                Reply(150, "Opening data connection for " + Path.GetFileName(path) + ".");
                using (var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    if (_restartOffset > 0 && _restartOffset <= input.Length)
                    {
                        input.Position = _restartOffset;
                    }
                    using (var output = data.GetStream())
                    {
                        if (_ascii)
                        {
                            using (var reader = new StreamReader(input, Encoding.UTF8))
                            using (var writer = new StreamWriter(output, Encoding.UTF8) { NewLine = "\r\n" })
                            {
                                string line;
                                while ((line = reader.ReadLine()) != null)
                                {
                                    writer.WriteLine(line);
                                }
                            }
                        }
                        else
                        {
                            Copy(input, output);
                        }
                    }
                }
            }
            _restartOffset = 0;
            Reply(226, "Transfer complete.");
            return true;
        }

        private bool Store(string argument)
        {
            if (NeedLogin()) return true;
            var path = Resolve(argument);
            if (path == null || Directory.Exists(path))
            {
                Reply(550, "Cannot store to a directory.");
                return true;
            }
            var parent = Path.GetDirectoryName(path);
            if (string.IsNullOrEmpty(parent) || !Directory.Exists(parent))
            {
                Reply(550, "No such directory.");
                return true;
            }
            using (var data = OpenDataConnection())
            {
                if (data == null)
                {
                    Reply(425, "No data connection.");
                    return true;
                }
                Reply(150, "Opening data connection to receive file.");
                using (var input = data.GetStream())
                using (var output = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    if (_ascii)
                    {
                        using (var reader = new StreamReader(input, Encoding.UTF8))
                        using (var writer = new StreamWriter(output, Encoding.UTF8) { NewLine = "\n" })
                        {
                            string line;
                            while ((line = reader.ReadLine()) != null)
                            {
                                writer.WriteLine(line);
                            }
                        }
                    }
                    else
                    {
                        Copy(input, output);
                    }
                }
            }
            _restartOffset = 0;
            Reply(226, "Transfer complete.");
            return true;
        }

        private static void Copy(Stream input, Stream output)
        {
            var buffer = new byte[8192];
            int read;
            while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                output.Write(buffer, 0, read);
            }
            output.Flush();
        }

        private bool ChangeDir(string argument)
        {
            if (NeedLogin()) return true;
            var path = Resolve(argument);
            if (path == null || !Directory.Exists(path))
            {
                Reply(550, "No such directory.");
                return true;
            }
            CurrentDir = path;
            Reply(250, "Directory changed to " + ToRemote(path) + ".");
            return true;
        }

        private bool MakeDir(string argument)
        {
            if (NeedLogin()) return true;
            var path = Resolve(argument);
            if (path == null || Directory.Exists(path))
            {
                Reply(550, "Cannot create directory.");
                return true;
            }
            Directory.CreateDirectory(path);
            Reply(257, "\"" + ToRemote(path) + "\" created.");
            return true;
        }

        private bool RemoveDir(string argument)
        {
            if (NeedLogin()) return true;
            var path = Resolve(argument);
            if (path == null || !Directory.Exists(path) || path == _server.Root)
            {
                Reply(550, "Cannot remove directory.");
                return true;
            }
            Directory.Delete(path, false);
            Reply(250, "Directory removed.");
            return true;
        }

        private bool Delete(string argument)
        {
            if (NeedLogin()) return true;
            var path = Resolve(argument);
            if (path == null || !File.Exists(path))
            {
                Reply(550, "File not found.");
                return true;
            }
            File.Delete(path);
            Reply(250, "File deleted.");
            return true;
        }

        private bool RenameFrom(string argument)
        {
            if (NeedLogin()) return true;
            var path = Resolve(argument);
            if (path == null || (!File.Exists(path) && !Directory.Exists(path)))
            {
                Reply(550, "File not found.");
                return true;
            }
            _pendingRename = path;
            Reply(350, "File exists, ready for RNTO.");
            return true;
        }

        private bool RenameTo(string argument)
        {
            if (NeedLogin()) return true;
            if (_pendingRename == null)
            {
                Reply(503, "RNFR required first.");
                return true;
            }
            var target = Resolve(argument);
            if (target == null)
            {
                Reply(550, "Invalid target.");
                _pendingRename = null;
                return true;
            }
            File.Move(_pendingRename, target);
            _pendingRename = null;
            Reply(250, "Rename successful.");
            return true;
        }

        private bool Size(string argument)
        {
            if (NeedLogin()) return true;
            var path = Resolve(argument);
            if (path == null || !File.Exists(path))
            {
                Reply(550, "File not found.");
                return true;
            }
            Reply(213, new FileInfo(path).Length.ToString(CultureInfo.InvariantCulture));
            return true;
        }

        private bool Restart(string argument)
        {
            if (NeedLogin()) return true;
            long offset;
            if (!long.TryParse(argument, out offset) || offset < 0)
            {
                Reply(501, "Bad REST argument.");
                return true;
            }
            _restartOffset = offset;
            Reply(350, "Restart position accepted.");
            return true;
        }

        private void Reply(int code, string message)
        {
            _writer.WriteLine(code + " " + message);
        }
    }
}