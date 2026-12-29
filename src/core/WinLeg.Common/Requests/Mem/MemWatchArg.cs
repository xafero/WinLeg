using WinLeg.Common.Responses.Mem;

namespace WinLeg.Common.Requests.Mem
{
    public sealed class MemWatchArg
    {
        public int P { get; set; }
        public int? D { get; set; }
        public int? I { get; set; }
        public int? C { get; set; }
        public int? S { get; set; }
        public MemType[] T { get; set; }
    }
}