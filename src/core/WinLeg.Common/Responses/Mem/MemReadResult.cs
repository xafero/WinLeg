namespace WinLeg.Common.Responses.Mem
{
    public sealed class MemReadResult
    {
        public int P { get; set; }
        public long A { get; set; }
        public int S { get; set; }
        public int R { get; set; }
        public string D { get; set; }
    }
}
