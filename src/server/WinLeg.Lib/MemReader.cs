using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using WinLeg.Common.Responses.Mem;
using static WinLeg.Common.Tools.TextTool;
using static WinLeg.Lib.Kernel32;
using MEMORY_BASIC_INFORMATION = WinLeg.Lib.MemBasicInfo;

// ReSharper disable MemberCanBePrivate.Global

namespace WinLeg.Lib
{
    public static class MemReader
    {
        public static IntPtr OpenProc(int pid)
        {
            var acc = PROCESS_VM_READ | PROCESS_QUERY_INFORMATION;
            var handle = Kernel32.OpenProcess(acc, false, pid);
            if (handle == IntPtr.Zero)
                throw new InvalidOperationException("Failed to open process #" + pid + "!");

            return handle;
        }

        internal static MemRegion ToMemRegion(MEMORY_BASIC_INFORMATION mbi)
        {
            return new MemRegion
            {
                A = mbi.BaseAddress.ToInt64(),
                S = mbi.RegionSize.ToInt64(),
                B = mbi.AllocationBase.ToInt64(),
                P = mbi.AllocationProtect,
                T = mbi.State,
                R = mbi.Protect,
                X = mbi.Type
            };
        }

        public static MemRegion[] GetRegions(int pid)
        {
            var handle = OpenProc(pid);
            try
            {
                var result = new List<MemRegion>();
                var address = IntPtr.Zero;
                var mbiSize = Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION));
                var length = new IntPtr(mbiSize);
                while (true)
                {
                    if (VirtualQueryEx(handle, address, out var mbi, length) == IntPtr.Zero)
                    {
                        break;
                    }
                    if (mbi.State == MemState.Commit
                        && IsReadable(mbi.Protect)
                        && (mbi.Protect & MemProtect.Guard) == 0)
                    {
                        var reg = ToMemRegion(mbi);
                        result.Add(reg);
                    }
                    var next = mbi.BaseAddress.ToInt64() + mbi.RegionSize.ToInt64();
                    if (next <= address.ToInt64())
                    {
                        break;
                    }
                    address = new IntPtr(next);
                }
                return result.ToArray();
            }
            finally
            {
                CloseHandle(handle);
            }
        }

        private static bool IsReadable(MemProtect protect)
        {
            return (protect & (MemProtect.ReadOnly | MemProtect.ReadWrite | MemProtect.WriteCopy
                               | MemProtect.ExecuteRead | MemProtect.ExecuteReadWrite
                               | MemProtect.ExecuteWriteCopy)) != 0;
        }

        public static MemReadResult ToMemResult(int pid, long address, int size, byte[] bytes)
        {
            return new MemReadResult
            {
                P = pid,
                A = address,
                S = size,
                R = bytes.Length,
                D = ToHex(bytes, 0, bytes.Length)
            };
        }

        public static MemReadResult Read(int pid, long address, int size)
        {
            var handle = OpenProc(pid);
            try
            {
                var data = new List<byte>();
                var offset = 0L;
                var chunk = new byte[size];
                while (offset < size)
                {
                    var toRead = (int)Math.Min(size - offset, chunk.Length);
                    var baseAddress = new IntPtr(address + offset);
                    if (!ReadProcessMemory(handle, baseAddress, chunk, toRead, out var read)
                        || read.ToInt64() <= 0)
                    {
                        break;
                    }
                    for (var i = 0; i < read.ToInt64(); i++)
                    {
                        data.Add(chunk[i]);
                    }
                    offset += read.ToInt64();
                }
                if (data.Count == 0)
                {
                    throw new InvalidOperationException($"Failed to read memory at 0x{address:X} in process #{pid}!");
                }
                var bytes = data.ToArray();
                return ToMemResult(pid, address, size, bytes);
            }
            finally
            {
                CloseHandle(handle);
            }
        }
    }
}