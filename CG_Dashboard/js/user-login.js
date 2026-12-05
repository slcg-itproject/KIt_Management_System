(function () {
  'use strict';
  var password = document.getElementById('TextBox2');
  var toggle = document.getElementById('passwordToggle');
  if (!password || !toggle) return;

  toggle.addEventListener('click', function () {
    var showing = password.type === 'password';
    password.type = showing ? 'text' : 'password';
    toggle.setAttribute('aria-pressed', showing ? 'true' : 'false');
    toggle.setAttribute('aria-label', showing ? 'Hide password' : 'Show password');
    password.focus();
  });
}());
