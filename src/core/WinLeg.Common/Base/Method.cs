// ReSharper disable InconsistentNaming

namespace WinLeg.Common.Base
{
    public enum Method
    {
        Unknown = 0,

        auth,
        ping,
        pong,
        systemInfo,
        listWindows,
        screenshot,
        mouseMove,
        mouseLeftDown,
        mouseLeftUp,
        mouseLeftClick,
        mouseRightDown,
        mouseRightUp,
        mouseRightClick,
        mouseWheel,
        mousePosition,
        update,
        quit
    }
}