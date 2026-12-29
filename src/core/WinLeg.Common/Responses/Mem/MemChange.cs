namespace WinLeg.Common.Responses.Mem
{
    public sealed class MemChange
    {
        public MemChangeKind K { get; set; }
        public int S { get; set; }
        public long A { get; set; }
        public MemRegion R { get; set; }
        public MemRegion O { get; set; }
        public MemChangeRange[] B { get; set; }
        public long C { get; set; }
        public string M { get; set; }
        public string W { get; set; }
    }
}