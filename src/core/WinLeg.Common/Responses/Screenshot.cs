using WinLeg.Common.Base;

namespace WinLeg.Common.Responses
{
    public sealed class Screenshot
    {
        public ImgFormat F { get; set; }
        public int W { get; set; }
        public int H { get; set; }
        public byte[] B { get; set; }
    }
}