/* =========================================================
   FILE: wwwroot/js/dashboard.js

   Layout aur Overview ki JavaScript.
   Ye file _DashboardLayout.cshtml se har dashboard page par load hoti hai.

   Products aur Users ki JavaScript unki apni .cshtml file mein hai.
========================================================= */

(function () {
    'use strict';

    /* ---------------------------------------------------------
       1. Navbar Height

       Navbar ki actual height calculate karke CSS variable
       mein save karta hai, taake sidebar navbar ke neeche rahe.
    --------------------------------------------------------- */

    function setNavHeight() {
        var nav = document.querySelector('.sh-dnav');

        if (nav) {
            document.documentElement.style.setProperty(
                '--sh-nav-h',
                nav.offsetHeight + 'px'
            );
        }
    }

    // Page load hone par navbar height set karo
    setNavHeight();

    // Window resize hone par navbar height dobara calculate karo
    window.addEventListener('resize', setNavHeight);

    // Page completely load hone par height dobara set karo
    window.addEventListener('load', setNavHeight);

})();