// Plays a little click sound whenever the user clicks something clickable.
// The <audio id="btnSound"> element lives in the master page.
(function () {
    function playClick() {
        var a = document.getElementById('btnSound');
        if (!a) return;
        try { a.currentTime = 0; a.play(); } catch (e) { }
    }

    function isClickable(el) {
        if (!el || !el.tagName) return false;
        var tag = el.tagName.toLowerCase();

        if (tag === 'a' || tag === 'button' || tag === 'select' || tag === 'summary' || tag === 'label') return true;

        if (tag === 'input') {
            var t = (el.type || '').toLowerCase();
            return t === 'submit' || t === 'button' || t === 'image' || t === 'reset' ||
                   t === 'checkbox' || t === 'radio' || t === 'file';
        }

        if (el.getAttribute) {
            if (el.getAttribute('onclick')) return true;
            if (el.getAttribute('role') === 'button') return true;
        }

        // anything the page styles as clickable (chips, avatar tiles, cards with links...)
        try { if (window.getComputedStyle(el).cursor === 'pointer') return true; } catch (e) { }

        return false;
    }

    document.addEventListener('click', function (ev) {
        var el = ev.target;
        // climb a few levels in case the click landed on an icon/text inside the clickable thing
        for (var i = 0; i < 5 && el && el !== document; i++) {
            if (isClickable(el)) { playClick(); return; }
            el = el.parentNode;
        }
    }, true);
})();
