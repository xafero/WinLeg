using ModelContextProtocol;

namespace WinLegMCP.Agents
{
    public sealed class WinLegAgentError : McpException
    {
        public WinLegAgentError(int code, string message) : base($"WinLeg agent error {code}: {message}")
        {
            Code = code;
        }

        public int Code { get; }
    }
}