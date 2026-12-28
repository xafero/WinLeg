using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using WinLeg.Common;

namespace WinLeg.Lib
{
    public static class Screenshot
    {
        public static ScreenshotDto Capture(int? maxWidth)
        {
            var bounds = System.Windows.Forms.Screen.PrimaryScreen.Bounds;
            using (var bmp = new Bitmap(bounds.Width, bounds.Height))
            using (var g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(bounds.X, bounds.Y, 0, 0, bmp.Size);
                if (maxWidth.HasValue && maxWidth.Value > 0 && maxWidth.Value < bmp.Width)
                {
                    int height = (int)Math.Round((double)bmp.Height * maxWidth.Value / bmp.Width);
                    using (var resized = new Bitmap(maxWidth.Value, height))
                    using (var rg = Graphics.FromImage(resized))
                    {
                        rg.DrawImage(bmp, 0, 0, resized.Width, resized.Height);
                        return Encode(resized);
                    }
                }
                return Encode(bmp);
            }
        }

        private static ScreenshotDto Encode(Bitmap bmp)
        {
            using (var ms = new MemoryStream())
            {
                bmp.Save(ms, ImageFormat.Png);
                return new ScreenshotDto
                {
                    Format = "png",
                    Width = bmp.Width,
                    Height = bmp.Height,
                    DataBase64 = Convert.ToBase64String(ms.ToArray())
                };
            }
        }
    }
}
