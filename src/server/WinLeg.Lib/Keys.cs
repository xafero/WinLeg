using System;
using WinLeg.Common.Base;
using static WinLeg.Lib.User32;

namespace WinLeg.Lib
{
    public static class Keys
    {
        public static void Down(Key key)
        {
            keybd_event((byte)key, 0, IsExtended(key) ? KEYEVENTF_EXTENDEDKEY : 0, UIntPtr.Zero);
        }

        public static void Up(Key key)
        {
            var flags = KEYEVENTF_KEYUP | (IsExtended(key) ? KEYEVENTF_EXTENDEDKEY : 0);
            keybd_event((byte)key, 0, flags, UIntPtr.Zero);
        }

        public static void Press(Key key)
        {
            Down(key);
            Up(key);
        }

        public static void Hotkey(Key[] keys)
        {
            foreach (var key in keys)
            {
                Down(key);
            }
            for (var i = keys.Length - 1; i >= 0; i--)
            {
                Up(keys[i]);
            }
        }

        public static void TypeText(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }
            foreach (var c in text)
            {
                keybd_event(0, (byte)c, KEYEVENTF_UNICODE, UIntPtr.Zero);
                keybd_event(0, (byte)c, KEYEVENTF_UNICODE | KEYEVENTF_KEYUP, UIntPtr.Zero);
            }
        }

        private static bool IsExtended(Key key)
            => key == Key.Home || key == Key.End ||
               key == Key.Left || key == Key.Up ||
               key == Key.Right || key == Key.Down ||
               key == Key.PageUp || key == Key.PageDown ||
               key == Key.Insert || key == Key.Delete;
    }
}