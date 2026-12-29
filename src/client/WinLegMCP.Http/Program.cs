using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using WinLegMCP.Agents;
using WinLegMCP.Tools;

namespace WinLegMCP
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddWinLegAgents(builder.Configuration);
            builder.Services
                .AddMcpServer()
                .WithHttpTransport(o => { o.Stateless = true; })
                .AddErrorFilter()
                .WithTools<ControlTools>();

            builder.Services.AddCors(o =>
            {
                o.AddDefaultPolicy(p =>
                {
                    p.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            var app = builder.Build();
            app.MapMcp();
            app.UseCors();

            app.Run();
        }
    }
}