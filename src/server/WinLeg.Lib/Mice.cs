using System;
using WinLeg.Common.Responses;
using static WinLeg.Lib.User32;

namespace WinLeg.Lib
{
    public static class Mice
    {
        public static bool Move(int x, int y)
            => SetCursorPos(x, y);

        public static MousePos Position()
        {
            GetCursorPos(out var point);
            return new MousePos { X = point.X, Y = point.Y };
        }

        public static void LeftDown()
            => mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);

        public static void LeftUp()
            => mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);

        public static void RightDown()
            => mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, UIntPtr.Zero);

        public static void RightUp()
            => mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, UIntPtr.Zero);

        public static void LeftClick(int? x, int? y)
        {
            MoveIfGiven(x, y);
            LeftDown();
            LeftUp();
        }

        public static void RightClick(int? x, int? y)
        {
            MoveIfGiven(x, y);
            RightDown();
            RightUp();
        }

        public static void Wheel(int delta, int? x, int? y)
        {
            MoveIfGiven(x, y);
            var dwData = unchecked((uint)delta);
            mouse_event(MOUSEEVENTF_WHEEL, 0, 0, dwData, UIntPtr.Zero);
        }

        private static void MoveIfGiven(int? x, int? y)
        {
            if (x.HasValue && y.HasValue)
            {
                Move(x.Value, y.Value);
            }
        }
    }
}