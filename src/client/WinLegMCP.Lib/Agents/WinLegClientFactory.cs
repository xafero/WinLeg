using System;
using System.Collections.Generic;
using System.Linq;
using WinLegMCP.API;

namespace WinLegMCP.Agents
{
    public sealed class WinLegClientFactory : IWinLegClientFactory, IDisposable
    {
        private readonly Dictionary<string, IWinLegClient> _clients;

        public WinLegClientFactory(IEnumerable<AgentConfig> configs)
        {
            var oc = StringComparer.OrdinalIgnoreCase;
            _clients = configs.ToDictionary(c => c.Id!,
                c => (IWinLegClient)new WinLegTcpClient(c), oc);
        }

        public IReadOnlyList<string> AgentIds => _clients.Keys.ToList();

        public IWinLegClient Get(string id)
        {
            if (!_clients.TryGetValue(id, out var client))
            {
                throw new KeyNotFoundException(
                    $"Unknown WinLeg agent '{id}'. Configured agents: {string.Join(", ", AgentIds)}");
            }
            return client;
        }

        public void Dispose()
        {
            foreach (var client in _clients.Values)
            {
                (client as IDisposable)?.Dispose();
            }
        }
    }
}