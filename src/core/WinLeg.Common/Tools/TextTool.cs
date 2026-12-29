using System.Text;

namespace WinLeg.Common.Tools
{
    public static class TextTool
    {
        public static string NewLine => "\r\n";

        public static string ToHex(byte[] data, int offset, int count)
        {
            var builder = new StringBuilder(count * 2);
            for (var i = 0; i < count; i++)
                builder.Append(data[offset + i].ToString("X2"));
            return builder.ToString();
        }
    }
}