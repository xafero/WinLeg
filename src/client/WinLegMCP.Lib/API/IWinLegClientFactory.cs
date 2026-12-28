using System.Collections.Generic;

namespace WinLegMCP.API
{
    public interface IWinLegClientFactory
    {
        IReadOnlyList<string> AgentIds { get; }
        IWinLegClient Get(string id);
    }
}