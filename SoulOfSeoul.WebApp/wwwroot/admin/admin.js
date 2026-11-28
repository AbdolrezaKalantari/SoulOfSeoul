/* پنل مدیریت — اسکریپت واحد همه‌ی صفحات */
(function () {
    'use strict';

    var $ = function (selector, scope) { return (scope || document).querySelector(selector); };
    var $$ = function (selector, scope) { return Array.prototype.slice.call((scope || document).querySelectorAll(selector)); };
    var on = function (el, type, handler) { if (el) el.addEventListener(type, handler); };
    var faNum = function (value) { return Number(value).toLocaleString('fa-IR'); };

    /* آیا این فرم همین حالا می‌تواند ارسال شود؟ (اعتبارسنجی jQuery در صورت موجود بودن) */
    function isSubmittable(form) {
        var jq = window.jQuery;
        if (jq && typeof jq(form).valid === 'function') return jq(form).valid();
        return form.checkValidity ? form.checkValidity() !== false : true;
    }

    /* ---------- چیدمان: منوی کناری ---------- */
    function initSidebar() {
        var wrapper = $('#adminWrapper');
        if (!wrapper) return;

        var toggle = $('.menu-toggle', wrapper);
        var backdrop = $('.sidebar-backdrop', wrapper);

        function close() {
            wrapper.classList.remove('nav-open');
            if (toggle) toggle.setAttribute('aria-expanded', 'false');
        }

        on(toggle, 'click', function () {
            var open = wrapper.classList.toggle('nav-open');
            toggle.setAttribute('aria-expanded', String(open));
        });
        on(backdrop, 'click', close);
        on(document, 'keydown', function (event) { if (event.key === 'Escape') close(); });
    }

    /* ---------- تأیید عملیات حساس روی فرم‌ها ---------- */
    function initConfirmForms() {
        on(document, 'submit', function (event) {
            var form = event.target;
            if (!(form instanceof HTMLFormElement) || !form.dataset.confirm) return;
            if (!window.confirm(form.dataset.confirm)) event.preventDefault();
        });
    }

    /* ---------- داشبورد: لاگ‌های سیستم ---------- */
    function initLogs() {
        var box = $('#logBox');
        if (!box) return;

        var list = $('#logList');
        var empty = $('#logEmpty');
        var status = $('#logStatus');
        var countdown = $('#logCountdown');
        var url = box.dataset.url;
        if (!list || !url) return;

        var INTERVAL = 10;
        var remaining = INTERVAL;
        var loading = false;

        function render(items) {
            list.replaceChildren();
            if (empty) empty.hidden = items.length > 0;
            items.forEach(function (l) {
                var li = document.createElement('li');
                li.className = 'log-item log-' + String(l.level).toLowerCase();

                var lvl = document.createElement('span');
                lvl.className = 'log-level';
                lvl.textContent = l.level;

                var time = document.createElement('span');
                time.className = 'log-time';
                time.textContent = ' ' + l.time;

                var msg = document.createElement('span');
                msg.textContent = l.message;

                li.append(lvl, time, document.createElement('br'), msg);
                list.appendChild(li);
            });
        }

        function refresh() {
            if (loading) return;
            loading = true;
            fetch(url, { headers: { 'Accept': 'application/json' } })
                .then(function (r) {
                    if (!r.ok) throw new Error(r.status);
                    return r.json();
                })
                .then(function (items) {
                    render(items);
                    if (status) status.textContent = 'به‌روز شد';
                })
                .catch(function () {
                    if (status) status.textContent = 'خطا در دریافت';
                })
                .then(function () {
                    loading = false;
                    remaining = INTERVAL;
                });
        }

        on(document, 'visibilitychange', function () { if (!document.hidden) remaining = 1; });

        if (countdown) countdown.textContent = '(به‌روزرسانی بعدی: ' + remaining + ' ثانیه)';
        setInterval(function () {
            if (document.hidden) return;
            if (loading) {
                if (countdown) countdown.textContent = '(در حال به‌روزرسانی...)';
                return;
            }
            remaining--;
            if (remaining <= 0) { refresh(); return; }
            if (countdown) countdown.textContent = '(به‌روزرسانی بعدی: ' + remaining + ' ثانیه)';
        }, 1000);
    }

    /* ---------- داشبورد: فضای ذخیره‌سازی ---------- */
    function initStorage() {
        var card = $('#storageCard');
        if (!card) return;

        var bar = $('#storageBar');
        var text = $('#storageText');
        var url = card.dataset.url;
        if (!url || !bar || !text) return;

        function fmt(bytes) {
            var gb = Math.pow(1024, 3), mb = Math.pow(1024, 2);
            if (bytes >= gb) return (bytes / gb).toFixed(2) + ' GB';
            if (bytes >= mb) return (bytes / mb).toFixed(2) + ' MB';
            if (bytes >= 1024) return (bytes / 1024).toFixed(1) + ' KB';
            return bytes + ' B';
        }

        fetch(url, { headers: { 'X-Requested-With': 'XMLHttpRequest' } })
            .then(function (r) { return r.ok ? r.json() : { ok: false }; })
            .then(function (d) {
                if (!d.ok) { text.textContent = 'نامشخص'; return; }
                var p = Math.max(0, Math.min(100, d.percent));
                bar.style.width = p + '%';
                text.textContent = fmt(d.used) + ' از ' + fmt(d.capacity) + ' — ' + p + '%';
            })
            .catch(function () { text.textContent = 'نامشخص'; });
    }

    /* ---------- جستجوی زنده در جدول‌ها ---------- */
    function initTableSearch() {
        var trackInput = $('#trackSearch');
        if (trackInput) {
            var trackRows = $$('#trackTable tbody tr');
            var trackCount = $('#trackCount');
            var noResult = $('#noResult');
            var timer;

            on(trackInput, 'input', function () {
                clearTimeout(timer);
                timer = setTimeout(function () {
                    var q = trackInput.value.trim().toLowerCase();
                    var visible = 0;
                    trackRows.forEach(function (r) {
                        var show = !q || r.dataset.search.indexOf(q) !== -1;
                        r.hidden = !show;
                        if (show) visible++;
                    });
                    if (trackCount) trackCount.textContent = visible;
                    if (noResult) noResult.hidden = visible !== 0;
                }, 150);
            });
        }

        var albumInput = $('#albumSearch');
        if (albumInput) {
            var albumRows = $$('#albumTable tbody tr');
            on(albumInput, 'input', function () {
                var q = albumInput.value.trim().toLowerCase();
                albumRows.forEach(function (r) {
                    r.hidden = Boolean(q) && r.dataset.search.indexOf(q) === -1;
                });
            });
        }
    }

    /* ---------- پیش‌نمایش تصویر انتخاب‌شده ---------- */
    function initImagePreview() {
        $$('input[type="file"][data-preview]').forEach(function (input) {
            input.addEventListener('change', function () {
                var img = document.getElementById(input.dataset.preview);
                if (!img) return;
                var file = input.files && input.files[0];
                if (file) {
                    img.src = URL.createObjectURL(file);
                    img.hidden = false;
                } else {
                    img.removeAttribute('src');
                    img.hidden = true;
                }
            });
        });
    }

    /* ---------- نمایش نام فایل و شمارنده‌ی متن ---------- */
    function initStoryForm() {
        $$('input[type="file"][data-file-target]').forEach(function (input) {
            input.addEventListener('change', function () {
                var target = document.getElementById(input.dataset.fileTarget);
                if (target) target.textContent = input.files.length ? input.files[0].name : '';
            });
        });

        var desc = $('textarea[name="Description"]');
        var counter = $('#descCounter');
        if (!desc || !counter) return;

        var max = Number(desc.getAttribute('maxlength')) || 500;
        function update() {
            counter.textContent = faNum(desc.value.length) + ' / ' + faNum(max);
        }
        desc.addEventListener('input', update);
        update();
    }

    /* ---------- درج پیوند در بیوگرافی هنرمند ---------- */
    function initBioLink() {
        var btn = $('#bioLinkBtn');
        var textarea = $('#Bio');
        if (!btn || !textarea) return;

        btn.addEventListener('click', function () {
            var start = textarea.selectionStart, end = textarea.selectionEnd;
            if (start === end) { alert('ابتدا یک کلمه را انتخاب کنید.'); return; }

            var url = prompt('آدرس را وارد کنید (https://... یا /مسیر-داخلی):', 'https://');
            if (!url || !(/^https?:\/\//.test(url) || /^\/(?!\/)/.test(url))) {
                if (url) alert('آدرس نامعتبر است.');
                return;
            }

            var selected = textarea.value.substring(start, end).replace(/[[\]]/g, '');
            var insert = '[' + selected + '](' + url + ')';
            textarea.value = textarea.value.substring(0, start) + insert + textarea.value.substring(end);
            textarea.focus();
            textarea.setSelectionRange(start, start + insert.length);
        });
    }

    /* ---------- فرم ویرایش هنرمند: وضعیت، پیش‌نمایش و لایه‌ی ذخیره ---------- */
    function initArtistEdit() {
        var active = $('#IsActive');
        var statusText = $('#statusText');
        if (active && statusText) {
            active.addEventListener('change', function () {
                statusText.textContent = active.checked ? 'فعال' : 'غیرفعال';
            });
        }

        var form = $('#editForm');
        var overlay = $('#savingOverlay');
        var saveBtn = $('#saveBtn');
        if (!form || !overlay || !saveBtn) return;

        var label = saveBtn.textContent;

        form.addEventListener('submit', function () {
            if (!isSubmittable(form)) return;
            overlay.classList.add('show');
            /* غیرفعال‌کردن بعد از شروع ارسال تا فرم همچنان post شود */
            setTimeout(function () {
                saveBtn.disabled = true;
                saveBtn.textContent = 'در حال ذخیره...';
            }, 0);
        });

        /* بازگشت با دکمه‌ی عقب مرورگر */
        window.addEventListener('pageshow', function (e) {
            if (!e.persisted) return;
            overlay.classList.remove('show');
            saveBtn.disabled = false;
            saveBtn.textContent = label;
        });
    }

    /* ---------- فرم ترک: محدودیت حجم فایل و قفل دکمه‌ی ارسال ---------- */
    function initTrackForm() {
        var form = $('#trackForm');
        if (!form) return;

        var fileInput = $('#Track_AudioFile');
        var MAX = 50 * 1024 * 1024;

        on(fileInput, 'change', function () {
            var f = fileInput.files[0];
            if (f && f.size > MAX) {
                alert('حجم فایل نباید بیشتر از ۵۰ مگابایت باشد');
                fileInput.value = '';
            }
        });

        form.addEventListener('submit', function () {
            var btn = $('#submitBtn');
            if (!btn || !isSubmittable(form)) return;
            btn.disabled = true;
            btn.textContent = btn.dataset.submittingText || 'در حال ذخیره...';
        });
    }

    [
        initSidebar,
        initConfirmForms,
        initLogs,
        initStorage,
        initTableSearch,
        initImagePreview,
        initStoryForm,
        initBioLink,
        initArtistEdit,
        initTrackForm
    ].forEach(function (init) { init(); });
})();
