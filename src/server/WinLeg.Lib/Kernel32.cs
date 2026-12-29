using System;
using System.Runtime.InteropServices;

// ReSharper disable InconsistentNaming

namespace WinLeg.Lib
{
    public static class Kernel32
    {
        internal const uint PROCESS_VM_READ = 0x0010;
        internal const uint PROCESS_QUERY_INFORMATION = 0x0400;

        internal const uint MEM_COMMIT = 0x1000;
        internal const uint PAGE_NOACCESS = 0x01;
        internal const uint PAGE_READONLY = 0x02;
        internal const uint PAGE_READWRITE = 0x04;
        internal const uint PAGE_WRITECOPY = 0x08;
        internal const uint PAGE_EXECUTE_READ = 0x20;
        internal const uint PAGE_EXECUTE_READWRITE = 0x40;
        internal const uint PAGE_EXECUTE_WRITECOPY = 0x80;
        internal const uint PAGE_GUARD = 0x100;

        // IntPtr fields keep the struct layout correct on both 32- and 64-bit
        // (BaseAddress / AllocationBase / RegionSize are all SIZE_T-sized).
        [StructLayout(LayoutKind.Sequential)]
        internal struct MEMORY_BASIC_INFORMATION
        {
            public IntPtr BaseAddress;
            public IntPtr AllocationBase;
            public uint AllocationProtect;
            public IntPtr RegionSize;
            public uint State;
            public uint Protect;
            public uint Type;
        }

        [DllImport("kernel32", SetLastError = true)]
        internal static extern IntPtr OpenProcess(uint dwDesiredAccess,
            bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32", SetLastError = true)]
        internal static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32", SetLastError = true)]
        internal static extern IntPtr VirtualQueryEx(IntPtr hProcess, IntPtr lpAddress,
            out MEMORY_BASIC_INFORMATION lpBuffer, IntPtr dwLength);

        [DllImport("kernel32", SetLastError = true)]
        internal static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress,
            byte[] lpBuffer, int dwSize, out IntPtr lpNumberOfBytesRead);
    }
}