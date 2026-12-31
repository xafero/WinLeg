
sim = { };

win.listTopWindows(proc.Id)
    .filter(function (w) { return w.visible && w.title.indexOf("Simulator") >= 0; })
    .forEach(function (w) 
    {
        sim.step = function ()
        {
            log("Sending to: " + w.title);
            win.sendHotkey(w.handle, "F8");
            win.sleep(50);
        }
    });

