using Newtonsoft.Json.Linq;

namespace WinLeg.Common
{
    public static class Methods
    {
        public const string Auth = "auth";
        public const string Ping = "ping";
        public const string SystemInfo = "systemInfo";
        public const string ListWindows = "listWindows";
        public const string Screenshot = "screenshot";
        public const string Quit = "quit";
    }

    public sealed class Request
    {
        public long Id { get; set; }
        public string Method { get; set; }
        public JObject Params { get; set; }
    }

    public sealed class Error
    {
        public int Code { get; set; }
        public string Message { get; set; }
    }

    public sealed class Response
    {
        public long Id { get; set; }
        public object Result { get; set; }
        public Error Error { get; set; }
    }

    public sealed class AuthParams
    {
        public string Token { get; set; }
    }

    public sealed class ScreenshotParams
    {
        public string Format { get; set; }
        public int? MaxWidth { get; set; }
    }

    public sealed class SystemInfoDto
    {
        public string MachineName { get; set; }
        public string UserName { get; set; }
        public string OSVersion { get; set; }
        public int ProcessorCount { get; set; }
        public bool Is64BitOperatingSystem { get; set; }
        public string NetVersion { get; set; }
    }

    public sealed class WindowInfoDto
    {
        public long Handle { get; set; }
        public string Title { get; set; }
        public string ClassName { get; set; }
        public bool Visible { get; set; }
        public bool IsForeground { get; set; }
    }

    public sealed class ScreenshotDto
    {
        public string Format { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string DataBase64 { get; set; }
    }
}
