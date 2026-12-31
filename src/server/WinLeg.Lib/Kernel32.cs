using System;
using System.Runtime.InteropServices;
using MEMORY_BASIC_INFORMATION = WinLeg.Lib.MemBasicInfo;

// ReSharper disable InconsistentNaming

namespace WinLeg.Lib
{
    public static class Kernel32
    {
        internal const uint PROCESS_VM_READ = 0x0010;
        internal const uint PROCESS_QUERY_INFORMATION = 0x0400;

        [DllImport("kernel32", SetLastError = true)]
        internal static extern uint GetCurrentThreadId();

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

        [DllImport("kernel32", SetLastError = true)]
        internal static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress,
            IntPtr lpBuffer, UIntPtr nSize, out UIntPtr lpNumberOfBytesRead);
    }
}