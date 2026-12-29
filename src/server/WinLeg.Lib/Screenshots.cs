using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using WinLeg.Common.Base;
using WinLeg.Common.Responses;

// ReSharper disable PossibleNullReferenceException
// ReSharper disable ConvertToNullCoalescingCompoundAssignment
// ReSharper disable MergeIntoPattern
// ReSharper disable ConvertToUsingDeclaration

namespace WinLeg.Lib
{
    public static class Screenshots
    {
        public static Screenshot Capture(long? hwnd = null, Screen screen = null)
        {
            if (hwnd == null || hwnd.Value == 0)
            {
                screen = screen ?? Screen.PrimaryScreen;
                return CaptureDesktop(screen);
            }
            return CaptureWindow(hwnd.Value);
        }

        private static Screenshot CaptureDesktop(Screen screen)
        {
            var bounds = screen.Bounds;
            using (var bmp = new Bitmap(bounds.Width, bounds.Height))
            using (var g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(bounds.X, bounds.Y, 0, 0, bmp.Size);
                return Encode(bmp);
            }
        }

        private static Screenshot CaptureWindow(long hwnd)
        {
            var handle = new IntPtr(hwnd);
            if (!User32.GetWindowRect(handle, out var rect))
            {
                throw new InvalidOperationException($"Invalid window handle {hwnd}!");
            }
            var width = rect.R - rect.L;
            var height = rect.B - rect.T;
            if (width <= 0 || height <= 0)
            {
                throw new InvalidOperationException($"Window {hwnd} has no visible area!");
            }
            using (var bmp = new Bitmap(width, height))
            using (var g = Graphics.FromImage(bmp))
            {
                var hdc = g.GetHdc();
                bool rendered;
                try
                {
                    rendered = User32.PrintWindow(handle, hdc, User32.PW_RENDERFULLCONTENT);
                }
                finally
                {
                    g.ReleaseHdc(hdc);
                }
                if (!rendered)
                {
                    g.CopyFromScreen(rect.L, rect.T, 0, 0, bmp.Size);
                }
                return Encode(bmp);
            }
        }

        private static Screenshot Encode(Bitmap bmp)
        {
            using (var ms = new MemoryStream())
            {
                bmp.Save(ms, ImageFormat.Png);
                return new Screenshot { F = ImgFormat.Png, W = bmp.Width, H = bmp.Height, B = ms.ToArray() };
            }
        }
    }
}