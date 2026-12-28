using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WinLeg.Common.Responses;

// ReSharper disable UnusedMember.Global

namespace WinLegMCP.API
{
    public interface IWinLegClient
    {
        string Id { get; }

        Task<bool> Ping(CancellationToken token = default);
        Task<SystemInfo> GetSystemInfo(CancellationToken token = default);
        Task<List<WindowInfo>> ListWindows(CancellationToken token = default);
        Task<Screenshot> TakeScreenshot(CancellationToken token = default);
        Task<bool> MoveMouse(int x, int y, CancellationToken token = default);
        Task<bool> MouseLeftDown(CancellationToken token = default);
        Task<bool> MouseLeftUp(CancellationToken token = default);
        Task<bool> MouseLeftClick(int? x = null, int? y = null, CancellationToken token = default);
        Task<bool> MouseRightDown(CancellationToken token = default);
        Task<bool> MouseRightUp(CancellationToken token = default);
        Task<bool> MouseRightClick(int? x = null, int? y = null, CancellationToken token = default);
        Task<bool> MouseWheel(int delta, int? x = null, int? y = null, CancellationToken token = default);
        Task<MousePos> GetMousePosition(CancellationToken token = default);
        Task<bool> Update(string url, string? sha256 = null, CancellationToken token = default);
    }
}