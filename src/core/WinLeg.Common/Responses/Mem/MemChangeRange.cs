namespace WinLeg.Common.Responses
{
    public sealed class MemChangeRange
    {
        public long O { get; set; } // offset within the region
        public long L { get; set; } // length in bytes
        public long C { get; set; } // number of bytes that actually differ
        public string Old { get; set; } // hex of previous bytes (truncated to the sample size)
        public string New { get; set; } // hex of new bytes (truncated to the sample size)
        public bool T { get; set; } // true when Old/New were truncated
    }
}