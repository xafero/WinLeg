using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using WinLeg.Common.Base;
using WinLeg.Common.Responses;
using WinLeg.Common.Responses.Mem;
using WinLegMCP.API;

// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming

namespace WinLegMCP.Tools
{
    [McpServerToolType]
    public class ControlTools(IWinLegClientFactory factory)
    {
        [McpServerTool(Name = "list_computers")]
        [Description("List the configured computers")]
        public List<string> ListComputers()
            => [.. factory.AgentIds];

        [McpServerTool(Name = "ping")]
        [Description("Check that a computer is reachable and authenticated")]
        public Task<bool> Ping(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).Ping(token);

        [McpServerTool(Name = "get_system_info", UseStructuredContent = true)]
        [Description("Get basic system info from a computer")]
        public Task<SystemInfo> GetSystemInfo(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).GetSystemInfo(token);

        [McpServerTool(Name = "list_windows", UseStructuredContent = true)]
        [Description("List the top-level windows on a computer")]
        public Task<List<WindowInfo>> ListWindows(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).ListWindows(token);

        [McpServerTool(Name = "get_front_app", UseStructuredContent = true)]
        [Description("Get the foreground process and its main top-level visible windows")]
        public Task<FrontApp> GetFrontApp(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).GetFrontApp(token);

        [McpServerTool(Name = "get_window_text")]
        [Description("Get the text of a window")]
        public Task<string> GetWindowText(
            [Description("The computer's ID")] string id,
            [Description("The window handle")] long hwnd,
            CancellationToken token = default
        ) => factory.Get(id).GetWindowText(hwnd, token);

        [McpServerTool(Name = "take_screenshot")]
        [Description("Take a screenshot of the entire desktop or one window")]
        public async Task<ImageContentBlock> TakeScreenshotAsync(
            [Description("The computer's ID")] string id,
            [Description("Optional window handle")] long? hwnd = null,
            CancellationToken token = default
        ) => (await factory.Get(id).TakeScreenshot(hwnd, token)).B.ToPng();

        [McpServerTool(Name = "move_mouse")]
        [Description("Move the mouse cursor to the given absolute screen coordinates")]
        public Task<bool> MoveMouse(
            [Description("The computer's ID")] string id,
            [Description("Absolute X coordinate")] int x,
            [Description("Absolute Y coordinate")] int y,
            CancellationToken token = default
        ) => factory.Get(id).MoveMouse(x, y, token);

        [McpServerTool(Name = "mouse_left_down")]
        [Description("Press the left mouse button at the current cursor position")]
        public Task<bool> MouseLeftDown(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).MouseLeftDown(token);

        [McpServerTool(Name = "mouse_left_up")]
        [Description("Release the left mouse button at the current cursor position")]
        public Task<bool> MouseLeftUp(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).MouseLeftUp(token);

        [McpServerTool(Name = "mouse_left_click")]
        [Description("Left-click")]
        public Task<bool> MouseLeftClick(
            [Description("The computer's ID")] string id,
            [Description("Optional absolute X coordinate")] int? x = null,
            [Description("Optional absolute Y coordinate")] int? y = null,
            CancellationToken token = default
        ) => factory.Get(id).MouseLeftClick(x, y, token);

        [McpServerTool(Name = "mouse_right_down")]
        [Description("Press the right mouse button at the current cursor position")]
        public Task<bool> MouseRightDown(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).MouseRightDown(token);

        [McpServerTool(Name = "mouse_right_up")]
        [Description("Release the right mouse button at the current cursor position")]
        public Task<bool> MouseRightUp(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).MouseRightUp(token);

        [McpServerTool(Name = "mouse_right_click")]
        [Description("Right-click")]
        public Task<bool> MouseRightClick(
            [Description("The computer's ID")] string id,
            [Description("Optional absolute X coordinate")] int? x = null,
            [Description("Optional absolute Y coordinate")] int? y = null,
            CancellationToken token = default
        ) => factory.Get(id).MouseRightClick(x, y, token);

        [McpServerTool(Name = "mouse_wheel")]
        [Description("Scroll the mouse wheel (positive delta scrolls up, negative scrolls down)")]
        public Task<bool> MouseWheel(
            [Description("The computer's ID")] string id,
            [Description("Wheel delta")] int delta,
            [Description("Optional absolute X coordinate")] int? x = null,
            [Description("Optional absolute Y coordinate")] int? y = null,
            CancellationToken token = default
        ) => factory.Get(id).MouseWheel(delta, x, y, token);

        [McpServerTool(Name = "get_mouse_pos", UseStructuredContent = true)]
        [Description("Get the current mouse cursor position")]
        public Task<PointI> GetMousePos(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).GetMousePos(token);

        [McpServerTool(Name = "key_down")]
        [Description("Press and hold a key")]
        public Task<bool> KeyDown(
            [Description("The computer's ID")] string id,
            [Description("One key")] Key key,
            CancellationToken token = default
        ) => factory.Get(id).KeyDown(key, token);

        [McpServerTool(Name = "key_up")]
        [Description("Release a key previously held")]
        public Task<bool> KeyUp(
            [Description("The computer's ID")] string id,
            [Description("One key")] Key key,
            CancellationToken token = default
        ) => factory.Get(id).KeyUp(key, token);

        [McpServerTool(Name = "key_press")]
        [Description("Press and release a key")]
        public Task<bool> KeyPress(
            [Description("The computer's ID")] string id,
            [Description("One key")] Key key,
            CancellationToken token = default
        ) => factory.Get(id).KeyPress(key, token);

        [McpServerTool(Name = "hotkey")]
        [Description("Press a key combination (pressed in order and released in reverse)")]
        public Task<bool> Hotkey(
            [Description("The computer's ID")] string id,
            [Description("Two or more keys")] Key[] keys,
            CancellationToken token = default
        ) => factory.Get(id).Hotkey(keys, token);

        [McpServerTool(Name = "type_text")]
        [Description("Type text into the focused window")]
        public Task<bool> TypeText(
            [Description("The computer's ID")] string id,
            [Description("Text to type")] string text,
            CancellationToken token = default
        ) => factory.Get(id).TypeText(text, token);

        [McpServerTool(Name = "get_menu_bar", UseStructuredContent = true)]
        [Description("Get the menu bar of a window")]
        public Task<List<MenuItem>> GetMenuBar(
            [Description("The computer's ID")] string id,
            [Description("The window handle")] long hwnd,
            CancellationToken token = default
        ) => factory.Get(id).GetMenuBar(hwnd, token);

        [McpServerTool(Name = "click_menu_item")]
        [Description("Click a menu item by id or menu position")]
        public Task<bool> ClickMenuItem(
            [Description("The computer's ID")] string id,
            [Description("The window handle")] long hwnd,
            [Description("Menu item id (or menu handle in hex followed by # and pos)")] string item,
            CancellationToken token = default
        ) => factory.Get(id).ClickMenuItem(hwnd, item, token);

        [McpServerTool(Name = "click_button")]
        [Description("Click a button by handle")]
        public Task<bool> ClickButton(
            [Description("The computer's ID")] string id,
            [Description("The button handle")] long hwnd,
            CancellationToken token = default
        ) => factory.Get(id).ClickButton(hwnd, token);

        [McpServerTool(Name = "list_child_windows", UseStructuredContent = true)]
        [Description("List child windows of a parent window")]
        public Task<List<WindowInfo>> ListChildWindows(
            [Description("The computer's ID")] string id,
            [Description("Parent window handle")] long parent,
            [Description("Include all descendants")] bool descendants = false,
            [Description("Optional text filter")] string? textFilter = null,
            CancellationToken token = default
        ) => factory.Get(id).ListChildWindows(parent, descendants, textFilter, token);

        [McpServerTool(Name = "activate_window")]
        [Description("Activate and focus a window")]
        public Task<bool> ActivateWindow(
            [Description("The computer's ID")] string id,
            [Description("The window handle")] long hwnd,
            CancellationToken token = default
        ) => factory.Get(id).ActivateWindow(hwnd, token);

        [McpServerTool(Name = "find_processes", UseStructuredContent = true)]
        [Description("Find running processes")]
        public Task<List<ProcInfo>> FindProcesses(
            [Description("The computer's ID")] string id,
            [Description("Optional name filter, with * wildcard")] string? name = null,
            [Description("Optional pid filter")] int? pid = null,
            [Description("Optional window handle filter")] long? hwnd = null,
            [Description("Optional max age in minutes")] int? age = null,
            CancellationToken token = default
        ) => factory.Get(id).FindProcesses(name, pid, hwnd, age, token);

        [McpServerTool(Name = "start_process")]
        [Description("Start a process by path")]
        public Task<int> StartProcess(
            [Description("The computer's ID")] string id,
            [Description("Path of the file to run")] string path,
            CancellationToken token = default
        ) => factory.Get(id).StartProcess(path, token);

        [McpServerTool(Name = "kill_process")]
        [Description("Kill a process by pid")]
        public Task<bool> KillProcess(
            [Description("The computer's ID")] string id,
            [Description("The process id")] int pid,
            CancellationToken token = default
        ) => factory.Get(id).KillProcess(pid, token);

        [McpServerTool(Name = "run_process", UseStructuredContent = true)]
        [Description("Run a process and capture its output")]
        public Task<RunResult> RunProcess(
            [Description("The computer's ID")] string id,
            [Description("Path of the file to run")] string path,
            [Description("Optional start arguments")] string[]? args = null,
            [Description("Optional working directory")] string? workingDir = null,
            [Description("Optional timeout in millisec")] int? timeoutMs = null,
            [Description("Optional maximum lines")] int? maxLines = null,
            CancellationToken token = default
        ) => factory.Get(id).RunProcess(path, args, workingDir, timeoutMs, maxLines, token);

        [McpServerTool(Name = "read_registry", UseStructuredContent = true)]
        [Description("Read a registry key and its subkeys")]
        public Task<RegKey> ReadRegistry(
            [Description("The computer's ID")] string id,
            [Description("The registry path")] string path,
            CancellationToken token = default
        ) => factory.Get(id).ReadRegistry(path, token);

        [McpServerTool(Name = "start_ftp_server", Destructive = true)]
        [Description("Start the embedded FTP server for upload/download")]
        public Task<bool> StartFtpServer(
            [Description("The computer's ID")] string id,
            [Description("Optional FTP ports")] string? ports = "12021 ; 12032 ; 12033 ; 12034",
            [Description("Optional user")] string? user = "guest",
            [Description("Optional pass")] string? pass = "guest",
            CancellationToken token = default
        ) => factory.Get(id).StartFtp(ports, user, pass, token);

        [McpServerTool(Name = "stop_ftp_server")]
        [Description("Stop the embedded FTP server")]
        public Task<bool> StopFtpServer(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).StopFtp(token);

        [McpServerTool(Name = "ftp_status")]
        [Description("Shows the embedded FTP server's endpoint while alive")]
        public Task<string> FtpStatus(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => factory.Get(id).FtpStatus(token);

        [McpServerTool(Name = "watch_memory", UseStructuredContent = true)]
        [Description("Snapshot a process's memory, then poll it for the given duration")]
        public Task<MemWatchResult> WatchMemory(
            [Description("The computer's ID")] string id,
            [Description("The process id to observe")] int pid,
            [Description("Watch duration in millisec")] int durationMs = 5000,
            [Description("Poll interval in millisec")] int intervalMs = 500,
            [Description("Maximum changes to report")] int maxChanges = 200,
            [Description("Max bytes of data sampled")] int sampleBytes = 32,
            [Description("Kind of regions to watch")] MemType[]? types = null,
            CancellationToken token = default
        ) => factory.Get(id).WatchMemory(pid, durationMs, intervalMs, maxChanges, sampleBytes, types, token);

        [McpServerTool(Name = "proc_mem_read", UseStructuredContent = true)]
        [Description("Read bytes from a process's memory")]
        public Task<MemReadResult> ProcMemRead(
            [Description("The computer's ID")] string id,
            [Description("The process id")] int pid,
            [Description("Address to start from")] long address = 0,
            [Description("Number of bytes to read")] int size = 256,
            CancellationToken token = default
        ) => factory.Get(id).ReadMemory(pid, address, size, token);

        [McpServerTool(Name = "proc_mem_regions", UseStructuredContent = true)]
        [Description("List a process's memory regions")]
        public Task<List<MemRegion>> ProcMemRegions(
            [Description("The computer's ID")] string id,
            [Description("The process id")] int pid,
            CancellationToken token = default
        ) => factory.Get(id).ListMemRegions(pid, token);

        [McpServerTool(Name = "update")]
        [Description("Updates the computer tray application to the newest version")]
        public Task<bool> Update(
            [Description("The computer's ID")] string id,
            [Description("URL of the update archive")] string url,
            [Description("Optional expected SHA-256 hash")] string? sha256 = null,
            CancellationToken token = default
        ) => factory.Get(id).Update(url, sha256, token);
    }
}