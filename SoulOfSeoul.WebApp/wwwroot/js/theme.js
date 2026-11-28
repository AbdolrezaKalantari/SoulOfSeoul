(function () {
    'use strict';

    const root = document.documentElement;
    const storageKey = 'soulofseoul-theme';
    const systemTheme = window.matchMedia('(prefers-color-scheme: dark)');
    let storedTheme = null;

    try {
        storedTheme = localStorage.getItem(storageKey);
    } catch {
        storedTheme = null;
    }

    function syncControls() {
        const isDark = root.dataset.theme === 'dark';
        document.querySelectorAll('[data-theme-toggle]').forEach(button => {
            button.setAttribute('aria-pressed', String(isDark));
            button.setAttribute('aria-label', isDark ? 'فعال کردن حالت روشن' : 'فعال کردن حالت تاریک');
            button.title = isDark ? 'حالت روشن' : 'حالت تاریک';
            const label = button.querySelector('[data-theme-label]');
            if (label) label.textContent = isDark ? 'حالت روشن' : 'حالت تاریک';
        });
        document.querySelector('meta[name="theme-color"]')?.setAttribute('content', isDark ? '#111016' : '#faf9f7');
    }

    function applyTheme(theme, persist) {
        root.dataset.theme = theme;
        if (persist) {
            storedTheme = theme;
            try {
                localStorage.setItem(storageKey, theme);
            } catch {
                storedTheme = theme;
            }
        }
        syncControls();
    }

    applyTheme(storedTheme === 'dark' || storedTheme === 'light' ? storedTheme : systemTheme.matches ? 'dark' : 'light', false);

    document.addEventListener('click', event => {
        const button = event.target.closest('[data-theme-toggle]');
        if (!button) return;
        applyTheme(root.dataset.theme === 'dark' ? 'light' : 'dark', true);
    });

    document.addEventListener('DOMContentLoaded', syncControls);
    systemTheme.addEventListener('change', event => {
        if (!storedTheme) applyTheme(event.matches ? 'dark' : 'light', false);
    });
})();
