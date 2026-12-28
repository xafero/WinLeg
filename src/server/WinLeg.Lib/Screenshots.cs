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
        public static Screenshot Capture(Screen screen = null)
        {
            screen = screen ?? Screen.PrimaryScreen;
            var bounds = screen.Bounds;
            using (var bmp = new Bitmap(bounds.Width, bounds.Height))
            using (var g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(bounds.X, bounds.Y, 0, 0, bmp.Size);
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