using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WinLegMCP.API;

// ReSharper disable UnusedMethodReturnValue.Global

namespace WinLegMCP.Agents
{
    public static class WinLegServiceExt
    {
        public static IServiceCollection AddWinLegAgents(this IServiceCollection svc, IConfiguration config)
        {
            var agents = config.GetSection("Agents").Get<List<AgentConfig>>();
            if (agents == null || agents.Count == 0)
            {
                var envHost = Environment.GetEnvironmentVariable("WINLEG_HOST");
                var envPort = Environment.GetEnvironmentVariable("WINLEG_PORT");
                var envToken = Environment.GetEnvironmentVariable("WINLEG_TOKEN");
                agents = new List<AgentConfig>
                {
                    new()
                    {
                        Id = "default",
                        Host = envHost ?? "127.0.0.1",
                        Port = int.TryParse(envPort, out var port) ? port : 18765,
                        Token = envToken ?? "winleg"
                    }
                };
            }
            svc.AddSingleton<IWinLegClientFactory>(_ => new WinLegClientFactory(agents));
            return svc;
        }
    }
}