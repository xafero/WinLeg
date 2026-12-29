namespace WinLeg.Common.Responses.Mem
{
    public enum MemState
    {
        Unknown = 0,

        Commit = 0x1000,
        Reserve = 0x2000,
        Free = 0x10000
    }
}