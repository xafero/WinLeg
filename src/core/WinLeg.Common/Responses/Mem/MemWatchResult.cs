namespace WinLeg.Common.Responses.Mem
{
    public sealed class MemWatchResult
    {
        public int P { get; set; }
        public string N { get; set; }
        public long D { get; set; }
        public long I { get; set; }
        public int Steps { get; set; }
        public int BaselineRegions { get; set; }
        public int FinalRegions { get; set; }
        public bool Completed { get; set; }
        public bool Truncated { get; set; }
        public MemChange[] Changes { get; set; }
    }
}