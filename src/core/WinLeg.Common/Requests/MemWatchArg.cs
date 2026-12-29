namespace WinLeg.Common.Requests
{
    public sealed class MemWatchArg
    {
        public int P { get; set; } // pid
        public int? D { get; set; } // duration in ms (default 5000)
        public int? I { get; set; } // poll interval in ms (default 500)
        public int? C { get; set; } // max changes to report (default 200)
        public int? S { get; set; } // max bytes of old/new data per changed range (default 32)
    }
}