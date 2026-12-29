using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WinLeg.Common.Base;
using WinLeg.Common.Responses;
using WinLeg.Common.Responses.Mem;

// ReSharper disable UnusedMember.Global

namespace WinLegMCP.API
{
    public interface IWinLegClient
    {
        string Id { get; }

        Task<bool> Ping(CancellationToken token = default);
        Task<SystemInfo> GetSystemInfo(CancellationToken token = default);
        Task<List<WindowInfo>> ListWindows(CancellationToken token = default);
        Task<FrontApp> GetFrontApp(CancellationToken token = default);
        Task<string> GetWindowText(long hwnd, CancellationToken token = default);
        Task<Screenshot> TakeScreenshot(long? hwnd = null, CancellationToken token = default);
        Task<bool> MoveMouse(int x, int y, CancellationToken token = default);
        Task<bool> MouseLeftDown(CancellationToken token = default);
        Task<bool> MouseLeftUp(CancellationToken token = default);
        Task<bool> MouseLeftClick(int? x = null, int? y = null, CancellationToken token = default);
        Task<bool> MouseRightDown(CancellationToken token = default);
        Task<bool> MouseRightUp(CancellationToken token = default);
        Task<bool> MouseRightClick(int? x = null, int? y = null, CancellationToken token = default);
        Task<bool> MouseWheel(int delta, int? x = null, int? y = null, CancellationToken token = default);
        Task<PointI> GetMousePos(CancellationToken token = default);
        Task<bool> KeyDown(Key key, CancellationToken token = default);
        Task<bool> KeyUp(Key key, CancellationToken token = default);
        Task<bool> KeyPress(Key key, CancellationToken token = default);
        Task<bool> Hotkey(Key[] keys, CancellationToken token = default);
        Task<bool> TypeText(string text, CancellationToken token = default);
        Task<List<MenuItem>> GetMenuBar(long hwnd, CancellationToken token = default);
        Task<bool> ClickMenuItem(long hwnd, string item, CancellationToken token = default);
        Task<bool> ClickButton(long hwnd, CancellationToken token = default);
        Task<List<WindowInfo>> ListChildWindows(long parent, bool descendants = false,
            string? textFilter = null, CancellationToken token = default);
        Task<bool> ActivateWindow(long hwnd, CancellationToken token = default);
        Task<List<ProcInfo>> FindProcesses(string? name = null, int? pid = null,
            long? hwnd = null, int? age = null, CancellationToken token = default);
        Task<int> StartProcess(string path, CancellationToken token = default);
        Task<bool> KillProcess(int pid, CancellationToken token = default);
        Task<RunResult> RunProcess(string path, string[]? args = null, string? workingDir = null,
            int? timeoutMs = null, int? maxLines = null, CancellationToken token = default);
        Task<RegKey> ReadRegistry(string path, CancellationToken token = default);
        Task<bool> StartFtp(string? ports = null, string? user = null,
            string? pass = null, CancellationToken token = default, string? root = null);
        Task<bool> StopFtp(CancellationToken token = default);
        Task<string> FtpStatus(CancellationToken token = default);
        Task<bool> Update(string url, string? sha256 = null, CancellationToken token = default);
        Task<MemWatchResult> WatchMemory(int pid, int durationMs, int intervalMs,
            int maxChanges, int sampleBytes, MemType[]? types, CancellationToken token = default);
        Task<MemReadResult> ReadMemory(int pid, long address, int size, CancellationToken token = default);
        Task<List<MemRegion>> ListMemRegions(int pid, CancellationToken token = default);
    }
}