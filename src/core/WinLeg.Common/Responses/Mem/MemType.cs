namespace WinLeg.Common.Responses.Mem
{
    public enum MemType
    {
        Unknown = 0,

        Private = 0x20000,
        Mapped = 0x40000,
        Image = 0x1000000
    }
}