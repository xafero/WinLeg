using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WinLegMCP.Agents;
using WinLegMCP.Tools;

namespace WinLegMCP
{
    internal static class Program
    {
        private static async Task Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

            builder.Services.AddWinLegAgents(builder.Configuration);
            builder.Services
                .AddMcpServer()
                .WithStdioServerTransport()
                .AddErrorFilter()
                .WithTools<ControlTools>();

            await builder.Build().RunAsync();
        }
    }
}