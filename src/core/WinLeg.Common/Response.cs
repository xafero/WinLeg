using WinLeg.Common.Base;

namespace WinLeg.Common
{
    public sealed class Response
    {
        public long I { get; set; }
        public object R { get; set; }
        public Error E { get; set; }
    }
}