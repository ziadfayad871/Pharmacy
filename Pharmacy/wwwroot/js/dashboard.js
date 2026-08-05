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
// Toast Notifications
//==============================

window.showNotification = function (typeOrSuccess, message) {
    const container = document.querySelector('.notification-container');
    if (!container || !message) return;

    var type;
    if (typeof typeOrSuccess === 'boolean') {
        type = typeOrSuccess ? 'success' : 'error';
    } else {
        type = typeOrSuccess || 'info';
    }

    const id = 'notif-' + Date.now() + '-' + Math.random().toString(36).slice(2, 6);

    var icons = { success: '\u2713', error: '!', warning: '\u26A0', info: '\u2139' };
    var icon = icons[type] || '\u2139';
    var durations = { success: 4000, error: 6000, warning: 5000, info: 4000 };
    var duration = durations[type] || 4000;

    const el = document.createElement('div');
    el.id = id;
    el.className = 'notification ' + type;
    el.innerHTML = '<span class="notification-icon">' + icon + '</span>'
        + '<span class="notification-message">' + escapeHtml(message) + '</span>'
        + '<button type="button" class="notification-close" data-hide-id="' + id + '">&times;</button>'
        + '<div class="notification-progress"><div class="notification-progress-bar" style="animation-duration:' + (duration / 1000) + 's"></div></div>';

    container.appendChild(el);

    requestAnimationFrame(function () {
        el.classList.add('show');
    });

    el.querySelector('.notification-close').addEventListener('click', function () {
        hideToast(id);
    });

    var timeout = setTimeout(function () {
        hideToast(id);
    }, duration);

    el.addEventListener('mouseenter', function () {
        var bar = el.querySelector('.notification-progress-bar');
        if (bar) bar.style.animationPlayState = 'paused';
        clearTimeout(timeout);
    });

    el.addEventListener('mouseleave', function () {
        var bar = el.querySelector('.notification-progress-bar');
        if (bar) bar.style.animationPlayState = 'running';
        timeout = setTimeout(function () {
            hideToast(id);
        }, duration);
    });
};

window.hideToast = function (id) {
    var el = document.getElementById(id);
    if (!el) return;
    el.classList.remove('show');
    el.classList.add('hide');
    setTimeout(function () {
        if (el.parentNode) el.parentNode.removeChild(el);
    }, 300);
};

function escapeHtml(value) {
    return String(value || '')
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#039;');
}

//==============================
// Notification Type Helper
//==============================

function getNotifType(title) {
    if (title.indexOf('\u062D\u0630\u0641') !== -1) return 'warning';
    if (title.indexOf('\u062A\u062D\u062F\u064A\u062B') !== -1 || title.indexOf('\u062A\u0639\u062F\u064A\u0644') !== -1) return 'info';
    return 'success';
}

//==============================
// Seed TempData Flash + Validation
//==============================

(function () {
    function seedFlashMessages() {
        var seed = document.getElementById('adminFlashMessages');
        if (seed) {
            try {
                var items = JSON.parse(seed.getAttribute('data-messages') || '[]');
                items.forEach(function (item) {
                    var t = item.type || getNotifType(item.message || '');
                    showNotification(t, item.message);
                });
            } catch (e) { }
        }

        document.querySelectorAll('.validation-summary-errors li, .field-validation-error').forEach(function (node) {
            var text = (node.textContent || '').trim();
            if (text) showNotification('error', text);
        });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', seedFlashMessages);
    } else {
        seedFlashMessages();
    }
})();

//==============================
// Notification Dropdown Helpers
//==============================

window.addNotification = function (text, href) {
    var list = document.getElementById('notifList');
    if (!list || !text) return;

    var empty = list.querySelector('.notif-empty');
    if (empty) empty.remove();

    var item = document.createElement('div');
    item.className = 'notif-item unread';
    item.innerHTML = '<div class="notif-title">' + escapeHtml(text) + '</div>'
        + '<div class="notif-msg">' + escapeHtml(href ? (new Date().toLocaleString()) : '') + '</div>'
        + '<small class="notif-time">' + (href || '\u0627\u0644\u0622\u0646') + '</small>';
    list.insertBefore(item, list.firstChild);

    var badge = document.getElementById('notifBadge');
    if (badge) {
        var c = parseInt(badge.textContent) || 0;
        badge.textContent = c + 1;
        badge.style.display = 'flex';
    }

    var emptyMsg = document.getElementById('emptyNotificationsMsg');
    if (emptyMsg) emptyMsg.classList.add('hidden');
};

window.clearNotifications = function () {
    var list = document.getElementById('notifList');
    if (list) {
        Array.from(list.querySelectorAll('.notif-item')).forEach(function (el) { el.remove(); });
    }
    var badge = document.getElementById('notifBadge');
    if (badge) {
        badge.textContent = '0';
        badge.style.display = 'none';
    }
    var emptyMsg = document.getElementById('emptyNotificationsMsg');
    if (emptyMsg) emptyMsg.classList.remove('hidden');
};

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

        var emptyMsg = document.getElementById('emptyNotificationsMsg');
        if (emptyMsg) emptyMsg.classList.add('hidden');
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

    var audioCtx = null;

    function playNotificationSound() {
        try {
            if (!audioCtx) {
                audioCtx = new (window.AudioContext || window.webkitAudioContext)();
            }
            if (audioCtx.state === 'suspended') {
                audioCtx.resume();
            }
            var osc = audioCtx.createOscillator();
            var gain = audioCtx.createGain();
            osc.connect(gain);
            gain.connect(audioCtx.destination);
            osc.frequency.value = 520;
            osc.type = 'sine';
            gain.gain.setValueAtTime(0.2, audioCtx.currentTime);
            gain.gain.exponentialRampToValueAtTime(0.001, audioCtx.currentTime + 0.35);
            osc.start(audioCtx.currentTime);
            osc.stop(audioCtx.currentTime + 0.35);
        } catch (e) { }
    }

    connection.on('NotificationReceived', function (notif) {
        const badge = document.getElementById('notifBadge');
        if (badge) {
            var c = parseInt(badge.textContent) || 0;
            badge.textContent = c + 1;
            badge.style.display = 'flex';
        }
        addNotifItem('notifList', 'unread', notif.title, notif.message, notif.time);
        var type = getNotifType(notif.title);
        showNotification(type, notif.message);
        playNotificationSound();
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

//==============================
// DataTables – Pagination / Search / Sort / Export
//==============================
(function () {
    if (typeof window.$ === 'undefined' || !window.$.fn || !window.$.fn.DataTable) return;

    var isRtl = (document.documentElement.dir === 'rtl');

    var arLanguage = {
        "sEmptyTable": "لا توجد بيانات في الجدول",
        "sInfo": "عرض _START_ إلى _END_ من _TOTAL_ سجل",
        "sInfoEmpty": "عرض 0 إلى 0 من 0 سجل",
        "sInfoFiltered": "(مصفاة من _MAX_ سجل)",
        "sInfoThousands": ",",
        "sLengthMenu": "عرض _MENU_ سجلات",
        "sLoadingRecords": "جارٍ التحميل...",
        "sProcessing": "جارٍ المعالجة...",
        "sSearch": "بحث:",
        "sZeroRecords": "لا توجد سجلات مطابقة",
        "oPaginate": { "sFirst": "الأول", "sPrevious": "السابق", "sNext": "التالي", "sLast": "الأخير" },
        "oAria": { "sSortAscending": ": تفعيل لفرز العمود تصاعدياً", "sSortDescending": ": تفعيل لفرز العمود تنازلياً" }
    };

    function initDataTable(table) {
        var $t = $(table);
        if ($.fn.DataTable.isDataTable(table)) return;

        var title = $t.data('title') || 'Export';
        var pageLength = parseInt($t.data('page-length')) || 10;
        var enableExport = $t.data('export') !== false;
        var exportOptions = { columns: ':not(.no-export)' };

        var buttons = [];
        if (enableExport) {
            buttons = [
                {
                    extend: 'copyHtml5',
                    className: 'dt-export-btn dt-btn-copy',
                    text: '<i class="bi bi-clipboard"></i> ' + (isRtl ? 'نسخ' : 'Copy'),
                    exportOptions: exportOptions
                },
                {
                    extend: 'excelHtml5',
                    className: 'dt-export-btn dt-btn-excel',
                    filename: title,
                    text: '<i class="bi bi-file-earmark-excel"></i> ' + (isRtl ? 'إكسل' : 'Excel'),
                    exportOptions: exportOptions
                },
                {
                    extend: 'pdfHtml5',
                    className: 'dt-export-btn dt-btn-pdf',
                    filename: title,
                    title: title,
                    orientation: 'landscape',
                    pageSize: 'A4',
                    text: '<i class="bi bi-file-earmark-pdf"></i> PDF',
                    exportOptions: exportOptions
                },
                {
                    extend: 'printHtml5',
                    className: 'dt-export-btn dt-btn-print',
                    title: title,
                    orientation: 'landscape',
                    pageSize: 'A4',
                    text: '<i class="bi bi-printer"></i> ' + (isRtl ? 'طباعة' : 'Print'),
                    exportOptions: exportOptions,
                    customize: function (win) {
                        var doc = win.document;
                        if (isRtl) {
                            doc.documentElement.setAttribute('dir', 'rtl');
                            doc.body.style.direction = 'rtl';
                            doc.body.style.textAlign = 'right';
                        }
                        doc.body.style.fontFamily = "'Cairo', 'Segoe UI', Tahoma, sans-serif";
                        doc.body.style.fontSize = '13px';
                        doc.body.style.color = '#0f172a';

                        var header = doc.createElement('div');
                        header.style.textAlign = 'center';
                        header.style.marginBottom = '16px';
                        header.style.borderBottom = '2px solid #2563EB';
                        header.style.paddingBottom = '12px';
                        header.innerHTML = '<h1 style="margin:0;color:#1e3a8a;font-size:20px;font-weight:800">' +
                            title + '</h1>' +
                            '<p style="margin:4px 0 0;color:#64748b;font-size:12px">' +
                            'صيدلية الوليد — تم التصدير في ' +
                            new Date().toLocaleDateString('ar-EG') +
                            ' ' + new Date().toLocaleTimeString('ar-EG') +
                            '</p>';
                        doc.body.insertBefore(header, doc.body.firstChild);

                        var table = doc.querySelector('table');
                        if (table) {
                            table.style.borderCollapse = 'collapse';
                            table.style.width = '100%';
                            table.style.fontSize = '12px';
                            table.style.color = '#0f172a';
                            table.querySelectorAll('th').forEach(function (th) {
                                th.style.background = '#2563EB';
                                th.style.color = '#ffffff';
                                th.style.padding = '8px 10px';
                                th.style.border = '1px solid #dbeafe';
                            });
                            table.querySelectorAll('td').forEach(function (td) {
                                td.style.padding = '7px 10px';
                                td.style.border = '1px solid #e2e8f0';
                            });
                        }

                        doc.querySelectorAll('[data-print-exclude]').forEach(function (el) {
                            el.remove();
                        });
                    }
                }
            ];
        }

        $t.DataTable({
            paging: true,
            searching: true,
            ordering: true,
            info: true,
            pageLength: pageLength,
            lengthMenu: [10, 25, 50, 100],
            scrollX: true,
            order: [],
            columnDefs: [{ targets: '_all', className: 'text-center' }],
            language: isRtl ? arLanguage : {},
            dom: '<"row mb-2"<"col-sm-12 col-md-6"f><"col-sm-12 col-md-6"B>>' +
                 '<"row"<"col-sm-12"tr>>' +
                 '<"row mt-2"<"col-sm-12 col-md-5"i><"col-sm-12 col-md-7"p>>',
            buttons: buttons
        });

        $t.on('draw.dt', function () {
            $(this).find('[data-bs-toggle="tooltip"]').each(function () {
                if (bootstrap && bootstrap.Tooltip && !bootstrap.Tooltip.getInstance(this)) {
                    new bootstrap.Tooltip(this);
                }
            });
        });
    }

    document.addEventListener('DOMContentLoaded', function () {
        document.querySelectorAll('table.dt-table').forEach(initDataTable);
    });
})();

//==============================
// Motion — Reveal on Scroll + Counters + Ripple
//==============================
(() => {
    const reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const contentEl = document.querySelector('.content');
    const scrollRoot = (contentEl && getComputedStyle(contentEl).overflowY === 'auto') ? contentEl : null;

    // Reveal on scroll (staggered)
    if (!reduceMotion && 'IntersectionObserver' in window) {
        const targets = document.querySelectorAll(
            '.card-item, .chart-card, .table-card, .report-link, .report-filter, .dashboard-section, .section-header, .page-header'
        );

        const io = new IntersectionObserver((entries) => {
            entries.forEach((entry) => {
                if (!entry.isIntersecting) return;
                const el = entry.target;
                const row = el.parentElement;
                const idx = row ? Array.prototype.indexOf.call(row.children, el) : 0;
                el.style.setProperty('--d', Math.min(idx * 70, 350) + 'ms');
                el.classList.add('revealed');
                io.unobserve(el);
            });
        }, { root: scrollRoot, threshold: 0.08, rootMargin: '0px 0px -30px 0px' });

        targets.forEach(function (el) {
            el.classList.add('reveal');
            io.observe(el);
            el.addEventListener('transitionend', function (e) {
                if (e.target !== el || e.propertyName !== 'opacity') return;
                el.classList.remove('reveal');
            });
        });
    }

    // Count-up numbers
    const countEls = document.querySelectorAll('[data-count]');

    function animateCount(el) {
        const target = parseFloat(el.dataset.count);
        const dec = parseInt(el.dataset.decimals || '0', 10);
        const prefix = el.dataset.prefix || '';
        const suffix = el.dataset.suffix || '';
        if (reduceMotion || isNaN(target)) {
            el.textContent = prefix + target.toFixed(dec) + suffix;
            return;
        }
        const dur = 1400;
        const start = performance.now();
        function step(now) {
            const t = Math.min(1, (now - start) / dur);
            const eased = 1 - Math.pow(1 - t, 3);
            el.textContent = prefix + (target * eased).toFixed(dec) + suffix;
            if (t < 1) requestAnimationFrame(step);
        }
        requestAnimationFrame(step);
    }

    if (countEls.length && 'IntersectionObserver' in window) {
        const cio = new IntersectionObserver((entries) => {
            entries.forEach((entry) => {
                if (!entry.isIntersecting) return;
                animateCount(entry.target);
                cio.unobserve(entry.target);
            });
        }, { root: scrollRoot, threshold: 0.4 });
        countEls.forEach(function (el) { cio.observe(el); });
    } else {
        countEls.forEach(animateCount);
    }

    // Button ripple
    if (!reduceMotion) {
        document.querySelectorAll('.btn-primary, .btn-success, .btn-danger, .btn-warning, .btn-outline-primary').forEach(function (btn) {
            btn.addEventListener('click', function (e) {
                const r = this.getBoundingClientRect();
                const size = Math.max(r.width, r.height);
                const span = document.createElement('span');
                span.className = 'btn-ripple';
                span.style.width = span.style.height = size + 'px';
                span.style.left = (e.clientX - r.left - size / 2) + 'px';
                span.style.top = (e.clientY - r.top - size / 2) + 'px';
                this.appendChild(span);
                setTimeout(function () { span.remove(); }, 700);
            });
        });
    }
})();
