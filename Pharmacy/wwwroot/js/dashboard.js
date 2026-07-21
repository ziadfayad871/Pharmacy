//==============================
// Sidebar Toggle (Collapse)
//==============================

(() => {
    const toggle = document.getElementById('sidebarToggle');
    const icon = document.getElementById('sidebarToggleIcon');
    if (!toggle || !icon) return;

    const saved = localStorage.getItem('sidebarCollapsed');
    if (saved === 'true') {
        document.body.classList.add('sidebar-collapsed');
        icon.className = 'bi bi-list';
    } else {
        icon.className = 'bi bi-x-lg';
    }

    toggle.addEventListener('click', () => {
        const collapsed = document.body.classList.toggle('sidebar-collapsed');
        localStorage.setItem('sidebarCollapsed', collapsed);
        icon.className = collapsed ? 'bi bi-list' : 'bi bi-x-lg';
    });
})();
