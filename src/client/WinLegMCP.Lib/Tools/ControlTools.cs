using System.ComponentModel;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Microsoft.Win32;
using ModelContextProtocol.Server;
using ImgBlock = ModelContextProtocol.Protocol.ImageContentBlock;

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