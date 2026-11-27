// Efek visual: spotlight mengikuti mouse, kursor custom, dan kartu miring 3D.
// Semua efek gerak dimatikan untuk pengguna "prefers-reduced-motion" dan perangkat sentuh.
(() => {
    const root = document.documentElement;
    const reduceMotion = matchMedia('(prefers-reduced-motion: reduce)').matches;
    const finePointer = matchMedia('(hover: hover) and (pointer: fine)').matches;

    // 1. Spotlight: posisi mouse disimpan sebagai CSS variable --mx / --my
    addEventListener('pointermove', (e) => {
        root.style.setProperty('--mx', `${e.clientX}px`);
        root.style.setProperty('--my', `${e.clientY}px`);
    }, { passive: true });

    if (!finePointer || reduceMotion) return;

    // 2. Kursor custom: titik mengikuti langsung, cincin menyusul dengan sedikit jeda
    const dot = document.querySelector('.cursor-dot');
    const ring = document.querySelector('.cursor-ring');
    if (!dot || !ring) return;
    root.classList.add('has-cursor');

    let x = -100, y = -100, ringX = x, ringY = y;
    let tiltCard = null;

    const resetTilt = (card) => {
        card.style.setProperty('--rx', '0deg');
        card.style.setProperty('--ry', '0deg');
    };

    addEventListener('pointermove', (e) => {
        x = e.clientX;
        y = e.clientY;
        dot.style.transform = `translate3d(${x}px, ${y}px, 0)`;
        root.classList.add('cursor-visible');

        const target = e.target instanceof Element ? e.target : null;
        root.classList.toggle('cursor-text', !!target?.closest('input, textarea'));
        root.classList.toggle('cursor-hover', !!target?.closest('a, button, select, label, [data-cursor]'));

        // 3. Kartu miring 3D mengikuti posisi mouse
        const card = target?.closest('.hero-card') ?? null;
        if (tiltCard && tiltCard !== card) resetTilt(tiltCard);
        tiltCard = card;
        if (card) {
            const r = card.getBoundingClientRect();
            const px = (x - r.left) / r.width;
            const py = (y - r.top) / r.height;
            card.style.setProperty('--ry', `${((px - 0.5) * 8).toFixed(2)}deg`);
            card.style.setProperty('--rx', `${((0.5 - py) * 8).toFixed(2)}deg`);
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
        ring.style.transform = `translate3d(${ringX}px, ${ringY}px, 0)`;
        requestAnimationFrame(follow);
    };
    requestAnimationFrame(follow);
})();
