/* ===== Dashboard JS (wwwroot/js/dashboard.js) ===== */
(function () {
    'use strict';

    /* ---------------------------------------------------------
       1) Sidebar: sections switch karna (Overview, Products ...)
    --------------------------------------------------------- */
    // Navbar ki asli height CSS variable me daalo (sidebar isi ke neeche se shuru hota hai)
    function setNavHeight() {
        var nav = document.querySelector('.sh-navbar');
        if (nav) document.documentElement.style.setProperty('--sh-nav-h', nav.offsetHeight + 'px');
    }
    setNavHeight();
    window.addEventListener('resize', setNavHeight);
    window.addEventListener('load', setNavHeight);

    var links = document.querySelectorAll('[data-section]');
    var titles = { categories: 'Categories', orders: 'Orders', customers: 'Customers', revenue: 'Revenue' };

    function showSection(name) {
        var id = (name === 'overview' || name === 'products') ? name : 'soon';
        document.querySelectorAll('.sh-section').forEach(function (s) {
            s.classList.toggle('active', s.id === 'sec-' + id);
        });
        if (id === 'soon') {
            document.getElementById('soonTitle').textContent = titles[name] || 'Coming soon';
        }
        document.querySelectorAll('.sh-side a').forEach(function (a) {
            a.classList.toggle('active', a.dataset.section === name);
        });
        window.scrollTo({ top: 0 });
    }

    links.forEach(function (a) {
        a.addEventListener('click', function (e) {
            e.preventDefault();
            var name = a.dataset.section;
            history.replaceState(null, '', '#' + name);
            showSection(name);
        });
    });

    showSection((location.hash || '#overview').replace('#', '') || 'overview');

    /* ---------------------------------------------------------
       2) Products (sirf frontend: data array me rehta hai)
          Backend lagane par yahan fetch/AJAX calls laga dena.
    --------------------------------------------------------- */
    var products = [];
    var nextId = 1;
    var deleteId = null;

    var productModal = new bootstrap.Modal(document.getElementById('productModal'));
    var deleteModal = new bootstrap.Modal(document.getElementById('deleteModal'));
    var rows = document.getElementById('variationRows');

    function esc(s) {
        return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
            return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
        });
    }

    function render() {
        var body = document.getElementById('productRows');
        document.getElementById('emptyState').style.display = products.length ? 'none' : '';
        document.getElementById('tableWrap').style.display = products.length ? '' : 'none';
        document.getElementById('statProducts').textContent = products.length;

        body.innerHTML = products.slice().reverse().map(function (p) {
            var vars = p.variations.length
                ? p.variations.map(function (v) {
                    return '<span class="sh-badge">' + esc(v.name) + (v.price > 0 ? ' +' + v.price : '') + '</span>';
                }).join('')
                : '<span class="text-muted">—</span>';

            return '<tr>' +
                '<td>' + p.id + '</td>' +
                '<td><strong>' + esc(p.name) + '</strong></td>' +
                '<td class="sh-desc">' + esc(p.description) + '</td>' +
                '<td>Rs ' + Number(p.price).toLocaleString(undefined, { minimumFractionDigits: 2 }) + '</td>' +
                '<td>' + vars + '</td>' +
                '<td class="text-end text-nowrap">' +
                '<button type="button" class="sh-icon-btn edit" title="Edit" data-edit="' + p.id + '"><i class="bi bi-pencil-square"></i></button>' +
                '<button type="button" class="sh-icon-btn delete" title="Delete" data-del="' + p.id + '"><i class="bi bi-trash3"></i></button>' +
                '</td></tr>';
        }).join('');
    }

    function addRow(name, price) {
        var div = document.createElement('div');
        div.className = 'sh-var-row';
        div.innerHTML =
            '<input type="text" class="form-control name" placeholder="e.g. Size - Large" />' +
            '<input type="number" step="0.01" min="0" class="form-control price" placeholder="Extra price" />' +
            '<button type="button" class="sh-var-remove" title="Remove"><i class="bi bi-x-lg"></i></button>';
        div.querySelector('.name').value = name || '';
        div.querySelector('.price').value = (price && price > 0) ? price : '';
        div.querySelector('.sh-var-remove').addEventListener('click', function () { div.remove(); });
        rows.appendChild(div);
    }

    function openForm(title, p) {
        document.getElementById('productModalTitle').textContent = title;
        document.getElementById('pId').value = p.id;
        document.getElementById('pName').value = p.name;
        document.getElementById('pPrice').value = p.price;
        document.getElementById('pDescription').value = p.description;
        rows.innerHTML = '';
        p.variations.forEach(function (v) { addRow(v.name, v.price); });
        productModal.show();
    }

    // Add
    document.getElementById('btnAdd').addEventListener('click', function () {
        openForm('Add product', { id: 0, name: '', price: '', description: '', variations: [] });
    });
    document.getElementById('btnAddVariation').addEventListener('click', function () { addRow('', ''); });

    // Edit / Delete buttons (table ke andar)
    document.getElementById('productRows').addEventListener('click', function (e) {
        var editBtn = e.target.closest('[data-edit]');
        var delBtn = e.target.closest('[data-del]');

        if (editBtn) {
            var p = products.find(function (x) { return x.id == editBtn.dataset.edit; });
            if (p) openForm('Edit product', p);
        }
        if (delBtn) {
            var d = products.find(function (x) { return x.id == delBtn.dataset.del; });
            if (d) {
                deleteId = d.id;
                document.getElementById('delName').textContent = d.name;
                deleteModal.show();
            }
        }
    });

    // Save (add / update)
    document.getElementById('productForm').addEventListener('submit', function (e) {
        e.preventDefault();

        var variations = [];
        rows.querySelectorAll('.sh-var-row').forEach(function (r) {
            var n = r.querySelector('.name').value.trim();
            var pr = parseFloat(r.querySelector('.price').value) || 0;
            if (n) variations.push({ name: n, price: pr });
        });

        var id = parseInt(document.getElementById('pId').value, 10);
        var data = {
            name: document.getElementById('pName').value.trim(),
            price: parseFloat(document.getElementById('pPrice').value) || 0,
            description: document.getElementById('pDescription').value.trim(),
            variations: variations
        };

        if (id === 0) {
            data.id = nextId++;
            products.push(data);
        } else {
            var idx = products.findIndex(function (x) { return x.id === id; });
            data.id = id;
            if (idx > -1) products[idx] = data;
        }

        productModal.hide();
        render();
    });

    // Delete confirm
    document.getElementById('btnConfirmDelete').addEventListener('click', function () {
        products = products.filter(function (x) { return x.id !== deleteId; });
        deleteModal.hide();
        render();
    });

    render();
})();