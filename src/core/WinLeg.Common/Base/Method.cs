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
        getFrontApp,
        getWindowText,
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
        keyDown,
        keyUp,
        keyPress,
        hotkey,
        typeText,
        getMenuBar,
        clickMenuItem,
        clickButton,
        listChildWindows,
        activateWindow,
        findProcesses,
        startProcess,
        killProcess,
        runProcess,
        readRegistry,
        startFtp,
        stopFtp,
        ftpStatus,
        update,
        watchMemory,
        procMemRead,
        procMemRegions,
        quit
    }
}