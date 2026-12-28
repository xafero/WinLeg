using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using WinLeg.Common.Base;
using WinLeg.Common.Responses;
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

        [McpServerTool(Name = "take_screenshot")]
        [Description("Take a screenshot of a computer")]
        public async Task<ImageContentBlock> TakeScreenshotAsync(
            [Description("The computer's ID")] string id,
            CancellationToken token = default
        ) => (await factory.Get(id).TakeScreenshot(token)).B.ToPng();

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