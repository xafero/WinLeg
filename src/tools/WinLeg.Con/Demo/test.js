
sim = {};
cnt = 0;

win.listTopWindows(proc.Id)
    .filter(function (w) {
        return w.visible && w.title.indexOf("Simulator") >= 0;
    })
    .forEach(function (w) {
        sim.step = function () {
            cnt++;
            log("#" + cnt + " - Sending to '" + w.title + "'");
            win.sendHotkey(w.handle, "F8");
        }
        sim.stepAuto = function () {
            while (true) {
                this.step();
                win.sleep(100);
            }
        }
    });

