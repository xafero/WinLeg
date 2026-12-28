using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using WinLeg.Common.Responses;
using static WinLeg.Lib.User32;

namespace WinLeg.Lib
{
    public static class Menus
    {
        public static List<MenuItem> ListMenuBar(long handle)
        {
            var result = new List<MenuItem>();
            var hMenu = GetMenu(new IntPtr(handle));
            if (hMenu == IntPtr.Zero)
            {
                return result;
            }
            Collect(new IntPtr(handle), hMenu, result);
            return result;
        }

        public static bool ClickMenuItem(long handle, string item)
        {
            var ptr = new IntPtr(handle);
            if (!IsWindow(ptr) || string.IsNullOrEmpty(item))
            {
                return false;
            }
            var parts = item.Split('#');
            if (parts.Length == 2)
            {
                var menu = long.Parse(parts[0], NumberStyles.HexNumber);
                var pos = int.Parse(parts[1]);
                return PostMessage(ptr, WM_MENUCOMMAND, new IntPtr(pos), new IntPtr(menu)) != IntPtr.Zero;
            }
            var id = uint.Parse(item);
            return PostMessage(ptr, WM_COMMAND, new IntPtr(id), IntPtr.Zero) != IntPtr.Zero;
        }

        private static void Collect(IntPtr hwnd, IntPtr hMenu, List<MenuItem> into)
        {
            var count = GetMenuItemCount(hMenu);
            for (var i = 0; i < count; i++)
            {
                var buffer = Marshal.AllocHGlobal(256 * sizeof(char));
                try
                {
                    var info = new MenuItemInfo
                    {
                        cbSize = (uint)Marshal.SizeOf(typeof(MenuItemInfo)),
                        fMask = MIIM_FTYPE | MIIM_STATE | MIIM_ID | MIIM_SUBMENU | MIIM_STRING,
                        dwTypeData = buffer,
                        cch = 256
                    };
                    if (!GetMenuItemInfo(hMenu, (uint)i, true, ref info))
                    {
                        continue;
                    }
                    var item = new MenuItem
                    {
                        H = hwnd.ToInt64(),
                        I = info.wID,
                        P = hMenu.ToInt64().ToString("x") + "#" + i,
                        T = Marshal.PtrToStringUni(buffer) ?? string.Empty,
                        S = (info.fType & MFT_SEPARATOR) != 0,
                        C = (info.fState & MFS_CHECKED) != 0,
                        E = (info.fState & MFS_DISABLED) == 0,
                        K = new List<MenuItem>()
                    };
                    if (info.hSubMenu != IntPtr.Zero)
                    {
                        Collect(hwnd, info.hSubMenu, item.K);
                    }
                    into.Add(item);
                }
                finally
                {
                    Marshal.FreeHGlobal(buffer);
                }
            }
        }
    }
}