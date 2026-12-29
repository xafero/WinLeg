using System;
using System.Runtime.InteropServices;
using WinLeg.Common.Responses.Mem;

namespace WinLeg.Lib
{
    /// <summary>
    /// MEMORY_BASIC_INFORMATION
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct MemBasicInfo
    {
        public IntPtr BaseAddress;
        public IntPtr AllocationBase;
        public MemProtect AllocationProtect;
        public IntPtr RegionSize;
        public MemState State;
        public MemProtect Protect;
        public MemType Type;
    }
}