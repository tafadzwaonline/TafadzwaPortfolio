// Theme switching, the offline notice and service worker registration.
window.portfolio = (function () {
    function currentTheme() {
        var set = document.documentElement.getAttribute('data-theme');
        if (set) return set;
        return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
    }

    function toggleTheme() {
        var next = currentTheme() === 'dark' ? 'light' : 'dark';
        document.documentElement.setAttribute('data-theme', next);
        try { localStorage.setItem('theme', next); } catch (e) { }
    }

    function updateOnline() {
        var offline = !navigator.onLine;
        document.documentElement.classList.toggle('is-offline', offline);
        var note = document.getElementById('offline-note');
        if (note) note.hidden = !offline;
    }

    window.addEventListener('online', updateOnline);
    window.addEventListener('offline', updateOnline);
    updateOnline();

    if ('serviceWorker' in navigator) {
        var hadController = !!navigator.serviceWorker.controller;
        navigator.serviceWorker.register('service-worker.js', { updateViaCache: 'none' }).catch(function () { });
        // The worker activates new versions immediately; offer a reload so this tab picks it up.
        navigator.serviceWorker.addEventListener('controllerchange', function () {
            if (!hadController) { hadController = true; return; }
            var note = document.getElementById('update-note');
            if (note) note.hidden = false;
        });
    }

    return { toggleTheme: toggleTheme };
})();
