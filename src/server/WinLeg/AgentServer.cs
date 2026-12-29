using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using WinLeg.Common;
using WinLeg.Common.Base;
using WinLeg.Common.Requests;
using WinLeg.Common.Requests.Mem;
using WinLeg.Common.Tools;
using WinLeg.Lib;
using WinLeg.Net;

// ReSharper disable PossibleInvalidOperationException
// ReSharper disable UnusedMember.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable MoveVariableDeclarationInsideLoopCondition
// ReSharper disable MergeConditionalExpression
// ReSharper disable UseObjectOrCollectionInitializer
// ReSharper disable LocalizableElement

namespace WinLeg
{
    internal sealed class AgentServer : IDisposable
    {
        private readonly int _port;
        private readonly string _token;
        private TcpListener _listener;
        private Thread _acceptThread;
        private volatile bool _running;
        private FtpServer _ftp;

        public AgentServer(int port, string token)
        {
            _port = port;
            _token = token;
        }

        public bool IsRunning => _running;

        public void Start()
        {
            _listener = new TcpListener(IPAddress.Any, _port);
            _listener.Start();
            _running = true;
            _acceptThread = new Thread(AcceptLoop);
            _acceptThread.IsBackground = true;
            _acceptThread.Start();
        }

        public void Stop()
        {
            _running = false;
            try
            {
                if (_listener != null) _listener.Stop();
            }
            catch (SocketException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
        }

        public void Dispose()
        {
            StopFtp();
            Stop();
        }

        private bool StartFtp(FtpArg arg)
        {
            var root = arg == null ? "" : arg.R;
            root = Path.GetFullPath(root);
            if (arg == null || string.IsNullOrWhiteSpace(root) || !Directory.Exists(root))
            {
                throw new InvalidOperationException("FTP root directory does not exist: " + root);
            }
            StopFtp();
            var ports = arg.P ?? new int?[0];
            var mainPort = ports.FirstOrDefault() ?? 21;
            var dataPorts = ports.Skip(1).Select(p => (int)p).ToArray();
            _ftp = new FtpServer(mainPort, dataPorts, Path.GetFullPath(root), arg.U, arg.S);
            _ftp.Start();
            return true;
        }

        private bool StopFtp()
        {
            if (_ftp == null) return false;
            _ftp.Stop();
            _ftp.Dispose();
            _ftp = null;
            return true;
        }

        private EndPoint GetFtpEndpoint()
        {
            return _ftp?.Endpoint;
        }

        private void AcceptLoop()
        {
            while (_running)
            {
                TcpClient client;
                try
                {
                    client = _listener.AcceptTcpClient();
                }
                catch (SocketException)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (InvalidOperationException)
                {
                    break;
                }
                var t = new Thread(() => HandleClient(client));
                t.IsBackground = true;
                t.Start();
            }
        }

        private void HandleClient(TcpClient client)
        {
            try
            {
                using (client)
                {
                    client.Client.ReceiveTimeout = 10 * 1000;
                    using (var stream = client.GetStream())
                    using (var reader = new StreamReader(stream, Encoding.UTF8))
                    using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
                    {
                        writer.AutoFlush = true;

                        var authLine = reader.ReadLine();
                        if (authLine == null) return;
                        var auth = Parse(authLine);
                        if (auth == null || auth.M != Method.auth)
                        {
                            Send(writer, new Response
                            {
                                I = auth != null ? auth.I : 0,
                                E = new Error { C = 401, M = "Authentication required!" }
                            });
                            return;
                        }
                        var authParams = auth.P != null ? auth.P.ToObject<AuthArg>() : null;
                        if (authParams == null || !TokensEqual(authParams.T, _token))
                        {
                            Send(writer, new Response { I = auth.I, E = new Error { C = 401, M = "Unauthorized!" } });
                            return;
                        }
                        Send(writer, new Response { I = auth.I, R = true });
                        client.Client.ReceiveTimeout = 0;

                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            var request = Parse(line);
                            if (request == null)
                            {
                                Send(writer, new Response { I = 0, E = new Error { C = 400, M = "Invalid JSON!" } });
                                continue;
                            }
                            if (request.M == Method.quit) break;
                            var response = Dispatch(this, request);
                            Send(writer, response);
                            if (request.M == Method.update && response.E == null)
                            {
                                new Thread(() =>
                                {
                                    Thread.Sleep(500);
                                    Environment.Exit(0);
                                }).Start();
                                break;
                            }
                        }
                    }
                }
            }
            catch (IOException)
            {
            }
            catch (SocketException)
            {
            }
        }

        private static Request Parse(string line)
        {
            try
            {
                return JsonTool.Read<Request>(line);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static void Send(StreamWriter writer, Response response)
        {
            writer.Write(JsonTool.Write(response) + TextTool.NewLine);
        }

        private static Response Dispatch(AgentServer s, Request request)
        {
            try
            {
                switch (request.M)
                {
                    case Method.ping:
                        return Ok(request, Method.pong);
                    case Method.systemInfo:
                        return Ok(request, Systems.Get());
                    case Method.listWindows:
                        return Ok(request, Desktops.ListWindows());
                    case Method.getFrontApp:
                        return Ok(request, Desktops.GetFrontApp());
                    case Method.getWindowText:
                        return Ok(request, Desktops.WindowText(ToHandle(request)));
                    case Method.screenshot:
                        return Ok(request, Screenshots.Capture(OptionalHandle(request)));
                    case Method.mouseMove:
                        var move = Mouse(request);
                        return Ok(request, Mice.Move(move.X.Value, move.Y.Value));
                    case Method.mouseLeftDown:
                        Mice.LeftDown();
                        return Ok(request, true);
                    case Method.mouseLeftUp:
                        Mice.LeftUp();
                        return Ok(request, true);
                    case Method.mouseLeftClick:
                        var left = Mouse(request);
                        Mice.LeftClick(left.X, left.Y);
                        return Ok(request, true);
                    case Method.mouseRightDown:
                        Mice.RightDown();
                        return Ok(request, true);
                    case Method.mouseRightUp:
                        Mice.RightUp();
                        return Ok(request, true);
                    case Method.mouseRightClick:
                        var right = Mouse(request);
                        Mice.RightClick(right.X, right.Y);
                        return Ok(request, true);
                    case Method.mouseWheel:
                        var wheel = Mouse(request);
                        Mice.Wheel(wheel.D.Value, wheel.X, wheel.Y);
                        return Ok(request, true);
                    case Method.mousePosition:
                        return Ok(request, Mice.Position());
                    case Method.keyDown:
                        Keys.Down(ParseKey(request));
                        return Ok(request, true);
                    case Method.keyUp:
                        Keys.Up(ParseKey(request));
                        return Ok(request, true);
                    case Method.keyPress:
                        Keys.Press(ParseKey(request));
                        return Ok(request, true);
                    case Method.hotkey:
                        var hotkey = request.P != null ? request.P.ToObject<KeysArg>() : null;
                        if (hotkey == null || hotkey.K == null || hotkey.K.Length == 0)
                        {
                            throw new InvalidOperationException("Missing hotkey keys!");
                        }
                        Keys.Hotkey(hotkey.K);
                        return Ok(request, true);
                    case Method.typeText:
                        var type = request.P != null ? request.P.ToObject<TypeArg>() : null;
                        if (type == null)
                        {
                            throw new InvalidOperationException("Missing text!");
                        }
                        Keys.TypeText(type.T);
                        return Ok(request, true);
                    case Method.getMenuBar:
                        return Ok(request, Menus.ListMenuBar(ToHandle(request)));
                    case Method.clickMenuItem:
                        var menuItem = request.P != null ? request.P.ToObject<MenuItemArg>() : null;
                        if (menuItem == null || string.IsNullOrEmpty(menuItem.I))
                        {
                            throw new InvalidOperationException("Missing menu item!");
                        }
                        return Ok(request, Menus.ClickMenuItem(menuItem.H, menuItem.I));
                    case Method.clickButton:
                        return Ok(request, Desktops.ClickButton(ToHandle(request)));
                    case Method.listChildWindows:
                        var child = request.P != null ? request.P.ToObject<ChildArg>() : null;
                        if (child == null)
                        {
                            throw new InvalidOperationException("Missing parent handle!");
                        }
                        return Ok(request, Desktops.ListChildWindows(child.H, child.D ?? false, child.T));
                    case Method.activateWindow:
                        return Ok(request, Desktops.Activate(ToHandle(request)));
                    case Method.findProcesses:
                        var filter = request.P != null ? request.P.ToObject<ProcFilterArg>() : null;
                        return Ok(request, Procs.FindProcesses(filter?.N, filter?.P, filter?.H, filter?.A));
                    case Method.startProcess:
                        var start = request.P != null ? request.P.ToObject<PathArg>() : null;
                        if (start == null)
                        {
                            throw new InvalidOperationException("Missing process path!");
                        }
                        return Ok(request, Procs.StartProcess(start.P));
                    case Method.killProcess:
                        var pidArg = request.P != null ? request.P.ToObject<PidArg>() : null;
                        if (pidArg == null)
                        {
                            throw new InvalidOperationException("Missing pid!");
                        }
                        return Ok(request, Procs.KillProcess(pidArg.P));
                    case Method.runProcess:
                        var run = request.P != null ? request.P.ToObject<RunArg>() : null;
                        if (run == null)
                        {
                            throw new InvalidOperationException("Missing process path!");
                        }
                        return Ok(request, Procs.RunProcess(run.P, run.A, run.W, run.T, run.L));
                    case Method.readRegistry:
                        var reg = request.P != null ? request.P.ToObject<PathArg>() : null;
                        if (reg == null)
                        {
                            throw new InvalidOperationException("Missing registry path!");
                        }
                        return Ok(request, Regs.ReadRegistry(reg.P));
                    case Method.startFtp:
                        return Ok(request, s.StartFtp(request.P != null ? request.P.ToObject<FtpArg>() : null));
                    case Method.stopFtp:
                        return Ok(request, s.StopFtp());
                    case Method.ftpStatus:
                        return Ok(request, s.GetFtpEndpoint()?.ToString() ?? "none");
                    case Method.watchMemory:
                        var watch = request.P != null ? request.P.ToObject<MemWatchArg>() : null;
                        if (watch == null || watch.P <= 0)
                        {
                            throw new InvalidOperationException("Missing pid!");
                        }
                        return Ok(request, MemWatcher.Watch(watch.P,
                            Clamp(watch.D, 100, 60000, 5000),
                            Clamp(watch.I, 100, 5000, 500),
                            Clamp(watch.C, 1, 5000, 200),
                            Clamp(watch.S, 0, 256, 32),
                            watch.T));
                    case Method.procMemRead:
                        var memRead = request.P != null ? request.P.ToObject<MemReadArg>() : null;
                        if (memRead == null || memRead.P <= 0)
                        {
                            throw new InvalidOperationException("Missing pid!");
                        }
                        return Ok(request, MemReader.Read(memRead.P, memRead.A,
                            Clamp(memRead.S, 1, 65536, 256)));
                    case Method.procMemRegions:
                        var regions = request.P != null ? request.P.ToObject<PidArg>() : null;
                        if (regions == null || regions.P <= 0)
                        {
                            throw new InvalidOperationException("Missing pid!");
                        }
                        return Ok(request, MemReader.GetRegions(regions.P));
                    case Method.update:
                        var update = request.P != null ? request.P.ToObject<UpdateArg>() : null;
                        if (update == null)
                        {
                            throw new InvalidOperationException("Missing update parameters!");
                        }
                        Updater.StartUpdate(update.U, update.S);
                        return Ok(request, true);
                    default:
                        return new Response
                        {
                            I = request.I,
                            E = new Error { C = 400, M = "Unknown method: " + request.M }
                        };
                }
            }
            catch (Exception ex)
            {
                return new Response { I = request.I, E = new Error { C = 500, M = ex.Message } };
            }
        }

        private static int Clamp(int? value, int min, int max, int fallback)
        {
            if (!value.HasValue) return fallback;
            return Math.Max(min, Math.Min(max, value.Value));
        }

        private static MouseArg Mouse(Request request)
        {
            var arg = request.P != null ? request.P.ToObject<MouseArg>() : null;
            if (arg == null)
            {
                throw new InvalidOperationException("Missing mouse parameters!");
            }
            return arg;
        }

        private static Key ParseKey(Request request)
        {
            var arg = request.P != null ? request.P.ToObject<KeyArg>() : null;
            if (arg == null || arg.K == Key.Unknown)
            {
                throw new InvalidOperationException("Missing key!");
            }
            return arg.K;
        }

        private static long? OptionalHandle(Request request)
        {
            if (request.P == null)
            {
                return null;
            }
            var arg = request.P.ToObject<HandleArg>();
            if (arg == null || arg.H == 0)
            {
                return null;
            }
            return arg.H;
        }

        private static long ToHandle(Request request)
        {
            var arg = request.P != null ? request.P.ToObject<HandleArg>() : null;
            if (arg == null || arg.H == 0)
            {
                throw new InvalidOperationException("Missing window handle!");
            }
            return arg.H;
        }

        private static Response Ok(Request request, object result)
        {
            return new Response { I = request.I, R = result };
        }

        private static bool TokensEqual(string supplied, string expected)
        {
            if (supplied == null || expected == null) return false;
            if (supplied.Length != expected.Length) return false;
            var diff = 0;
            for (var i = 0; i < supplied.Length; i++)
            {
                diff |= supplied[i] ^ expected[i];
            }
            return diff == 0;
        }
    }
}