using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WinLeg.Common;
using WinLeg.Common.Base;
using WinLeg.Common.Requests;
using WinLeg.Common.Requests.Mem;
using WinLeg.Common.Responses;
using WinLeg.Common.Responses.Mem;
using WinLeg.Common.Tools;
using WinLegMCP.API;

namespace WinLegMCP.Agents
{
    public sealed class WinLegTcpClient : IWinLegClient, IDisposable
    {
        private readonly AgentConfig _config;
        private readonly SemaphoreSlim _gate = new(1, 1);
        private TcpClient? _tcp;
        private StreamReader? _reader;
        private StreamWriter? _writer;
        private long _nextId;
        private bool _authenticated;

        public WinLegTcpClient(AgentConfig config)
        {
            _config = config;
        }

        public string Id => _config.Id;

        public async Task<bool> Ping(CancellationToken token = default)
            => await CallAsync<Method>(Method.ping, null, token) == Method.pong;

        public Task<SystemInfo> GetSystemInfo(CancellationToken token = default)
            => CallAsync<SystemInfo>(Method.systemInfo, null, token);

        public Task<List<WindowInfo>> ListWindows(CancellationToken token = default)
            => CallAsync<List<WindowInfo>>(Method.listWindows, null, token);

        public Task<FrontApp> GetFrontApp(CancellationToken token = default)
            => CallAsync<FrontApp>(Method.getFrontApp, null, token);

        public Task<string> GetWindowText(long hwnd, CancellationToken token = default)
            => CallAsync<string>(Method.getWindowText, new HandleArg { H = hwnd }, token);

        public Task<Screenshot> TakeScreenshot(long? hwnd = null, CancellationToken token = default)
            => CallAsync<Screenshot>(Method.screenshot, hwnd == null || hwnd.Value == 0
                ? null
                : new HandleArg { H = hwnd.Value }, token);

        public Task<bool> MoveMouse(int x, int y, CancellationToken token = default)
            => CallAsync<bool>(Method.mouseMove, new MouseArg { X = x, Y = y }, token);

        public Task<bool> MouseLeftDown(CancellationToken token = default)
            => CallAsync<bool>(Method.mouseLeftDown, null, token);

        public Task<bool> MouseLeftUp(CancellationToken token = default)
            => CallAsync<bool>(Method.mouseLeftUp, null, token);

        public Task<bool> MouseLeftClick(int? x = null, int? y = null, CancellationToken token = default)
            => CallAsync<bool>(Method.mouseLeftClick, new MouseArg { X = x, Y = y }, token);

        public Task<bool> MouseRightDown(CancellationToken token = default)
            => CallAsync<bool>(Method.mouseRightDown, null, token);

        public Task<bool> MouseRightUp(CancellationToken token = default)
            => CallAsync<bool>(Method.mouseRightUp, null, token);

        public Task<bool> MouseRightClick(int? x = null, int? y = null, CancellationToken token = default)
            => CallAsync<bool>(Method.mouseRightClick, new MouseArg { X = x, Y = y }, token);

        public Task<bool> MouseWheel(int delta, int? x = null, int? y = null, CancellationToken token = default)
            => CallAsync<bool>(Method.mouseWheel, new MouseArg { X = x, Y = y, D = delta }, token);

        public Task<PointI> GetMousePos(CancellationToken token = default)
            => CallAsync<PointI>(Method.mousePosition, null, token);

        public Task<bool> KeyDown(Key key, CancellationToken token = default)
            => CallAsync<bool>(Method.keyDown, new KeyArg { K = key }, token);

        public Task<bool> KeyUp(Key key, CancellationToken token = default)
            => CallAsync<bool>(Method.keyUp, new KeyArg { K = key }, token);

        public Task<bool> KeyPress(Key key, CancellationToken token = default)
            => CallAsync<bool>(Method.keyPress, new KeyArg { K = key }, token);

        public Task<bool> Hotkey(Key[] keys, CancellationToken token = default)
            => CallAsync<bool>(Method.hotkey, new KeysArg { K = keys }, token);

        public Task<bool> TypeText(string text, CancellationToken token = default)
            => CallAsync<bool>(Method.typeText, new TypeArg { T = text }, token);

        public Task<List<MenuItem>> GetMenuBar(long hwnd, CancellationToken token = default)
            => CallAsync<List<MenuItem>>(Method.getMenuBar, new HandleArg { H = hwnd }, token);

        public Task<bool> ClickMenuItem(long hwnd, string item, CancellationToken token = default)
            => CallAsync<bool>(Method.clickMenuItem, new MenuItemArg { H = hwnd, I = item }, token);

        public Task<bool> ClickButton(long hwnd, CancellationToken token = default)
            => CallAsync<bool>(Method.clickButton, new HandleArg { H = hwnd }, token);

        public Task<List<WindowInfo>> ListChildWindows(long parent, bool descendants = false,
            string? textFilter = null, CancellationToken token = default)
            => CallAsync<List<WindowInfo>>(Method.listChildWindows,
                new ChildArg { H = parent, D = descendants, T = textFilter }, token);

        public Task<bool> ActivateWindow(long hwnd, CancellationToken token = default)
            => CallAsync<bool>(Method.activateWindow, new HandleArg { H = hwnd }, token);

        public Task<List<ProcInfo>> FindProcesses(string? name = null, int? pid = null,
            long? hwnd = null, int? age = null, CancellationToken token = default)
            => CallAsync<List<ProcInfo>>(Method.findProcesses,
                new ProcFilterArg { N = name, P = pid, H = hwnd, A = age }, token);

        public Task<int> StartProcess(string path, CancellationToken token = default)
            => CallAsync<int>(Method.startProcess, new PathArg { P = path }, token);

        public Task<bool> KillProcess(int pid, CancellationToken token = default)
            => CallAsync<bool>(Method.killProcess, new PidArg { P = pid }, token);

        public Task<RunResult> RunProcess(string path, string[]? args = null, string? workingDir = null,
            int? timeoutMs = null, int? maxLines = null, CancellationToken token = default)
            => CallAsync<RunResult>(Method.runProcess,
                new RunArg { P = path, A = args, W = workingDir, T = timeoutMs, L = maxLines }, token);

        public Task<RegKey> ReadRegistry(string path, CancellationToken token = default)
            => CallAsync<RegKey>(Method.readRegistry, new PathArg { P = path }, token);

        public Task<bool> StartFtp(string? ports = null, string? user = null,
            string? pass = null, CancellationToken token = default, string? root = null)
            => CallAsync<bool>(Method.startFtp,
                new FtpArg { R = root ?? @"C:\", P = SplitPorts(ports), U = user, S = pass }, token);

        public Task<bool> StopFtp(CancellationToken token = default)
            => CallAsync<bool>(Method.stopFtp, null, token);

        public Task<string> FtpStatus(CancellationToken token = default)
            => CallAsync<string>(Method.ftpStatus, null, token);

        public Task<bool> Update(string url, string? sha256 = null, CancellationToken token = default)
            => CallAsync<bool>(Method.update, new UpdateArg { U = url, S = sha256 }, token);

        public Task<MemWatchResult> WatchMemory(int pid, int durationMs, int intervalMs,
            int maxChanges, int sampleBytes, MemType[]? types, CancellationToken token = default)
            => CallAsync<MemWatchResult>(Method.watchMemory,
                new MemWatchArg { P = pid, D = durationMs, I = intervalMs, C = maxChanges,
                    S = sampleBytes, T = types }, token);

        public Task<MemReadResult> ReadMemory(int pid, long address, int size, CancellationToken token = default)
            => CallAsync<MemReadResult>(Method.procMemRead, 
                new MemReadArg { P = pid, A = address, S = size }, token);

        public Task<List<MemRegion>> ListMemRegions(int pid, CancellationToken token = default)
            => CallAsync<List<MemRegion>>(Method.procMemRegions, new PidArg { P = pid }, token);

        private static int?[] SplitPorts(string? ports)
        {
            var sso = StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries;
            var parts = ports?.Split(';', sso) ?? [];
            return parts.Select(p => int.TryParse(p, out var x) ? x : default(int?)).ToArray();
        }

        private async Task<T> CallAsync<T>(Method method, object? parameters, CancellationToken token)
        {
            await _gate.WaitAsync(token);
            try
            {
                try
                {
                    return await SendAsync<T>(method, parameters, token);
                }
                catch (Exception ex) when (ex is IOException or SocketException
                                               or ObjectDisposedException or InvalidOperationException)
                {
                    ResetConnection();
                    return await SendAsync<T>(method, parameters, token);
                }
            }
            finally
            {
                _gate.Release();
            }
        }

        private async Task<T> SendAsync<T>(Method method, object? parameters, CancellationToken token)
        {
            if (!_authenticated)
            {
                await ConnectAsync(token);
            }
            var request = new Request
            {
                I = ++_nextId,
                M = method,
                P = parameters != null ? JObject.FromObject(parameters) : null
            };
            var response = await RoundTripAsync(request, token);
            if (response.E != null)
            {
                throw new WinLegAgentError(response.E.C, response.E.M);
            }
            if (response.R == null)
            {
                throw new WinLegAgentError(500, $"Empty result for method '{method}'.");
            }
            return JsonTool.Read<T>(JsonConvert.SerializeObject(response.R));
        }

        private async Task ConnectAsync(CancellationToken token)
        {
            ResetConnection();

            _tcp = new TcpClient();
            await _tcp.ConnectAsync(_config.Host, _config.Port, token);
            var stream = _tcp.GetStream();
            _reader = new StreamReader(stream, Encoding.UTF8);
            _writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

            var auth = new Request
            {
                I = ++_nextId, M = Method.auth, P = JObject.FromObject(new AuthArg { T = _config.Token })
            };
            var response = await RoundTripAsync(auth, token);
            if (response.E != null)
            {
                throw new WinLegAgentError(response.E.C, response.E.M);
            }
            _authenticated = true;
        }

        private async Task<Response> RoundTripAsync(Request request, CancellationToken token)
        {
            if (_writer == null || _reader == null)
            {
                throw new InvalidOperationException("Not connected.");
            }
            var text = JsonTool.Write(request) + TextTool.NewLine;
            await _writer.WriteAsync(new StringBuilder(text), token);
            var line = await _reader.ReadLineAsync(token);
            if (line == null)
            {
                throw new IOException("Connection closed by the WinLeg agent.");
            }
            var response = JsonTool.Read<Response>(line);
            if (response.I != request.I)
            {
                throw new IOException($"Response id {response.I} does not match request id {request.I}.");
            }
            return response;
        }

        private void ResetConnection()
        {
            _authenticated = false;
            _reader?.Dispose();
            _writer?.Dispose();
            _tcp?.Dispose();
            _reader = null;
            _writer = null;
            _tcp = null;
        }

        public void Dispose()
        {
            ResetConnection();
            _gate.Dispose();
        }
    }
}