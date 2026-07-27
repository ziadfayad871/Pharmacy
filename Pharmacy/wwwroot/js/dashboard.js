//==============================
// Bootstrap Tooltips
//==============================
document.addEventListener('DOMContentLoaded', function () {
    const tooltipTriggers = document.querySelectorAll('[data-bs-toggle="tooltip"]');
    tooltipTriggers.forEach(function (el) {
        new bootstrap.Tooltip(el);
    });
});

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

//==============================
// SignalR – Notifications & Messages
//==============================

(() => {
    const connection = new signalR.HubConnectionBuilder()
        .withUrl('/pharmacyHub')
        .withAutomaticReconnect()
        .build();

    function updateBadge(id, count) {
        const badge = document.getElementById(id);
        if (badge) {
            badge.textContent = count;
            if (count > 0) badge.style.display = 'flex'; else badge.style.display = 'none';
        }
    }

    function addNotifItem(listId, cls, title, msg, time) {
        const list = document.getElementById(listId);
        if (!list) return;
        const empty = list.querySelector('.notif-empty');
        if (empty) empty.remove();
        const div = document.createElement('div');
        div.className = 'notif-item ' + cls;
        div.innerHTML = '<div class="notif-title">' + title + '</div>'
            + '<div class="notif-msg">' + msg + '</div>'
            + '<small class="notif-time">' + time + '</small>';
        list.insertBefore(div, list.firstChild);
    }

    connection.on('MessageReceived', function (msg) {
        const badge = document.getElementById('msgBadge');
        if (badge) {
            var c = parseInt(badge.textContent) || 0;
            badge.textContent = c + 1;
            badge.style.display = 'flex';
        }
        addNotifItem('msgList', 'unread', msg.senderName, msg.message, msg.createdAt);
    });

    connection.on('NotificationsRead', function () {
        document.querySelectorAll('#notifList .notif-item').forEach(function (el) {
            el.classList.remove('unread');
        });
        updateBadge('notifBadge', 0);
    });

    connection.on('MessagesRead', function () {
        document.querySelectorAll('#msgList .notif-item').forEach(function (el) {
            el.classList.remove('unread');
        });
        updateBadge('msgBadge', 0);
    });

    connection.start().catch(function () { });

    window.markNotificationsRead = function () {
        fetch('/Admin/Dashboard/MarkNotificationsRead', { method: 'POST', headers: { 'RequestVerificationToken': getAntiForgeryToken() } })
            .then(function () {
                document.querySelectorAll('#notifList .notif-item').forEach(function (el) { el.classList.remove('unread'); });
                updateBadge('notifBadge', 0);
            })
            .catch(function () { });
    };

    window.markMessagesRead = function () {
        fetch('/Admin/Dashboard/MarkMessagesRead', { method: 'POST', headers: { 'RequestVerificationToken': getAntiForgeryToken() } })
            .then(function () {
                document.querySelectorAll('#msgList .notif-item').forEach(function (el) { el.classList.remove('unread'); });
                updateBadge('msgBadge', 0);
            })
            .catch(function () { });
    };

    function getAntiForgeryToken() {
        const token = document.querySelector('input[name="__RequestVerificationToken"]');
        return token ? token.value : '';
    }
})();
