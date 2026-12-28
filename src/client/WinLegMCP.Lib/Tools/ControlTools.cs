using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using WinLeg.Common.Responses;
using WinLegMCP.API;

// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming

namespace WinLegMCP.Tools
{
    [McpServerToolType]
    public class ControlTools(IWinLegClientFactory factory)
    {
        [McpServerTool(Name = "list_computers")]
        [Description("List the configured computers")]
        public List<string> ListComputers()
            => [.. factory.AgentIds];

        [McpServerTool(Name = "ping")]
        [Description("Check that a computer is reachable and authenticated")]
        public Task<bool> Ping(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).Ping(token);

        [McpServerTool(Name = "get_system_info", UseStructuredContent = true)]
        [Description("Get basic system info from a computer.")]
        public Task<SystemInfo> GetSystemInfo(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).GetSystemInfo(token);

        [McpServerTool(Name = "list_windows", UseStructuredContent = true)]
        [Description("List the top-level windows on a computer.")]
        public Task<List<WindowInfo>> ListWindows(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).ListWindows(token);

        [McpServerTool(Name = "take_screenshot")]
        [Description("Take a screenshot of a computer.")]
        public async Task<ImageContentBlock> TakeScreenshotAsync(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => (await factory.Get(id).TakeScreenshot(token)).B.ToPng();
    }
}