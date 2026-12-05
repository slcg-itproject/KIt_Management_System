(function () {
  'use strict';
  var body = document.body;
  var sidebar = document.getElementById('sidebar-wrapper');
  var sidebarToggle = document.getElementById('sidebarToggle');
  var linksToggle = document.getElementById('homeLinksToggle');
  if (!body.classList.contains('home-dashboard') || !sidebar) return;

  var mobile = function () { return window.matchMedia('(max-width: 920px)').matches; };
  var store = function (key, value) { try { localStorage.setItem(key, value); } catch (_) {} };
  var read = function (key) { try { return localStorage.getItem(key); } catch (_) { return null; } };
  var backdrop = document.createElement('div');
  backdrop.className = 'home-sidebar-backdrop';
  backdrop.hidden = true;
  document.body.appendChild(backdrop);

  function closeSidebar() {
    body.classList.remove('sidebar-open');
    backdrop.hidden = true;
    if (sidebarToggle) sidebarToggle.setAttribute('aria-expanded', 'false');
  }
  if (read('homeSidebarCollapsed') === 'true' && !mobile()) body.classList.add('sidebar-collapsed');
  if (sidebarToggle) {
    sidebarToggle.setAttribute('aria-label', 'Toggle navigation sidebar');
    sidebarToggle.setAttribute('aria-expanded', 'false');
    sidebarToggle.addEventListener('click', function () {
      if (mobile()) {
        body.classList.remove('sidebar-collapsed');
        var open = !body.classList.contains('sidebar-open');
        body.classList.toggle('sidebar-open', open);
        backdrop.hidden = !open;
        sidebarToggle.setAttribute('aria-expanded', open ? 'true' : 'false');
      } else {
        var collapsed = !body.classList.contains('sidebar-collapsed');
        body.classList.toggle('sidebar-collapsed', collapsed);
        store('homeSidebarCollapsed', collapsed ? 'true' : 'false');
      }
    });
  }
  backdrop.addEventListener('click', closeSidebar);
  window.addEventListener('resize', function () { if (!mobile()) closeSidebar(); });

  var savedGroups = {};
  try { savedGroups = JSON.parse(read('homeMenuGroups') || '{}') || {}; } catch (_) {}
  var groups = sidebar.querySelectorAll('a[data-bs-toggle="collapse"]');
  function setGroup(toggle, open) {
    var id = (toggle.getAttribute('href') || '').slice(1);
    var panel = document.getElementById(id);
    if (!panel || !sidebar.contains(panel)) return;
    panel.classList.toggle('show', open);
    toggle.setAttribute('aria-expanded', open ? 'true' : 'false');
    savedGroups[id] = open;
    store('homeMenuGroups', JSON.stringify(savedGroups));
  }
  groups.forEach(function (toggle) {
    var id = (toggle.getAttribute('href') || '').slice(1);
    if (savedGroups[id]) setGroup(toggle, true);
    toggle.addEventListener('click', function (event) {
      event.preventDefault();
      var panel = document.getElementById(id);
      if (panel) setGroup(toggle, !panel.classList.contains('show'));
    });
  });

  var current = window.location.pathname.split('/').pop().toLowerCase();
  sidebar.querySelectorAll('a[href]').forEach(function (link) {
    var path = (link.getAttribute('href') || '').split('?')[0].split('/').pop().toLowerCase();
    if (!path || path !== current) return;
    link.classList.add('active');
    var parent = link.parentElement;
    while (parent && parent !== sidebar) {
      if (parent.classList.contains('collapse')) {
        var opener = sidebar.querySelector('a[href="#' + parent.id + '"]');
        if (opener) setGroup(opener, true);
      }
      parent = parent.parentElement;
    }
  });
  sidebar.addEventListener('click', function (event) {
    var link = event.target.closest('a[href]');
    if (mobile() && link && link.getAttribute('data-bs-toggle') !== 'collapse') closeSidebar();
  });

  if (linksToggle) {
    linksToggle.addEventListener('click', function () {
      var open = !body.classList.contains('top-links-open');
      body.classList.toggle('top-links-open', open);
      linksToggle.setAttribute('aria-expanded', open ? 'true' : 'false');
    });
  }
  document.querySelectorAll('.navbar-nav a[data-bs-toggle="dropdown"]').forEach(function (toggle) {
    toggle.addEventListener('click', function (event) {
      event.preventDefault();
      var item = toggle.closest('.dropdown');
      if (item) item.classList.toggle('open');
    });
  });
  document.addEventListener('keydown', function (event) {
    if (event.key === 'Escape') {
      closeSidebar();
      body.classList.remove('top-links-open');
      if (linksToggle) linksToggle.setAttribute('aria-expanded', 'false');
      document.querySelectorAll('.navbar-nav .dropdown.open').forEach(function (item) { item.classList.remove('open'); });
    }
  });
}());
