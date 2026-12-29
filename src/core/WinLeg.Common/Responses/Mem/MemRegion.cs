namespace WinLeg.Common.Responses
{
    // One memory region as reported by VirtualQueryEx.
    public sealed class MemRegion
    {
        public long A { get; set; } // base address
        public long S { get; set; } // region size in bytes
        public long Ab { get; set; } // allocation base
        public uint Ap { get; set; } // allocation protect
        public uint St { get; set; } // state (e.g. 0x1000 = MEM_COMMIT)
        public uint Pr { get; set; } // protect
        public uint Ty { get; set; } // type (0x1000000 image, 0x40000 mapped, 0x20000 private)
    }
}