using System;
using System.Threading;
using Jurassic;
using Jurassic.Library;
using WinLeg.Lib;
using D = System.Collections.Generic.Dictionary<string, object>;

// ReSharper disable UnusedMember.Global

namespace WinLeg.Core
{
    public class WinApi : ObjectInstance
    {
        public WinApi(ScriptEngine engine) : base(engine)
        {
            PopulateFunctions();
        }

        [JSFunction(Name = "findProcesses")]
        public ArrayInstance FindProcesses(string name)
        {
            var processes = ProcTool.GetAllByName(name);
            return Engine.ToArray(processes, x => new D
            {
                ["id"] = x.Id,
                ["name"] = x.ProcessName,
            });
        }

        [JSFunction(Name = "listTopWindows")]
        public ArrayInstance ListTopWindows(int processId)
        {
            var pid = Parsing.ToNullable(processId);
            var windows = Desktops.ListWindows(pid);
            return Engine.ToArray(windows, x => new D
            {
                ["handle"] = (int)x.H,
                ["title"] = x.T,
                ["class"] = x.C,
                ["visible"] = x.V,
                ["focus"] = x.F
            });
        }

        [JSFunction(Name = "sendHotkey")]
        public void SendHotkey(int handle, string hotkey)
        {
            var hWnd = new IntPtr(handle);
            HotKeys.Send(hWnd, Parsing.ParseKey(hotkey));
        }

        [JSFunction(Name = "sleep")]
        public void Sleep(int milliseconds)
        {
            Thread.Sleep(milliseconds);
        }

        [JSFunction(Name = "quit")]
        public void Quit()
        {
            ConTerm.Quit();
        }
    }
}