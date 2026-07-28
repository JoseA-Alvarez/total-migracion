(function () {
  const form = document.getElementById('login-form');
  const errorEl = document.getElementById('login-error');

  if (sessionStorage.getItem('tl_token')) {
    window.location.href = 'app.html';
    return;
  }

  form.addEventListener('submit', async (event) => {
    event.preventDefault();
    errorEl.hidden = true;

    const username = document.getElementById('username').value.trim();
    const password = document.getElementById('password').value;

    try {
      const response = await fetch('/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ username, password }),
      });

      const data = await response.json().catch(() => ({}));

      if (!response.ok) {
        throw new Error(data.error || 'Usuario o contraseña incorrectos');
      }

      sessionStorage.setItem('tl_token', data.token);
      sessionStorage.setItem('tl_user', username);
      window.location.href = 'app.html';
    } catch (err) {
      errorEl.textContent = err.message;
      errorEl.hidden = false;
    }
  });
})();
