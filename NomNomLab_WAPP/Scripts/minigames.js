// ============================================================
// Nom Nom Lab mini-games
// Five little games run here in the browser. When the kid wins we call
// miniGameDone() so the Session page can show the Continue button.
// The game data comes from window.MG_DATA (set on the page).
// ============================================================

(function () {
    var box = document.getElementById("minigame");
    var msg = document.getElementById("mgMsg");
    if (!box) return;

    var kind = box.getAttribute("data-kind");
    var data = window.MG_DATA;

    function win() {
        msg.innerHTML = "Great job! <img src='" + (window.ICON_BASE || "") +
            "star.png' style='height:1.2em;vertical-align:-0.2em' alt='' />";
        msg.style.color = "green";
        if (typeof miniGameDone === "function") miniGameDone();
    }

    function shuffle(arr) {
        var a = arr.slice();
        for (var i = a.length - 1; i > 0; i--) {
            var j = Math.floor(Math.random() * (i + 1));
            var t = a[i]; a[i] = a[j]; a[j] = t;
        }
        return a;
    }

    // ----- ordering games (dragDrop + sequencing) -----
    function orderingGame(displayList, correctList) {
        var current = shuffle(displayList);
        // make sure it does not start already correct
        if (current.join("|") === correctList.join("|") && current.length > 1) {
            current = shuffle(current);
        }

        function render() {
            box.innerHTML = "";
            for (var i = 0; i < current.length; i++) {
                (function (i) {
                    var row = document.createElement("div");
                    row.className = "session-row";

                    var up = document.createElement("button");
                    up.type = "button"; up.className = "btn grey"; up.textContent = "▲";
                    up.onclick = function () { if (i > 0) { swap(i, i - 1); } };

                    var down = document.createElement("button");
                    down.type = "button"; down.className = "btn grey"; down.textContent = "▼";
                    down.onclick = function () { if (i < current.length - 1) { swap(i, i + 1); } };

                    var label = document.createElement("span");
                    label.style.flex = "1";
                    label.textContent = current[i];

                    row.appendChild(label);
                    row.appendChild(up);
                    row.appendChild(down);
                    box.appendChild(row);
                })(i);
            }

            var check = document.createElement("button");
            check.type = "button"; check.className = "btn"; check.textContent = "Check my order";
            check.onclick = function () {
                if (current.join("|") === correctList.join("|")) {
                    win();
                } else {
                    msg.textContent = "Not quite - try moving them around!";
                    msg.style.color = "";
                }
            };
            box.appendChild(check);
        }

        function swap(a, b) {
            var t = current[a]; current[a] = current[b]; current[b] = t;
            render();
        }

        render();
    }

    // turn an item's icon name into a little <img>, falling back to its emoji
    function itemIcon(item) {
        if (item.icon) {
            return "<img src='" + (window.ICON_BASE || "") + item.icon + ".png' " +
                   "style='height:1.3em;vertical-align:-0.2em' alt='' /> ";
        }
        return item.emoji ? item.emoji + " " : "";
    }

    // ----- tap each item -----
    function tapGame(items) {
        var tapped = 0;
        box.innerHTML = "";
        for (var i = 0; i < items.length; i++) {
            (function (i) {
                var b = document.createElement("button");
                b.type = "button"; b.className = "btn grey";
                b.style.margin = "4px";
                b.innerHTML = itemIcon(items[i]) + items[i].label;
                b.onclick = function () {
                    if (!b.disabled) {
                        b.disabled = true;
                        b.className = "btn";
                        tapped++;
                        if (tapped === items.length) win();
                    }
                };
                box.appendChild(b);
            })(i);
        }
    }

    // ----- slider games (liquidMeasure + ovenDial) -----
    function sliderGame(min, max, target, tolerance, unit) {
        box.innerHTML = "";
        var slider = document.createElement("input");
        slider.type = "range";
        slider.min = min; slider.max = max; slider.value = min;
        slider.style.width = "100%";

        var readout = document.createElement("p");
        readout.textContent = min + " " + unit;
        slider.oninput = function () { readout.textContent = slider.value + " " + unit; };

        var check = document.createElement("button");
        check.type = "button"; check.className = "btn"; check.textContent = "Check";
        check.onclick = function () {
            var v = parseInt(slider.value, 10);
            if (Math.abs(v - target) <= tolerance) {
                win();
            } else {
                msg.textContent = "Close! Try to get it to " + target + " " + unit + ".";
                msg.style.color = "";
            }
        };

        box.appendChild(slider);
        box.appendChild(readout);
        box.appendChild(check);
    }

    // ----- decide which game to build -----
    if (kind === "dragDrop") {
        var labels = data.items.map(function (x) { return x.label; });
        orderingGame(labels, labels);
    } else if (kind === "sequencing") {
        orderingGame(data.items, data.items);
    } else if (kind === "tapSequence") {
        tapGame(data.items);
    } else if (kind === "liquidMeasure") {
        sliderGame(0, data.maxMl, data.targetMl, 20, "ml");
    } else if (kind === "ovenDial") {
        sliderGame(data.minC, data.maxC, data.targetC, 10, "C");
    } else {
        box.textContent = "(This mini-game is coming soon.)";
        if (typeof miniGameDone === "function") miniGameDone();
    }
})();
