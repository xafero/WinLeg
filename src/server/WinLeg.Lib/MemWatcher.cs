using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using WinLeg.Common.Responses.Mem;
using static WinLeg.Lib.MemReader;
using static WinLeg.Common.Tools.TextTool;
using static WinLeg.Lib.Kernel32;
using static WinLeg.Common.Tools.ByteTool;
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
            public ulong Hash;
        }

        public static MemWatchResult Watch(int pid, int durationMs, int intervalMs,
            int maxChanges, int sampleBytes, MemType[] types)
        {
            var name = GetProcName(pid);
            var handle = OpenProc(pid);
            try
            {
                var baseline = Capture(handle, types);
                var stopwatch = Stopwatch.StartNew();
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
                        current = Capture(handle, types);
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
            using (var proc = Process.GetProcessById(pid))
                return proc.ProcessName;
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

        private static Snapshot Capture(IntPtr handle, MemType[] types)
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
                if (mbi.State == MemState.Commit && IsReadable(mbi.Protect) && (mbi.Protect & MemProtect.Guard) == 0
                    && (types == null || types.Length == 0 || Array.IndexOf(types, mbi.Type) >= 0))
                {
                    var baseAddress = mbi.BaseAddress.ToInt64();
                    var size = mbi.RegionSize.ToInt64();
                    if (size > 0)
                    {
                        ulong hash;
                        var data = ReadRegion(handle, mbi.BaseAddress, size, out hash);
                        result[(ulong)baseAddress] = new CapturedRegion
                        {
                            Meta = ToMemRegion(mbi),
                            Data = data,
                            Hash = hash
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

        private static byte[] ReadRegion(IntPtr handle, IntPtr baseAddress, long size, out ulong hash)
        {
            var data = new byte[size];
            var offset = 0L;
            var chunk = Marshal.AllocHGlobal(ChunkSize);
            hash = 14695981039346656037UL;
            try
            {
                while (offset < size)
                {
                    var toRead = (int)Math.Min(ChunkSize, size - offset);
                    UIntPtr read;
                    if (!ReadProcessMemory(handle, new IntPtr(baseAddress.ToInt64() + offset),
                            chunk, new UIntPtr((uint)toRead), out read) || read.ToUInt64() <= 0)
                    {
                        break;
                    }
                    var count = (int)read.ToUInt64();
                    Marshal.Copy(chunk, data, (int)offset, count);
                    hash = Hash(data, (int)offset, count, hash);
                    offset += (long)read.ToUInt64();
                }
            }
            finally
            {
                Marshal.FreeHGlobal(chunk);
            }
            if (offset < size)
            {
                Array.Resize(ref data, (int)offset);
            }
            unchecked
            {
                hash ^= (ulong)data.Length;
                hash *= 1099511628211UL;
            }
            return data;
        }

        private static ulong Hash(byte[] data, int offset, int count, ulong hash)
        {
            var end = offset + count;
            while (offset + 8 <= end)
            {
                unchecked
                {
                    hash ^= BitConverter.ToUInt64(data, offset);
                    hash *= 1099511628211UL;
                }
                offset += 8;
            }
            while (offset < end)
            {
                unchecked
                {
                    hash ^= data[offset];
                    hash *= 1099511628211UL;
                }
                offset++;
            }
            return hash;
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
                    Add(ToMemAdded(step, atMs, pair, sampleBytes));
                    continue;
                }
                var metaChanged = oldRegion.Meta.S != pair.Value.Meta.S
                                  || oldRegion.Meta.R != pair.Value.Meta.R
                                  || oldRegion.Meta.T != pair.Value.Meta.T
                                  || oldRegion.Meta.X != pair.Value.Meta.X
                                  || oldRegion.Meta.B != pair.Value.Meta.B;
                if (!metaChanged && oldRegion.Hash == pair.Value.Hash)
                {
                    continue;
                }
                var ranges = GetChangedRanges(oldRegion.Data, pair.Value.Data, sampleBytes);
                if (metaChanged || ranges.Length > 0)
                {
                    long changed = 0;
                    foreach (var range in ranges)
                    {
                        changed += range.C;
                    }
                    Add(ToMemChanged(metaChanged, step, atMs, pair, oldRegion, ranges, changed));
                }
            }
            foreach (var pair in previous)
            {
                if (!current.ContainsKey(pair.Key))
                {
                    Add(ToMemRemoved(step, atMs, pair, sampleBytes));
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

        private static MemChange ToMemRemoved(int step, long atMs,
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

        private static MemChange ToMemChanged(bool metaChanged, int step, long atMs,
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

        private static MemChange ToMemAdded(int step, long atMs, KeyValuePair<ulong, CapturedRegion> pair,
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