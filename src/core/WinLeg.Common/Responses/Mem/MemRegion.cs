using WinLeg.Common.Base;

namespace WinLeg.Common.Responses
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