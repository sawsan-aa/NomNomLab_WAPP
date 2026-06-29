// ============================================================
// Nom Nom Lab mini-games
// Little games that run in the browser. When the kid wins we call
// miniGameDone() so the Session page shows the Continue button.
// The game data comes from window.MG_DATA (set on the page).
// ============================================================

(function () {
    var box = document.getElementById("minigame");
    var msg = document.getElementById("mgMsg");
    if (!box) return;

    var kind = box.getAttribute("data-kind");
    var data = window.MG_DATA;

    // a little <img> for one of our icons
    function icon(name, px) {
        return "<img src='" + (window.ICON_BASE || "") + name + ".png' style='height:" +
               (px || 18) + "px;vertical-align:-0.2em' alt='' /> ";
    }

    function win() {
        msg.innerHTML = "Great job! " + icon("star", 20);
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
            check.type = "button"; check.className = "mg-action"; check.textContent = "Check my order";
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

    function itemIcon(item) {
        if (item.icon) { return icon(item.icon, 20); }
        return item.emoji ? item.emoji + " " : "";
    }

    // ----- tap each item -----
    function tapGame(items) {
        var tapped = 0;
        box.innerHTML = "";
        var grid = document.createElement("div");
        grid.className = "mg-amts";
        for (var i = 0; i < items.length; i++) {
            (function (i) {
                var b = document.createElement("button");
                b.type = "button"; b.className = "mg-amt";
                b.innerHTML = itemIcon(items[i]) + items[i].label;
                b.onclick = function () {
                    if (!b.disabled) {
                        b.disabled = true;
                        b.style.background = "#dff3e6";
                        tapped++;
                        if (tapped === items.length) win();
                    }
                };
                grid.appendChild(b);
            })(i);
        }
        box.appendChild(grid);
    }

    // small target pill shown above a game
    function targetPill(text, iconName) {
        var pill = document.createElement("div");
        pill.className = "mg-target";
        pill.innerHTML = icon(iconName, 18) + text;
        return pill;
    }

    // big yellow action button at the bottom of a game
    function actionButton(text, onClick) {
        var b = document.createElement("button");
        b.type = "button"; b.className = "mg-action"; b.textContent = text;
        b.onclick = onClick;
        return b;
    }

    // ----- oven dial (ovenDial) -----
    function ovenGame(min, max, target, tol) {
        box.innerHTML = "";
        var wrap = document.createElement("div");
        wrap.className = "mg-game";
        wrap.appendChild(targetPill("Target: " + target + "&deg;C", "thermometer"));

        var dial = document.createElement("div");
        dial.className = "mg-dial";
        var needle = document.createElement("div");
        needle.className = "mg-needle";
        var face = document.createElement("div");
        face.className = "mg-dial-face";
        var tag = document.createElement("div");
        tag.className = "mg-dial-tag";
        tag.textContent = "OVEN";
        var val = document.createElement("div");
        val.className = "mg-dial-val";
        face.appendChild(tag);
        face.appendChild(val);
        dial.appendChild(needle);
        dial.appendChild(face);
        wrap.appendChild(dial);

        var value = min;
        function draw() {
            var f = (value - min) / (max - min);
            val.innerHTML = value + "&deg;C";
            needle.style.transform = "rotate(" + (225 + f * 270) + "deg)";
            dial.style.setProperty("--fill", (f * 270) + "deg");
        }

        var slider = document.createElement("input");
        slider.type = "range";
        slider.min = min; slider.max = max; slider.value = min; slider.step = 5;
        slider.className = "mg-slider";
        slider.oninput = function () { value = parseInt(slider.value, 10); draw(); };
        wrap.appendChild(slider);

        var scale = document.createElement("div");
        scale.className = "mg-scale";
        scale.innerHTML = "<span>" + min + "&deg;C</span><span>" + max + "&deg;C</span>";
        wrap.appendChild(scale);

        wrap.appendChild(actionButton("Set temperature", function () {
            if (Math.abs(value - target) <= tol) { win(); }
            else { msg.innerHTML = "Not yet! Set it to " + target + "&deg;C."; msg.style.color = ""; }
        }));

        box.appendChild(wrap);
        draw();
    }

    // ----- measuring jug (liquidMeasure) -----
    function jugGame(max, target, tol) {
        box.innerHTML = "";
        var wrap = document.createElement("div");
        wrap.className = "mg-game";
        wrap.appendChild(targetPill("Target: " + target + " ml", "potable-water"));

        var jug = document.createElement("div");
        jug.className = "mg-jug";
        var water = document.createElement("div");
        water.className = "mg-jug-water";
        var val = document.createElement("div");
        val.className = "mg-jug-val";
        jug.appendChild(water);
        jug.appendChild(val);
        wrap.appendChild(jug);

        var value = 0;
        function draw() {
            var f = value / max; if (f > 1) { f = 1; }
            water.style.height = (f * 100) + "%";
            val.textContent = value + " ml";
        }

        var amounts = [
            { add: 10, ic: "potable-water" },
            { add: 50, ic: "cup-with-straw" },
            { add: 100, ic: "cup-with-straw" }
        ];
        var row = document.createElement("div");
        row.className = "mg-amts";
        for (var i = 0; i < amounts.length; i++) {
            (function (a) {
                var b = document.createElement("button");
                b.type = "button"; b.className = "mg-amt";
                b.innerHTML = icon(a.ic, 18) + "+" + a.add;
                b.onclick = function () {
                    value = value + a.add; if (value > max) { value = max; }
                    draw();
                };
                row.appendChild(b);
            })(amounts[i]);
        }
        var empty = document.createElement("button");
        empty.type = "button"; empty.className = "mg-amt empty";
        empty.textContent = "empty";
        empty.onclick = function () { value = 0; draw(); };
        row.appendChild(empty);
        wrap.appendChild(row);

        wrap.appendChild(actionButton("Pour it!", function () {
            if (Math.abs(value - target) <= tol) { win(); }
            else { msg.textContent = "Not yet! Fill it to exactly " + target + " ml."; msg.style.color = ""; }
        }));

        box.appendChild(wrap);
        draw();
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
        jugGame(data.maxMl, data.targetMl, 0);
    } else if (kind === "ovenDial") {
        ovenGame(data.minC, data.maxC, data.targetC, 5);
    } else {
        box.textContent = "(This mini-game is coming soon.)";
        if (typeof miniGameDone === "function") miniGameDone();
    }
})();
