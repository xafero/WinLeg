namespace WinLeg.Common.Responses
{
    public sealed class MemChange
    {
        // Kind: "added" (region appeared), "removed" (region disappeared),
        // "meta" (same base, size/protect/type changed), "changed" (same region, bytes differ).
        public string K { get; set; }
        public int Step { get; set; } // poll number, 1-based (baseline is step 0)
        public long At { get; set; } // ms since the baseline snapshot
        public MemRegion Region { get; set; } // current region (null for "removed")
        public MemRegion OldRegion { get; set; } // previous region (null for "added")
        public MemChangeRange[] Ranges { get; set; } // byte ranges that differ (empty for added/removed)
        public long ChangedBytes { get; set; } // total differing bytes across Ranges
        public string Sample { get; set; } // hex of the first sample bytes of the current region (added only)
        public string OldSample { get; set; } // hex of the first sample bytes of the previous region (removed only)
    }
}