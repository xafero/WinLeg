using System;
using System.Threading;
using static WinLeg.Lib.User32;
using K = System.Windows.Forms.Keys;

namespace WinLeg.Lib
{
    public class HotKeys
    {
        private const uint WM_SYSKEYDOWN = 0x0104u;
        private const uint WM_KEYDOWN = 0x0100u;
        private const uint WM_SYSKEYUP = 0x0105u;
        private const uint WM_KEYUP = 0x0101u;

        public static void Send(IntPtr hWnd, K hotkey)
        {
            var key = hotkey & K.KeyCode;
            var ctrl = (hotkey & K.Control) != 0;
            var shift = (hotkey & K.Shift) != 0;
            var alt = (hotkey & K.Alt) != 0;

            var target = GetWindowThreadProcessId(hWnd, out _);
            if (target == 0)
                throw new ArgumentException("Invalid window handle!", nameof(hWnd));

            var original = new byte[256];
            GetKeyboardState(original);

            var current = GetCurrentThreadId();
            if (!AttachThreadInput(current, target, true))
                throw new InvalidOperationException("Could not attach to the target thread!");

            try
            {
                GetKeyboardState(original);
                var modified = (byte[])original.Clone();
                SetKey(modified, K.ControlKey, ctrl);
                SetKey(modified, K.ShiftKey, shift);
                SetKey(modified, K.Menu, alt);
                SetKeyboardState(modified);

                var system = (alt && !ctrl) || key == K.F10;
                var down = system ? WM_SYSKEYDOWN : WM_KEYDOWN;
                var up = system ? WM_SYSKEYUP : WM_KEYUP;

                var lParam = 1 | (MapVirtualKey((uint)key, 0) << 16);
                if (IsExtended(key)) lParam |= 1u << 24;
                if (alt) lParam |= 1u << 29;

                PostMessage(hWnd, down, (IntPtr)(int)key, ToIntPtr(lParam));
                PostMessage(hWnd, up, (IntPtr)(int)key, ToIntPtr(lParam | 0xC0000000));

                Thread.Sleep(100);
            }
            finally
            {
                SetKeyboardState(original);
                AttachThreadInput(current, target, false);
            }
        }

        private static void SetKey(byte[] state, K key, bool pressed)
            => state[(int)key] = (byte)(pressed ? state[(int)key] | 0x80 : state[(int)key] & 0x7F);

        private static bool IsExtended(K key)
        {
            switch (key)
            {
                case K.Insert:
                case K.Delete:
                case K.Home:
                case K.End:
                case K.PageUp:
                case K.PageDown:
                case K.Left:
                case K.Right:
                case K.Up:
                case K.Down:
                case K.Divide:
                case K.NumLock:
                    return true;
                default:
                    return false;
            }
        }

        private static IntPtr ToIntPtr(uint value) => unchecked((IntPtr)(int)value);
    }
}