using System.ComponentModel;
using ModelContextProtocol.Server;

// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
#pragma warning disable CA1822

namespace WinLegMCP.Tools
{
    [McpServerToolType]
    public class ControlTools
    {
        [McpServerTool(Name = "get_system_info", UseStructuredContent = true)]
        [Description("Get basic system info")]
        public string GetSystemInfo()
            => "TODO some system info TODO";
    }
}