
/* =========================================================
   DASHBOARD JAVASCRIPT
   File: wwwroot/js/dashboard.js

   Is file mein:
   1. Sidebar navigation
   2. Products Add / Edit / Delete
   3. Product variations
   4. Users Search / Delete
========================================================= */


/* =========================================================
   PART 1: DASHBOARD SIDEBAR NAVIGATION
   Overview, Products, Categories, Orders, Customers, Users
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


    /* ---------------------------------------------------------
       2. Sidebar Links

       data-section attribute wale tamam links select karta hai.
       Example: data-section="products"
    --------------------------------------------------------- */

    var links = document.querySelectorAll('[data-section]');

    // Coming Soon sections ke titles
    var titles = {
        categories: 'Categories',
        orders: 'Orders',
        customers: 'Customers',
        revenue: 'Revenue'
    };


    /* ---------------------------------------------------------
       3. Show Section Function

       Sidebar mein jis section par click hoga, sirf wahi section
       show hoga aur baqi sections hide ho jayenge.
    --------------------------------------------------------- */

    function showSection(name) {

        // Available dashboard sections
        var allowedSections = [
            'overview',
            'products',
            'categories',
            'orders',
            'customers',
            'users'
        ];

        // Check karo ke requested section available hai ya nahi
        var id = allowedSections.includes(name) ? name : 'soon';

        // Tamam sections ko show/hide karo
        document.querySelectorAll('.sh-section').forEach(function (s) {
            s.classList.toggle('active', s.id === 'sec-' + id);
        });

        // Agar Coming Soon section hai to uska title change karo
        if (id === 'soon') {
            document.getElementById('soonTitle').textContent =
                titles[name] || 'Coming soon';
        }

        // Sidebar mein active link highlight karo
        document.querySelectorAll('.sh-side a').forEach(function (a) {
            a.classList.toggle('active', a.dataset.section === name);
        });

        // Section change hone par page top par le jao
        window.scrollTo({ top: 0 });
    }


    /* ---------------------------------------------------------
       4. Sidebar Click Event

       Sidebar link click hone par:
       - Default page navigation stop hoti hai
       - URL hash update hota hai
       - Selected section show hota hai
    --------------------------------------------------------- */

    links.forEach(function (a) {

        a.addEventListener('click', function (e) {

            e.preventDefault();

            // Click kiye gaye link ka section name
            var name = a.dataset.section;

            // URL mein section ka naam update karo
            history.replaceState(null, '', '#' + name);

            // Selected section show karo
            showSection(name);
        });

    });


    /* ---------------------------------------------------------
       5. Page Load Section

       Page refresh hone par URL hash check karta hai.
       Agar hash nahi hai to Overview open hota hai.
    --------------------------------------------------------- */

    showSection(
        (location.hash || '#overview').replace('#', '') || 'overview'
    );

})();



/* =========================================================
   PART 2: PRODUCTS MANAGEMENT
   Add, Edit, Delete Products aur Variations
========================================================= */

(function () {
    'use strict';


    /* ---------------------------------------------------------
       1. Product Variables

       products = products ka temporary frontend data
       nextId = naye product ki ID
       deleteId = delete hone wale product ki ID
    --------------------------------------------------------- */

    var products = [];
    var nextId = 1;
    var deleteId = null;


    /* ---------------------------------------------------------
       2. Bootstrap Modals

       Add/Edit Product aur Delete Product ke popup initialize
       karte hain.
    --------------------------------------------------------- */

    var productModal = new bootstrap.Modal(
        document.getElementById('productModal')
    );

    var deleteModal = new bootstrap.Modal(
        document.getElementById('deleteModal')
    );

    // Product variations ke rows ka container
    var rows = document.getElementById('variationRows');


    /* ---------------------------------------------------------
       3. Escape Function

       User ke input mein HTML special characters ko safe text
       mein convert karta hai.
       Isse HTML injection ka risk kam hota hai.
    --------------------------------------------------------- */

    function esc(s) {
        return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
            return {
                '&': '&amp;',
                '<': '&lt;',
                '>': '&gt;',
                '"': '&quot;',
                "'": '&#39;'
            }[c];
        });
    }


    /* ---------------------------------------------------------
       4. Render Function

       Products array ka data HTML table mein display karta hai.
       Product add, edit ya delete hone par table update hoti hai.
    --------------------------------------------------------- */

    function render() {

        var body = document.getElementById('productRows');

        // Agar products available hain to empty message hide karo
        document.getElementById('emptyState').style.display =
            products.length ? 'none' : '';

        // Products table ko show/hide karo
        document.getElementById('tableWrap').style.display =
            products.length ? '' : 'none';

        // Dashboard par total products count update karo
        document.getElementById('statProducts').textContent =
            products.length;


        // Products ko reverse order mein table mein display karo
        body.innerHTML = products.slice().reverse().map(function (p) {

            // Product variations display karna
            var vars = p.variations.length
                ? p.variations.map(function (v) {

                    return '<span class="sh-badge">' +
                        esc(v.name) +
                        (v.price > 0 ? ' +' + v.price : '') +
                        '</span>';

                }).join('')

                : '<span class="text-muted">—</span>';


            // Product ki complete table row
            return '<tr>' +

                '<td>' + p.id + '</td>' +

                '<td><strong>' + esc(p.name) + '</strong></td>' +

                '<td class="sh-desc">' + esc(p.description) + '</td>' +

                '<td>Rs ' +
                Number(p.price).toLocaleString(undefined, {
                    minimumFractionDigits: 2
                }) +
                '</td>' +

                '<td>' + vars + '</td>' +

                '<td class="text-end text-nowrap">' +

                // Edit product button
                '<button type="button" class="sh-icon-btn edit" title="Edit" data-edit="' +
                p.id +
                '"><i class="bi bi-pencil-square"></i></button>' +

                // Delete product button
                '<button type="button" class="sh-icon-btn delete" title="Delete" data-del="' +
                p.id +
                '"><i class="bi bi-trash3"></i></button>' +

                '</td></tr>';

        }).join('');
    }


    /* ---------------------------------------------------------
       5. Add Variation Row

       Product form mein new variation input fields add karta hai.
       Example: Size - Large, Extra Price 200.
    --------------------------------------------------------- */

    function addRow(name, price) {

        var div = document.createElement('div');

        div.className = 'sh-var-row';

        div.innerHTML =
            '<input type="text" class="form-control name" placeholder="e.g. Size - Large" />' +

            '<input type="number" step="0.01" min="0" class="form-control price" placeholder="Extra price" />' +

            '<button type="button" class="sh-var-remove" title="Remove"><i class="bi bi-x-lg"></i></button>';


        // Variation name set karo
        div.querySelector('.name').value = name || '';

        // Variation price set karo
        div.querySelector('.price').value =
            (price && price > 0) ? price : '';


        // Remove button click hone par variation row remove karo
        div.querySelector('.sh-var-remove').addEventListener('click', function () {
            div.remove();
        });

        // Variation row ko form mein add karo
        rows.appendChild(div);
    }


    /* ---------------------------------------------------------
       6. Open Product Form

       Add aur Edit dono ke liye same modal use hota hai.
       Title aur product ki details modal mein set hoti hain.
    --------------------------------------------------------- */

    function openForm(title, p) {

        document.getElementById('productModalTitle').textContent = title;

        document.getElementById('pId').value = p.id;

        document.getElementById('pName').value = p.name;

        document.getElementById('pPrice').value = p.price;

        document.getElementById('pDescription').value = p.description;


        // Purani variation rows clear karo
        rows.innerHTML = '';

        // Existing variations dobara form mein add karo
        p.variations.forEach(function (v) {
            addRow(v.name, v.price);
        });

        // Product modal open karo
        productModal.show();
    }


    /* ---------------------------------------------------------
       7. Add Product Button

       Add Product button click hone par empty form open hota hai.
       ID 0 ka matlab hai ke ye naya product hai.
    --------------------------------------------------------- */

    document.getElementById('btnAdd').addEventListener('click', function () {

        openForm('Add product', {
            id: 0,
            name: '',
            price: '',
            description: '',
            variations: []
        });

    });


    /* ---------------------------------------------------------
       8. Add Variation Button

       Product form mein extra variation row add karta hai.
    --------------------------------------------------------- */

    document.getElementById('btnAddVariation').addEventListener('click', function () {

        addRow('', '');

    });


    /* ---------------------------------------------------------
       9. Edit / Delete Product Buttons

       Product table ke andar Edit ya Delete button click hone
       par us product ka data find kiya jata hai.
    --------------------------------------------------------- */

    document.getElementById('productRows').addEventListener('click', function (e) {

        var editBtn = e.target.closest('[data-edit]');

        var delBtn = e.target.closest('[data-del]');


        // Edit button click
        if (editBtn) {

            var p = products.find(function (x) {
                return x.id == editBtn.dataset.edit;
            });

            if (p) {
                openForm('Edit product', p);
            }
        }


        // Delete button click
        if (delBtn) {

            var d = products.find(function (x) {
                return x.id == delBtn.dataset.del;
            });

            if (d) {

                // Delete hone wale product ki ID save karo
                deleteId = d.id;

                // Confirmation modal mein product name show karo
                document.getElementById('delName').textContent = d.name;

                // Delete confirmation modal open karo
                deleteModal.show();
            }
        }

    });


    /* ---------------------------------------------------------
       10. Save Product

       Product form submit hone par:
       - Form data collect hota hai
       - Variations collect hoti hain
       - New product add hota hai ya existing update hota hai
    --------------------------------------------------------- */

    document.getElementById('productForm').addEventListener('submit', function (e) {

        // Default form submission stop karo
        e.preventDefault();


        // Product variations collect karo
        var variations = [];

        rows.querySelectorAll('.sh-var-row').forEach(function (r) {

            var n = r.querySelector('.name').value.trim();

            var pr = parseFloat(r.querySelector('.price').value) || 0;

            // Sirf woh variations add karo jinka name available hai
            if (n) {
                variations.push({
                    name: n,
                    price: pr
                });
            }

        });


        // Product ID read karo
        var id = parseInt(document.getElementById('pId').value, 10);


        // Product form ka data collect karo
        var data = {

            name: document.getElementById('pName').value.trim(),

            price: parseFloat(document.getElementById('pPrice').value) || 0,

            description: document.getElementById('pDescription').value.trim(),

            variations: variations

        };


        // ID 0 hai to new product add karo
        if (id === 0) {

            data.id = nextId++;

            products.push(data);

        }

        // ID 0 nahi hai to existing product update karo
        else {

            var idx = products.findIndex(function (x) {
                return x.id === id;
            });

            data.id = id;

            if (idx > -1) {
                products[idx] = data;
            }
        }


        // Modal close karo
        productModal.hide();

        // Updated products table display karo
        render();

    });


    /* ---------------------------------------------------------
       11. Confirm Product Delete

       Delete confirmation button click hone par selected product
       products array se remove hota hai.
    --------------------------------------------------------- */

    document.getElementById('btnConfirmDelete').addEventListener('click', function () {

        // Selected product remove karo
        products = products.filter(function (x) {
            return x.id !== deleteId;
        });

        // Delete modal close karo
        deleteModal.hide();

        // Table update karo
        render();

    });


    /* ---------------------------------------------------------
       12. Initial Render

       Page load hone par products table initialize karo.
    --------------------------------------------------------- */

    render();

})();



/* =========================================================
   PART 3: USERS MANAGEMENT
   Users Search aur Delete Confirmation
========================================================= */

(function () {
    'use strict';


    /* ---------------------------------------------------------
       1. Delete User Modal

       Users section mein delete button click hone par
       confirmation popup show karta hai.
    --------------------------------------------------------- */

    var modalEl = document.getElementById('deleteUserModal');

    // Agar Users modal page par nahi hai to code stop karo
    if (!modalEl) return;

    // Bootstrap delete user modal initialize karo
    var deleteModal = new bootstrap.Modal(modalEl);


    /* ---------------------------------------------------------
       2. Delete User Button

       Delete button click hone par:
       - User ID hidden input mein save hoti hai
       - User name confirmation popup mein show hota hai
       - Delete modal open hota hai

       Actual deletion backend UsersController karega.
    --------------------------------------------------------- */

    document.querySelectorAll('.js-del-user').forEach(function (btn) {

        btn.addEventListener('click', function () {

            // Selected user ki ID hidden input mein set karo
            document.getElementById('delUserId').value = btn.dataset.id;

            // Confirmation modal mein user name show karo
            document.getElementById('delUserName').textContent = btn.dataset.name;

            // Delete confirmation popup open karo
            deleteModal.show();

        });

    });


    /* ---------------------------------------------------------
       3. User Search

       User name ya email type karne par table ki rows filter
       hoti hain.
    --------------------------------------------------------- */

    var search = document.getElementById('userSearch');

    // Agar search input available nahi hai to code stop karo
    if (!search) return;


    // Users table ki tamam rows select karo
    var rows = document.querySelectorAll('#usersTable tbody tr');

    // Users count ka element
    var count = document.getElementById('userCount');

    // No match message
    var noMatch = document.getElementById('noMatch');

    // Users table ka wrapper
    var tableWrap = document.querySelector('#usersTable').closest('.table-responsive');


    /* ---------------------------------------------------------
       4. Search Input Event

       Har key press par:
       - Search text lowercase hota hai
       - Har user ka name/email check hota hai
       - Matching rows show hoti hain
       - Non-matching rows hide hoti hain
       - Total visible users count update hota hai
    --------------------------------------------------------- */

    search.addEventListener('input', function () {

        // Search text trim aur lowercase karo
        var q = search.value.trim().toLowerCase();

        // Visible users count
        var visible = 0;


        // Har user row ko check karo
        rows.forEach(function (r) {

            // User ke name aur email mein search karo
            var match = r.dataset.search.indexOf(q) !== -1;

            // Match hone par row show karo, warna hide karo
            r.style.display = match ? '' : 'none';

            // Matching user ka count increase karo
            if (match) {
                visible++;
            }

        });


        // Visible users ka count update karo
        count.textContent = visible;

        // Agar koi user match nahi hota to message show karo
        noMatch.classList.toggle('d-none', visible !== 0);

        // Agar koi result nahi hai to table hide karo
        tableWrap.classList.toggle('d-none', visible === 0);

    });

})();
