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
                result.Add(new WindowInfo
                {
                    H = hWnd.ToInt64(),
                    T = title.ToString(),
                    C = cls.ToString(),
                    V = IsWindowVisible(hWnd),
                    F = hWnd == foreground
                });
                return true;
            }, IntPtr.Zero);
            return result;
        }
    }
}