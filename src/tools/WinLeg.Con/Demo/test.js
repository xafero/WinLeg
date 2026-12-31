
win.listTopWindows(proc.Id)
    .filter(function (w) { return w.visible && w.title.indexOf("Simulator") >= 0; })
    .forEach(function (w) 
    {
        log("Sending to: " + w.title);
        win.sendHotkey(w.handle, "Ctrl+F5");
        win.sleep(500);
    });

