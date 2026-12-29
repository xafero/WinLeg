namespace WinLeg.Common.Requests.Mem
{
    public sealed class MemReadArg
    {
        public int P { get; set; }
        public long A { get; set; }
        public int? S { get; set; }
    }
}