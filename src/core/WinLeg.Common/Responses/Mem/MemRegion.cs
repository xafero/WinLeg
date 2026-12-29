namespace WinLeg.Common.Responses.Mem
{
    public sealed class MemRegion
    {
        public long A { get; set; }
        public long S { get; set; }
        public long B { get; set; }
        public MemProtect P { get; set; }
        public MemState T { get; set; }
        public MemProtect R { get; set; }
        public MemType X { get; set; }
    }
}