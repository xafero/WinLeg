using ModelContextProtocol.Protocol;

namespace WinLegMCP.Tools
{
    public static class McpExt
    {
        public static ImageContentBlock ToPng(this byte[] bytes)
        {
            const string pngMime = "image/png";
            return ImageContentBlock.FromBytes(bytes, pngMime);
        }
    }
}