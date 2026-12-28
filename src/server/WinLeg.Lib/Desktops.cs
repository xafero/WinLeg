using System;
using System.Collections.Generic;
using System.Text;
using WinLeg.Common.Responses;
using static WinLeg.Lib.User32;

namespace WinLeg.Lib
{
    public static class Desktops
    {
        public static List<WindowInfo> ListWindows()
        {
            var result = new List<WindowInfo>();
            var foreground = GetForegroundWindow();
            EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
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
                result.Add(info);
                return true;
            }, IntPtr.Zero);
            return result;
        }
    }
}