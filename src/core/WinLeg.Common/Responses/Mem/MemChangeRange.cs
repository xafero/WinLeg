namespace WinLeg.Common.Responses.Mem
{
    public sealed class MemChangeRange
    {
        public long O { get; set; }
        public long L { get; set; }
        public long C { get; set; }
        public string Old { get; set; }
        public string New { get; set; }
        public bool T { get; set; }
    }
}