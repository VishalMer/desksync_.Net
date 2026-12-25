class App {
    static init() {
        this.initSidebar();
        this.initToasts();
    }

    static initSidebar() {
        const sidebar = document.getElementById('sidebar');
        const overlay = document.getElementById('sidebarOverlay');
        const hamburger = document.getElementById('hamburgerBtn');

        if (!sidebar || !hamburger) return;

        const toggle = () => {
            sidebar.classList.toggle('open');
            if (overlay) overlay.classList.toggle('visible');
        };
        const close = () => {
            sidebar.classList.remove('open');
            if (overlay) overlay.classList.remove('visible');
        };

        hamburger.addEventListener('click', toggle);
        if (overlay) overlay.addEventListener('click', close);
        document.addEventListener('keydown', e => { if (e.key === 'Escape') close(); });
        window.addEventListener('resize', () => { if (window.innerWidth > 768) close(); });

        const currentPage = (window.location.pathname.split('/').pop() || 'Dashboard.aspx').toLowerCase();
        document.querySelectorAll('.sidebar__nav .nav-link').forEach(link => {
            link.classList.remove('active');
            const href = (link.getAttribute('href') || '').split('/').pop().toLowerCase();
            if (href === currentPage) link.classList.add('active');
        });
    }

    static initToasts() {
        if (!document.getElementById('toastContainer')) {
            const tc = document.createElement('div');
            tc.id = 'toastContainer';
            tc.className = 'toast-container';
            document.body.appendChild(tc);
        }
    }

    static showToast(message, type = 'info') {
        const container = document.getElementById('toastContainer');
        if (!container) return;

        const icons = {
            success: '<svg viewBox="0 0 24 24"><path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/><polyline points="22 4 12 14.01 9 11.01"/></svg>',
            error: '<svg viewBox="0 0 24 24"><circle cx="12" cy="12" r="10"/><line x1="15" y1="9" x2="9" y2="15"/><line x1="9" y1="9" x2="15" y2="15"/></svg>',
            warning: '<svg viewBox="0 0 24 24"><path d="M10.29 3.86L1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"/><line x1="12" y1="9" x2="12" y2="13"/><line x1="12" y1="17" x2="12.01" y2="17"/></svg>',
            info: '<svg viewBox="0 0 24 24"><circle cx="12" cy="12" r="10"/><line x1="12" y1="16" x2="12" y2="12"/><line x1="12" y1="8" x2="12.01" y2="8"/></svg>'
        };

        const toast = document.createElement('div');
        toast.className = `toast toast--${type}`;
        toast.innerHTML = `
      <div class="toast__icon">${icons[type] || icons.info}</div>
      <div class="toast__text">${message}</div>
      <button type="button" class="toast__close" aria-label="Close"><svg viewBox="0 0 24 24" width="16" height="16" stroke="currentColor" fill="none" stroke-width="2"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg></button>
    `;

        container.appendChild(toast);
        requestAnimationFrame(() => toast.classList.add('show'));

        const close = () => { toast.classList.remove('show'); setTimeout(() => toast.remove(), 300); };
        toast.querySelector('.toast__close').addEventListener('click', close);
        setTimeout(close, 4000);
    }
}

document.addEventListener('DOMContentLoaded', () => { App.init(); });
window.App = App;