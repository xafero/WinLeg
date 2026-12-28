namespace WinLegMCP.API
{
    public record AgentConfig
    {
        public required string Id { get; init; }
        public required string Host { get; init; }
        public required int Port { get; init; }
        public required string Token { get; init; }
    }
}