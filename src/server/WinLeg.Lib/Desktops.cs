using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using WinLeg.Common.Responses;
using static WinLeg.Lib.User32;

namespace WinLeg.Lib
{
    public static class Desktops
    {
        public static List<WindowInfo> ListWindows(int? processId = null)
        {
            var result = new List<WindowInfo>();
            var foreground = GetForegroundWindow();
            EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                GetWindowThreadProcessId(hWnd, out var pid);
                if (processId == null || pid == processId)
                    result.Add(CreateInfo(hWnd, foreground));
                return true;
            }, IntPtr.Zero);
            return result;
        }

        public static FrontApp GetFrontApp()
        {
            var foreground = GetForegroundWindow();
            if (foreground == IntPtr.Zero)
            {
                throw new InvalidOperationException("No foreground window!");
            }
            GetWindowThreadProcessId(foreground, out var pid);
            if (pid == 0)
            {
                throw new InvalidOperationException("Foreground window has no owning process!");
            }
            var windows = new List<WindowInfo>();
            EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                if (IsWindowVisible(hWnd)
                    && GetWindowThreadProcessId(hWnd, out var windowPid) != 0
                    && windowPid == pid)
                {
                    windows.Add(CreateInfo(hWnd, foreground));
                }
                return true;
            }, IntPtr.Zero);
            return new FrontApp { P = CreateProcInfo(pid, foreground), W = windows };
        }

        private static ProcInfo CreateProcInfo(uint pid, IntPtr foreground)
        {
            using (var proc = Process.GetProcessById((int)pid))
            {
                var ageMinutes = 0.0;
                try
                {
                    ageMinutes = (DateTime.Now - proc.StartTime).TotalMinutes;
                }
                catch (Exception)
                {
                    // Ignore!
                }
                return new ProcInfo
                {
                    P = proc.Id,
                    N = proc.ProcessName,
                    E = SafeMainModule(proc),
                    H = foreground.ToInt64(),
                    T = WindowText(foreground.ToInt64()),
                    A = ageMinutes,
                    W = SafeWorkingSet(proc)
                };
            }
        }

        private static string SafeMainModule(Process proc)
        {
            try
            {
                return proc.MainModule?.FileName ?? string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        private static long SafeWorkingSet(Process proc)
        {
            try
            {
                return proc.WorkingSet64;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public static string WindowText(long handle)
        {
            var ptr = new IntPtr(handle);
            if (ptr == IntPtr.Zero || !IsWindow(ptr))
            {
                throw new InvalidOperationException($"Invalid window handle {handle}!");
            }
            var buffer = new StringBuilder(256);
            GetWindowText(ptr, buffer, buffer.Capacity);
            return buffer.ToString();
        }

        public static List<WindowInfo> ListChildWindows(long parent, bool descendants, string textFilter)
        {
            var result = new List<WindowInfo>();
            var parentPtr = new IntPtr(parent);
            EnumChildWindows(parentPtr, delegate(IntPtr hWnd, IntPtr lParam)
            {
                if (!descendants && GetParent(hWnd) != parentPtr)
                {
                    return true;
                }
                var info = CreateInfo(hWnd, IntPtr.Zero);
                if (Matches(info, textFilter))
                {
                    result.Add(info);
                }
                return true;
            }, IntPtr.Zero);
            return result;
        }

        private static bool Matches(WindowInfo info, string textFilter)
        {
            if (string.IsNullOrEmpty(textFilter))
            {
                return true;
            }
            return info.T != null && info.T.IndexOf(textFilter, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static bool Activate(long handle)
        {
            var control = new IntPtr(handle);
            if (control == IntPtr.Zero || !IsWindow(control))
            {
                return false;
            }
            var top = GetAncestor(control, GA_ROOT);
            if (top == IntPtr.Zero)
            {
                top = control;
            }
            if (IsIconic(top))
            {
                ShowWindow(top, SW_RESTORE);
            }
            else if (!IsWindowVisible(top))
            {
                ShowWindow(top, SW_SHOW);
            }
            var foreWin = GetForegroundWindow();
            if (foreWin == top)
            {
                return true;
            }
            var myThread = GetCurrentThreadId();
            var destThr = GetWindowThreadProcessId(top, out _);
            var foreThr = foreWin != IntPtr.Zero ? GetWindowThreadProcessId(foreWin, out _) : 0;
            var attachedFore = false;
            var attachedDst = false;
            try
            {
                if (foreThr != 0 && foreThr != myThread)
                {
                    attachedFore = AttachThreadInput(myThread, foreThr, true);
                }
                if (destThr != 0 && destThr != myThread)
                {
                    attachedDst = AttachThreadInput(myThread, destThr, true);
                }
                keybd_event(0x12, 0, KEYEVENTF_EXTENDEDKEY, UIntPtr.Zero);
                keybd_event(0x12, 0, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, UIntPtr.Zero);
                BringWindowToTop(top);
                SetForegroundWindow(top);
                SetActiveWindow(top);
                SetFocus(control);
                return GetFocus() == control;
            }
            finally
            {
                if (attachedDst)
                {
                    AttachThreadInput(myThread, destThr, false);
                }
                if (attachedFore)
                {
                    AttachThreadInput(myThread, foreThr, false);
                }
            }
        }

        public static bool ClickButton(long handle)
        {
            var ptr = new IntPtr(handle);
            if (!IsWindow(ptr))
            {
                return false;
            }
            Activate(handle);
            return PostMessage(ptr, BM_CLICK, IntPtr.Zero, IntPtr.Zero) != IntPtr.Zero;
        }

        private static WindowInfo CreateInfo(IntPtr hWnd, IntPtr foreground)
        {
            var title = new StringBuilder(256);
            GetWindowText(hWnd, title, title.Capacity);
            var cls = new StringBuilder(256);
            GetClassName(hWnd, cls, cls.Capacity);
            var info = new WindowInfo
            {
                H = hWnd.ToInt64(),
                T = title.ToString(),
                C = cls.ToString(),
                V = IsWindowVisible(hWnd),
                F = hWnd == foreground
            };
            if (GetWindowRect(hWnd, out var rect))
            {
                info.R = new RectI { B = rect.B, L = rect.L, R = rect.R, T = rect.T };
            }
            return info;
        }
    }
}