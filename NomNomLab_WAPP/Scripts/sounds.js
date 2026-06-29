// Plays a little click sound whenever a button is pressed.
// The <audio id="btnSound"> element lives in the master page.
(function () {
    function playClick() {
        var a = document.getElementById('btnSound');
        if (!a) return;
        try { a.currentTime = 0; a.play(); } catch (e) { }
    }

    function isButton(el) {
        if (!el || !el.tagName) return false;
        var tag = el.tagName.toLowerCase();
        var cls = (el.className && el.className.indexOf) ? el.className : '';
        if (tag === 'button') return true;
        if (tag === 'input' && (el.type === 'submit' || el.type === 'button')) return true;
        if (cls.indexOf('btn') >= 0 || cls.indexOf('chip') >= 0) return true;
        return false;
    }

    document.addEventListener('click', function (ev) {
        var el = ev.target;
        // walk up a few levels in case the click landed on an icon inside a button
        for (var i = 0; i < 4 && el && el !== document; i++) {
            if (isButton(el)) { playClick(); return; }
            el = el.parentNode;
        }
    }, true);
})();
