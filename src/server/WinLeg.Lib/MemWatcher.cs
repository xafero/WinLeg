using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using WinLeg.Common.Responses;
using static WinLeg.Lib.Kernel32;

// ReSharper disable InconsistentNaming

namespace WinLeg.Lib
{
    // Takes a baseline snapshot of a process's readable memory, polls it for a
    // while, and reports only what changed: regions that appeared/disappeared,
    // regions whose metadata changed, and coalesced byte ranges that differ.
    // Only the previous snapshot is kept (in the agent, never sent to the
    // consumer), so a 1.6 GB process costs one in-memory copy, not a transfer.
    public static class MemWatcher
    {
        private const int ChunkSize = 1024 * 1024; // read in 1 MiB chunks, never one giant allocation
        private const int BlockSize = 4096; // diff granularity for coalescing changed ranges

        private sealed class CapturedRegion
        {
            public MemRegion Meta;
            public byte[] Data; // bytes actually read (may be shorter than Meta.S on a partial read)
        }

        public static MemWatchResult Watch(int pid, int durationMs, int intervalMs,
            int maxChanges, int sampleBytes)
        {
            var name = Process.GetProcessById(pid).ProcessName;
            var handle = OpenProcess(PROCESS_VM_READ | PROCESS_QUERY_INFORMATION, false, pid);
            if (handle == IntPtr.Zero)
            {
                throw new InvalidOperationException("Failed to open process #" + pid + "!");
            }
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
                        completed = false; // process died / handle went away: keep what we have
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
                return new MemWatchResult
                {
                    P = pid,
                    N = name,
                    D = durationMs,
                    I = intervalMs,
                    Steps = step,
                    BaselineRegions = baseline.Count,
                    FinalRegions = previous.Count,
                    Completed = completed,
                    Truncated = truncated,
                    Changes = changes.ToArray()
                };
            }
            finally
            {
                CloseHandle(handle);
            }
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
                var queried = VirtualQueryEx(handle, address, out mbi,
                    new IntPtr(Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION))));
                if (queried == IntPtr.Zero)
                {
                    break;
                }
                if (mbi.State == MEM_COMMIT && IsReadable(mbi.Protect) && (mbi.Protect & PAGE_GUARD) == 0)
                {
                    var baseAddress = mbi.BaseAddress.ToInt64();
                    var size = mbi.RegionSize.ToInt64();
                    if (size > 0)
                    {
                        result[(ulong)baseAddress] = new CapturedRegion
                        {
                            Meta = new MemRegion
                            {
                                A = baseAddress,
                                S = size,
                                Ab = mbi.AllocationBase.ToInt64(),
                                Ap = mbi.AllocationProtect,
                                St = mbi.State,
                                Pr = mbi.Protect,
                                Ty = mbi.Type
                            },
                            Data = ReadRegion(handle, mbi.BaseAddress, size)
                        };
                    }
                }
                var next = mbi.BaseAddress.ToInt64() + mbi.RegionSize.ToInt64();
                if (next <= address.ToInt64())
                {
                    break; // guard against a non-advancing query looping forever
                }
                address = new IntPtr(next);
            }
            return result;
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
                if (!ReadProcessMemory(handle, new IntPtr(baseAddress.ToInt64() + offset), chunk, toRead, out read)
                    || read.ToInt64() <= 0)
                {
                    break; // partial read: keep what we got, diffs will be over the common prefix
                }
                for (var i = 0; i < read.ToInt64(); i++)
                {
                    data.Add(chunk[i]);
                }
                offset += read.ToInt64();
            }
            return data.ToArray();
        }

        private static bool IsReadable(uint protect)
        {
            return (protect & (PAGE_READONLY | PAGE_READWRITE | PAGE_WRITECOPY
                               | PAGE_EXECUTE_READ | PAGE_EXECUTE_READWRITE | PAGE_EXECUTE_WRITECOPY)) != 0;
        }

        // Returns true when the change list hit maxChanges.
        private static bool Diff(Snapshot previous, Snapshot current, int step, long atMs,
            List<MemChange> changes, int maxChanges, int sampleBytes)
        {
            var truncated = false;
            foreach (var pair in current)
            {
                CapturedRegion oldRegion;
                if (!previous.TryGetValue(pair.Key, out oldRegion))
                {
                    Add(new MemChange
                    {
                        K = "added", Step = step, At = atMs, Region = pair.Value.Meta,
                        OldRegion = null, Ranges = new MemChangeRange[0],
                        Sample = ToHex(pair.Value.Data, 0, Math.Min(sampleBytes, pair.Value.Data.Length))
                    });
                    continue;
                }
                var metaChanged = oldRegion.Meta.S != pair.Value.Meta.S
                                  || oldRegion.Meta.Pr != pair.Value.Meta.Pr
                                  || oldRegion.Meta.St != pair.Value.Meta.St
                                  || oldRegion.Meta.Ty != pair.Value.Meta.Ty
                                  || oldRegion.Meta.Ab != pair.Value.Meta.Ab;
                var ranges = ChangedRanges(oldRegion.Data, pair.Value.Data, sampleBytes);
                if (metaChanged || ranges.Length > 0)
                {
                    long changed = 0;
                    foreach (var range in ranges)
                    {
                        changed += range.C;
                    }
                    Add(new MemChange
                    {
                        K = metaChanged ? "meta" : "changed", Step = step, At = atMs,
                        Region = pair.Value.Meta, OldRegion = oldRegion.Meta,
                        Ranges = ranges, ChangedBytes = changed
                    });
                }
            }
            foreach (var pair in previous)
            {
                if (!current.ContainsKey(pair.Key))
                {
                    Add(new MemChange
                    {
                        K = "removed", Step = step, At = atMs, Region = null,
                        OldRegion = pair.Value.Meta, Ranges = new MemChangeRange[0],
                        OldSample = ToHex(pair.Value.Data, 0, Math.Min(sampleBytes, pair.Value.Data.Length))
                    });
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

        // Coalesces differing 4 KiB blocks into ranges trimmed to the exact
        // differing span, sampling up to sampleBytes of old/new data from
        // its start (the whole span when it fits, T=false).
        private static MemChangeRange[] ChangedRanges(byte[] oldData, byte[] newData, int sampleBytes)
        {
            var ranges = new List<MemChangeRange>();
            var common = Math.Min(oldData.Length, newData.Length);
            var block = 0;
            while (block * BlockSize < common)
            {
                var start = block * BlockSize;
                var end = Math.Min(common, start + BlockSize);
                if (!BytesEqual(oldData, newData, start, end))
                {
                    var blockEnd = end;
                    while (blockEnd < common && !BytesEqual(oldData, newData, blockEnd,
                               Math.Min(common, blockEnd + BlockSize)))
                    {
                        blockEnd = Math.Min(common, blockEnd + BlockSize);
                    }
                    // Trim to the exact first/last differing byte, so a single
                    // changed byte reports L=1 and its full old/new value
                    // instead of a whole 4 KiB block with a 32-byte sample.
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
                    var sample = Math.Min(sampleBytes, length);
                    ranges.Add(new MemChangeRange
                    {
                        O = first,
                        L = length,
                        C = differing,
                        Old = ToHex(oldData, first, sample),
                        New = ToHex(newData, first, sample),
                        T = sample < length
                    });
                    block = blockEnd / BlockSize;
                }
                else
                {
                    block++;
                }
            }
            return ranges.ToArray();
        }

        private static bool BytesEqual(byte[] a, byte[] b, int start, int end)
        {
            for (var i = start; i < end; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }
            return true;
        }

        private static string ToHex(byte[] data, int offset, int count)
        {
            var builder = new StringBuilder(count * 2);
            for (var i = 0; i < count; i++)
            {
                builder.Append(data[offset + i].ToString("X2"));
            }
            return builder.ToString();
        }
    }
}