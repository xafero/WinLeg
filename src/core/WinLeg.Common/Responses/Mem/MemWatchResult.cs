namespace WinLeg.Common.Responses.Mem
{
    public sealed class MemWatchResult
    {
        public int P { get; set; }
        public string N { get; set; }
        public long D { get; set; }
        public long I { get; set; }
        public int S { get; set; }
        public int B { get; set; }
        public int F { get; set; }
        public bool C { get; set; }
        public bool T { get; set; }
        public MemChange[] M { get; set; }
    }
}