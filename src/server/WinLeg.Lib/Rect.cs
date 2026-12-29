using System.Runtime.InteropServices;

namespace WinLeg.Lib
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Rect
    {
        public int L;
        public int T;
        public int R;
        public int B;
    }
}