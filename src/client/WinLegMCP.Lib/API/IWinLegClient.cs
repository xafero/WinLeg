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
    }
}