namespace WinLeg.Common.Responses.Mem
{
    public sealed class MemRegion
    {
        public long A { get; set; }
        public long S { get; set; }
        public long Ab { get; set; }
        public MemProtect Ap { get; set; }
        public MemState St { get; set; }
        public MemProtect Pr { get; set; }
        public MemType Ty { get; set; }
    }
}