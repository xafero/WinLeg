using System.Runtime.InteropServices;

namespace WinLeg.Lib
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Point
    {
        public int X;
        public int Y;
    }
}