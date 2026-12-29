namespace WinLeg.Common.Responses
{
    public sealed class MemWatchResult
    {
        public int P { get; set; } // pid
        public string N { get; set; } // process name
        public long D { get; set; } // requested duration in ms
        public long I { get; set; } // poll interval in ms
        public int Steps { get; set; } // number of polls after the baseline
        public int BaselineRegions { get; set; }
        public int FinalRegions { get; set; }
        public bool Completed { get; set; } // false when the process died or an error stopped the watch early
        public bool Truncated { get; set; } // true when more changes occurred than C allowed
        public MemChange[] Changes { get; set; }
    }
}