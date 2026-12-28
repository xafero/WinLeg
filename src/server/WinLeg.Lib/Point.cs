using System.Runtime.InteropServices;

namespace WinLeg.Common.Responses
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Point
    {
        public int X;
        public int Y;
    }
}