// The small bridge between the browser and the C# game.
// C# decides everything; this file only paints the grid and passes on keys and touches.

window.starSwarm = {
    start(game) {
        // The same 16 colors a Windows terminal uses, in ConsoleColor order.
        const colors = [
            "#0C0C0C", "#0037DA", "#13A10E", "#3A96DD", "#C50F1F", "#881798", "#C19C00", "#CCCCCC",
            "#767676", "#3B78FF", "#16C60C", "#61D6D6", "#E74856", "#B4009E", "#F9F1A5", "#F2F2F2",
        ];
        const gameKeys = ["arrowleft", "arrowright", "arrowup", "arrowdown", "w", "a", "s", "d", " ", "enter", "p", "q", "escape"];

        const canvas = document.getElementById("screen");
        const pen = canvas.getContext("2d");
        let columns = 0, rows = 0;
        let lastText = "", lastTime = performance.now();

        // Makes the canvas as big as fits in the window. Each character is twice as tall as it is wide.
        function resize() {
            const cellWidth = Math.min(window.innerWidth / columns, window.innerHeight / rows / 2);
            const sharpness = window.devicePixelRatio || 1;   // phones pack several dots in one pixel
            canvas.style.width = cellWidth * columns + "px";
            canvas.style.height = cellWidth * 2 * rows + "px";
            canvas.width = Math.round(cellWidth * columns * sharpness);
            canvas.height = Math.round(cellWidth * 2 * rows * sharpness);
            lastText = "";                                    // resizing wipes the canvas: paint again
        }

        function paint(text) {
            const cellWidth = canvas.width / columns, cellHeight = canvas.height / rows;
            const cells = columns * rows;
            pen.fillStyle = colors[0];
            pen.fillRect(0, 0, canvas.width, canvas.height);
            pen.font = `${cellHeight * 0.83}px Consolas, "Cascadia Mono", Menlo, "Roboto Mono", monospace`;
            pen.textAlign = "center";
            pen.textBaseline = "middle";
            for (let i = 0; i < cells; i++) {
                if (text[i] === " ") continue;
                pen.fillStyle = colors[text.charCodeAt(cells + i) - 65];
                pen.fillText(text[i], (i % columns + 0.5) * cellWidth, (Math.floor(i / columns) + 0.5) * cellHeight);
            }
        }

        function nextFrame(now) {
            const elapsed = Math.max(0, (now - lastTime) / 1000);
            lastTime = now;
            const frame = game.invokeMethod("NextFrame", elapsed, window.innerWidth, window.innerHeight);

            if (frame.columns !== columns || frame.rows !== rows) {
                columns = frame.columns;
                rows = frame.rows;
                resize();
            }
            if (frame.text !== lastText) {
                paint(frame.text);
                lastText = frame.text;
            }
            if (frame.close) window.close();                  // the browser may refuse; C# handles that
            requestAnimationFrame(nextFrame);
        }

        // --- Keyboard
        window.addEventListener("keydown", e => {
            const key = e.key.toLowerCase();
            if (e.ctrlKey || e.altKey || e.metaKey || !gameKeys.includes(key)) return;
            e.preventDefault();                               // stop Space from scrolling the page
            game.invokeMethod("KeyDown", key);
        });
        window.addEventListener("keyup", e => game.invokeMethod("KeyUp", e.key.toLowerCase()));

        // --- Touch (the mouse works too). Only the first finger steers, but any finger can press a button.
        let finger = null;
        const columnUnder = e => {
            const box = canvas.getBoundingClientRect();
            return (e.clientX - box.left) / box.width * columns;
        };
        const rowUnder = e => {
            const box = canvas.getBoundingClientRect();
            return (e.clientY - box.top) / box.height * rows;
        };
        const steer = e => game.invokeMethod("TouchMove", columnUnder(e), rowUnder(e));
        window.addEventListener("pointerdown", e => {
            if (e.button !== 0) return;
            const maySteer = game.invokeMethod("Tap", columnUnder(e), rowUnder(e));
            if (!maySteer || finger !== null) return;
            finger = e.pointerId;
            steer(e);
        });
        window.addEventListener("pointermove", e => {
            if (e.pointerId === finger) steer(e);
        });
        const letGo = e => {
            if (e.pointerId !== finger) return;
            finger = null;
            game.invokeMethod("TouchEnd");
        };
        window.addEventListener("pointerup", letGo);
        window.addEventListener("pointercancel", letGo);

        // --- Switching to another tab or app pauses the game
        const lostFocus = () => {
            finger = null;
            game.invokeMethod("LostFocus");
        };
        window.addEventListener("blur", lostFocus);
        document.addEventListener("visibilitychange", () => { if (document.hidden) lostFocus(); });

        window.addEventListener("resize", resize);
        game.invokeMethod("SetTouchScreen", window.matchMedia("(pointer: coarse)").matches);
        requestAnimationFrame(nextFrame);
    },
};
