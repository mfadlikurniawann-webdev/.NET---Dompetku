// Fungsi browser yang dipanggil dari C# (lihat Services/BrowserInterop.cs) + efek visual.
window.dompetku = (() => {
    const root = document.documentElement;
    const THEME_KEY = 'dompetku.theme';

    const theme = {
        get: () => root.getAttribute('data-theme') || 'dark',
        set: (value) => {
            const next = value === 'light' ? 'light' : 'dark';
            root.setAttribute('data-theme', next);
            try { localStorage.setItem(THEME_KEY, next); } catch { }
            document.querySelector('meta[name="theme-color"]')
                ?.setAttribute('content', next === 'light' ? '#f5f5f8' : '#0c0d11');
        }
    };

    function download(fileName, mimeType, content) {
        // BOM supaya Excel membaca UTF-8 (huruf seperti é tetap benar)
        const bom = mimeType.startsWith('text/csv') ? '﻿' : '';
        const url = URL.createObjectURL(new Blob([bom + content], { type: mimeType }));
        const a = Object.assign(document.createElement('a'), { href: url, download: fileName });
        document.body.appendChild(a);
        a.click();
        a.remove();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
    }

    const scrollToTop = () => window.scrollTo({ top: 0, behavior: 'instant' });

    return { theme, download, scrollToTop };
})();

// ---------------- Efek visual ----------------
(() => {
    const root = document.documentElement;
    const reduceMotion = matchMedia('(prefers-reduced-motion: reduce)').matches;
    const finePointer = matchMedia('(hover: hover) and (pointer: fine)').matches;

    // 1. Muncul saat di-scroll: elemen .reveal diberi .is-visible ketika masuk layar.
    //    Blazor menambah elemen secara dinamis, jadi MutationObserver memantau elemen baru.
    if (!reduceMotion && 'IntersectionObserver' in window) {
        root.classList.add('js-reveal');
        const io = new IntersectionObserver((entries) => {
            for (const entry of entries) {
                if (entry.isIntersecting) {
                    entry.target.classList.add('is-visible');
                    io.unobserve(entry.target);
                }
            }
        }, { rootMargin: '0px 0px -8% 0px', threshold: 0.12 });

        const scan = () => document.querySelectorAll('.reveal:not(.is-visible)').forEach((el) => io.observe(el));
        new MutationObserver(scan).observe(document.body, { childList: true, subtree: true });
        scan();
    }

    // 2. Spotlight mengikuti mouse (CSS variable --mx / --my)
    addEventListener('pointermove', (e) => {
        root.style.setProperty('--mx', `${e.clientX}px`);
        root.style.setProperty('--my', `${e.clientY}px`);
    }, { passive: true });

    if (!finePointer || reduceMotion) return;

    // 3. Kursor custom (hanya di halaman depan) + kartu miring 3D
    const dot = document.querySelector('.cursor-dot');
    const ring = document.querySelector('.cursor-ring');
    let x = -100, y = -100, ringX = x, ringY = y, tiltCard = null;

    addEventListener('pointermove', (e) => {
        x = e.clientX;
        y = e.clientY;
        const onLanding = !!document.querySelector('.landing');
        root.classList.toggle('has-cursor', onLanding);
        if (dot) dot.style.transform = `translate3d(${x}px, ${y}px, 0)`;
        root.classList.add('cursor-visible');

        const target = e.target instanceof Element ? e.target : null;
        root.classList.toggle('cursor-text', !!target?.closest('input, textarea'));
        root.classList.toggle('cursor-hover', !!target?.closest('a, button, select, label, summary, [data-cursor]'));

        const card = target?.closest('[data-tilt]') ?? null;
        if (tiltCard && tiltCard !== card) {
            tiltCard.style.setProperty('--rx', '0deg');
            tiltCard.style.setProperty('--ry', '0deg');
        }
        tiltCard = card;
        if (card) {
            const r = card.getBoundingClientRect();
            const px = (x - r.left) / r.width, py = (y - r.top) / r.height;
            card.style.setProperty('--ry', `${((px - 0.5) * 7).toFixed(2)}deg`);
            card.style.setProperty('--rx', `${((0.5 - py) * 7).toFixed(2)}deg`);
            card.style.setProperty('--gx', `${(px * 100).toFixed(1)}%`);
            card.style.setProperty('--gy', `${(py * 100).toFixed(1)}%`);
        }
    }, { passive: true });

    root.addEventListener('mouseleave', () => root.classList.remove('cursor-visible'));
    addEventListener('pointerdown', () => root.classList.add('cursor-down'));
    addEventListener('pointerup', () => root.classList.remove('cursor-down'));

    const follow = () => {
        ringX += (x - ringX) * 0.18;
        ringY += (y - ringY) * 0.18;
        if (ring) ring.style.transform = `translate3d(${ringX}px, ${ringY}px, 0)`;
        requestAnimationFrame(follow);
    };
    requestAnimationFrame(follow);
})();
