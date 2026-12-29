using WinLeg.Common.Base;

namespace WinLeg.Common.Responses
{
    public sealed class MemChange
    {
        public MemChangeKind K { get; set; }
        public int Step { get; set; }
        public long At { get; set; }
        public MemRegion Region { get; set; }
        public MemRegion OldRegion { get; set; }
        public MemChangeRange[] Ranges { get; set; }
        public long ChangedBytes { get; set; }
        public string Sample { get; set; }
        public string OldSample { get; set; }
    }
}