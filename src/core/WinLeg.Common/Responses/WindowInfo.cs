namespace WinLeg.Common.Responses
{
    public sealed class WindowInfo
    {
        public long H { get; set; }
        public string T { get; set; }
        public string C { get; set; }
        public bool V { get; set; }
        public bool F { get; set; }
        public RectI R { get; set; }
    }
}