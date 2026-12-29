using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using WinLeg.Common.Responses.Mem;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using WinLeg.Common.Responses.Mem;
using static WinLeg.Common.Tools.TextTool;
using static WinLeg.Lib.Kernel32;
using static WinLeg.Common.Tools.TextTool;
using static WinLeg.Common.Tools.ByteTool;
using static WinLeg.Lib.Kernel32;
using MEMORY_BASIC_INFORMATION = WinLeg.Lib.MemBasicInfo;

// ReSharper disable InlineOutVariableDeclaration
// ReSharper disable InconsistentNaming

namespace WinLeg.Lib
{
    public static class MemWatcher
    {
        private const int ChunkSize = 1 * 1024 * 1024;
        private const int BlockSize = 4 * 1024;

        private sealed class CapturedRegion
        {
            public MemRegion Meta;
            public byte[] Data;
        }

        public static IntPtr OpenProc(int pid)
        {
            var acc = PROCESS_VM_READ | PROCESS_QUERY_INFORMATION;
            var handle = OpenProcess(acc, false, pid);
            if (handle == IntPtr.Zero)
                throw new InvalidOperationException("Failed to open process #" + pid + "!");

            return handle;
        }

        public static MemWatchResult Watch(int pid, int durationMs, int intervalMs,
            int maxChanges, int sampleBytes)
        {
            var name = GetProcName(pid);
            var handle = OpenProc(pid);
            try
            {
                var stopwatch = Stopwatch.StartNew();
                var baseline = Capture(handle);
                var previous = baseline;
                var changes = new List<MemChange>();
                var truncated = false;
                var completed = true;
                var step = 0;
                while (stopwatch.ElapsedMilliseconds < durationMs)
                {
                    Thread.Sleep(Math.Max(1, intervalMs));
                    Snapshot current;
                    try
                    {
                        current = Capture(handle);
                    }
                    catch (Exception)
                    {
                        completed = false;
                        break;
                    }
                    step++;
                    if (changes.Count < maxChanges)
                    {
                        truncated |= Diff(previous, current, step, stopwatch.ElapsedMilliseconds,
                            changes, maxChanges, sampleBytes);
                    }
                    previous = current;
                }
                return ToMemWatch(pid, name, durationMs, intervalMs, step,
                    baseline, previous, completed, truncated, changes);
            }
            finally
            {
                CloseHandle(handle);
            }
        }

        private static string GetProcName(int pid)
        {
            return Process.GetProcessById(pid).ProcessName;
        }

        private static MemWatchResult ToMemWatch(int pid, string name, int durationMs, int intervalMs, int step,
            Snapshot baseline, Snapshot previous, bool completed, bool truncated, List<MemChange> changes)
        {
            return new MemWatchResult
            {
                P = pid,
                N = name,
                D = durationMs,
                I = intervalMs,
                S = step,
                B = baseline.Count,
                F = previous.Count,
                C = completed,
                T = truncated,
                M = changes.ToArray()
            };
        }

        private sealed class Snapshot : SortedDictionary<ulong, CapturedRegion>
        {
        }

        private static Snapshot Capture(IntPtr handle)
        {
            var result = new Snapshot();
            var address = IntPtr.Zero;
            while (true)
            {
                MEMORY_BASIC_INFORMATION mbi;
                var mbiSize = Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION));
                var queried = VirtualQueryEx(handle, address, out mbi, new IntPtr(mbiSize));
                if (queried == IntPtr.Zero)
                {
                    break;
                }
                if (mbi.State == MemState.Commit && IsReadable(mbi.Protect) && (mbi.Protect & MemProtect.Guard) == 0)
                {
                    var baseAddress = mbi.BaseAddress.ToInt64();
                    var size = mbi.RegionSize.ToInt64();
                    if (size > 0)
                    {
                        result[(ulong)baseAddress] = new CapturedRegion
                        {
                            Meta = ToMemRegion(mbi, baseAddress, size),
                            Data = ReadRegion(handle, mbi.BaseAddress, size)
                        };
                    }
                }
                var next = mbi.BaseAddress.ToInt64() + mbi.RegionSize.ToInt64();
                if (next <= address.ToInt64())
                {
                    break;
                }
                address = new IntPtr(next);
            }
            return result;
        }

        private static MemRegion ToMemRegion(MEMORY_BASIC_INFORMATION mbi, long baseAddr, long size)
        {
            return new MemRegion
            {
                A = baseAddr,
                S = size,
                B = mbi.AllocationBase.ToInt64(),
                P = mbi.AllocationProtect,
                T = mbi.State,
                R = mbi.Protect,
                X = mbi.Type
            };
        }

        private static byte[] ReadRegion(IntPtr handle, IntPtr baseAddress, long size)
        {
            var data = new List<byte>();
            var offset = 0L;
            var chunk = new byte[ChunkSize];
            while (offset < size)
            {
                var toRead = (int)Math.Min(ChunkSize, size - offset);
                IntPtr read;
                if (!ReadProcessMemory(handle, new IntPtr(baseAddress.ToInt64() + offset),
                        chunk, toRead, out read) || read.ToInt64() <= 0)
                {
                    break;
                }
                for (var i = 0; i < read.ToInt64(); i++)
                {
                    data.Add(chunk[i]);
                }
                offset += read.ToInt64();
            }
            return data.ToArray();
        }

        private static bool IsReadable(MemProtect protect)
        {
            return (protect & (MemProtect.ReadOnly | MemProtect.ReadWrite |
                               MemProtect.WriteCopy | MemProtect.ExecuteRead |
                               MemProtect.ExecuteReadWrite | MemProtect.ExecuteWriteCopy)) != 0;
        }

        private static bool Diff(Snapshot previous, Snapshot current, int step, long atMs,
            List<MemChange> changes, int maxChanges, int sampleBytes)
        {
            var truncated = false;
            foreach (var pair in current)
            {
                CapturedRegion oldRegion;
                if (!previous.TryGetValue(pair.Key, out oldRegion))
                {
                    Add(ToMemChange(step, atMs, pair, sampleBytes));
                    continue;
                }
                var metaChanged = oldRegion.Meta.S != pair.Value.Meta.S
                                  || oldRegion.Meta.R != pair.Value.Meta.R
                                  || oldRegion.Meta.T != pair.Value.Meta.T
                                  || oldRegion.Meta.X != pair.Value.Meta.X
                                  || oldRegion.Meta.B != pair.Value.Meta.B;
                var ranges = GetChangedRanges(oldRegion.Data, pair.Value.Data, sampleBytes);
                if (metaChanged || ranges.Length > 0)
                {
                    long changed = 0;
                    foreach (var range in ranges)
                    {
                        changed += range.C;
                    }
                    Add(ToMemChange(metaChanged, step, atMs, pair, oldRegion, ranges, changed));
                }
            }
            foreach (var pair in previous)
            {
                if (!current.ContainsKey(pair.Key))
                {
                    Add(ToMemChangeR(step, atMs, pair, sampleBytes));
                }
            }
            return truncated;

            void Add(MemChange change)
            {
                if (changes.Count >= maxChanges)
                {
                    truncated = true;
                    return;
                }
                changes.Add(change);
            }
        }

        private static MemChange ToMemChangeR(int step, long atMs,
            KeyValuePair<ulong, CapturedRegion> pair, int sampleBytes)
        {
            return new MemChange
            {
                K = MemChangeKind.Removed,
                S = step,
                A = atMs,
                R = null,
                O = pair.Value.Meta,
                B = new MemChangeRange[0],
                W = ToHex(pair.Value.Data, 0, Math.Min(sampleBytes, pair.Value.Data.Length))
            };
        }

        private static MemChange ToMemChange(bool metaChanged, int step, long atMs,
            KeyValuePair<ulong, CapturedRegion> pair, CapturedRegion oldRegion,
            MemChangeRange[] ranges, long changed)
        {
            return new MemChange
            {
                K = metaChanged ? MemChangeKind.Meta : MemChangeKind.Changed,
                S = step,
                A = atMs,
                R = pair.Value.Meta,
                O = oldRegion.Meta,
                B = ranges,
                C = changed
            };
        }

        private static MemChange ToMemChange(int step, long atMs, KeyValuePair<ulong, CapturedRegion> pair,
            int sampleBytes)
        {
            return new MemChange
            {
                K = MemChangeKind.Added,
                S = step,
                A = atMs,
                R = pair.Value.Meta,
                O = null,
                B = new MemChangeRange[0],
                M = ToHex(pair.Value.Data, 0, Math.Min(sampleBytes, pair.Value.Data.Length))
            };
        }

        private static MemChangeRange[] GetChangedRanges(byte[] oldData, byte[] newData, int sampleLen)
        {
            var ranges = new List<MemChangeRange>();
            var common = Math.Min(oldData.Length, newData.Length);
            var block = 0;
            while (block * BlockSize < common)
            {
                var start = block * BlockSize;
                var end = Math.Min(common, start + BlockSize);
                if (!AreBytesEqual(oldData, newData, start, end))
                {
                    var blockEnd = end;
                    while (blockEnd < common && !AreBytesEqual(oldData, newData, blockEnd,
                               Math.Min(common, blockEnd + BlockSize)))
                    {
                        blockEnd = Math.Min(common, blockEnd + BlockSize);
                    }
                    var first = start;
                    while (oldData[first] == newData[first])
                    {
                        first++;
                    }
                    var last = blockEnd - 1;
                    while (oldData[last] == newData[last])
                    {
                        last--;
                    }
                    long differing = 0;
                    for (var i = first; i <= last; i++)
                    {
                        if (oldData[i] != newData[i])
                        {
                            differing++;
                        }
                    }
                    var length = last - first + 1;
                    var sample = Math.Min(sampleLen, length);
                    ranges.Add(ToMemRange(first, length, differing, oldData, sample, newData));
                    block = blockEnd / BlockSize;
                }
                else
                {
                    block++;
                }
            }
            return ranges.ToArray();
        }

        public static MemChangeRange ToMemRange(int first, long length,
            long differing, byte[] oldData, int sample, byte[] newData)
        {
            return new MemChangeRange
            {
                O = first,
                L = length,
                C = differing,
                D = ToHex(oldData, first, sample),
                N = ToHex(newData, first, sample),
                T = sample < length
            };
        }
    }
}