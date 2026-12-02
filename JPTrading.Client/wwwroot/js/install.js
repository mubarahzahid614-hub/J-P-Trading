let deferredPrompt = null;

window.addEventListener('beforeinstallprompt', (e) => {
    e.preventDefault();
    deferredPrompt = e;

    if (document.getElementById('install-btn')) return;

    const btn = document.createElement('button');
    btn.id = 'install-btn';
    btn.textContent = '⬇ Install App';
    btn.className = 'install-btn';
    btn.onclick = async () => {
        btn.remove();
        deferredPrompt.prompt();
        await deferredPrompt.userChoice;
        deferredPrompt = null;
    };
    document.body.appendChild(btn);
});

window.addEventListener('appinstalled', () => {
    const btn = document.getElementById('install-btn');
    if (btn) btn.remove();
    deferredPrompt = null;
});