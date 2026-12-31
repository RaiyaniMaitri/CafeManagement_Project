(function () {
    "use strict";
    const ready = (fn) => (document.readyState !== "loading") ? fn() : document.addEventListener("DOMContentLoaded", fn);
    ready(function () {
        document.querySelectorAll('.menu-item').forEach(function (link) {
            try {
                if (location.pathname.toLowerCase().startsWith(link.getAttribute('href').toLowerCase())) {
                    link.style.backgroundColor = '#f3f4f6';
                    link.style.fontWeight = '600';
                }
            } catch { }
        });
    });
})();


