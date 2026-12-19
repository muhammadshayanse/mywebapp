/* ===== Login / Register JS (wwwroot/js/auth.js) ===== */
(function () {
    'use strict';

    // Password ki eye button: show / hide
    document.querySelectorAll('.sh-eye').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var input = btn.parentElement.querySelector('input');
            var icon = btn.querySelector('i');
            var show = input.type === 'password';

            input.type = show ? 'text' : 'password';
            icon.classList.toggle('bi-eye', !show);
            icon.classList.toggle('bi-eye-slash', show);
            btn.setAttribute('aria-label', show ? 'Hide password' : 'Show password');
        });
    });
})();