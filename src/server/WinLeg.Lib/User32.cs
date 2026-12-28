using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using WinLeg.Common;

namespace WinLeg.Lib
{
    public static class User32
    {
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        public static List<WindowInfoDto> ListWindows()
        {
            var result = new List<WindowInfoDto>();
            IntPtr foreground = GetForegroundWindow();
            EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                var title = new StringBuilder(256);
                GetWindowText(hWnd, title, title.Capacity);
                var cls = new StringBuilder(256);
                GetClassName(hWnd, cls, cls.Capacity);
                result.Add(new WindowInfoDto
                {
                    Handle = hWnd.ToInt64(),
                    Title = title.ToString(),
                    ClassName = cls.ToString(),
                    Visible = IsWindowVisible(hWnd),
                    IsForeground = hWnd == foreground
                });
                return true;
            }, IntPtr.Zero);
            return result;
        }
    }
}
