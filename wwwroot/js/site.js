(() => {
  const painel = {
    /** POST em JSON com o token anti-CSRF. Em caso de sessão expirada, volta para o login. */
    async post(url, body) {
      const token = document.querySelector('#af input[name="__RequestVerificationToken"]')?.value ?? '';
      const r = await fetch(url, {
        method: 'POST',
        credentials: 'same-origin',
        headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token },
        body: JSON.stringify(body)
      });
      if (r.redirected || r.status === 401) {
        location.href = '/Conta/Login';
        throw new Error('Sessão expirada');
      }
      if (!r.ok) {
        let msg = 'Não foi possível salvar';
        try { msg = (await r.json()).erro || msg; } catch { /* sem corpo */ }
        throw new Error(msg);
      }
      return r.json();
    },

    setStatus(state, text) {
      const s = document.getElementById('status');
      if (!s) return;
      s.dataset.state = state;
      const t = document.getElementById('statusText');
      if (t) t.textContent = text;
    },

    toast(msg) {
      let t = document.getElementById('toast');
      if (!t) {
        t = document.createElement('div');
        t.id = 'toast';
        document.body.appendChild(t);
      }
      t.textContent = msg;
      t.classList.add('show');
      clearTimeout(t._h);
      t._h = setTimeout(() => t.classList.remove('show'), 2600);
    },

    /** 1.5 -> "1,5" */
    fmt(n) { return String(Math.round(n * 100) / 100).replace('.', ','); },

    /** aceita "1,5" ou "1.5" */
    num(v) {
      const n = parseFloat(String(v).replace(',', '.'));
      return Number.isFinite(n) ? n : 0;
    }
  };

  window.painel = painel;

  // tema claro/escuro
  function aplicarTema(t) {
    document.documentElement.dataset.theme = t;
    try { localStorage.setItem('tema', t); } catch { /* sem storage */ }
  }
  document.querySelectorAll('[data-theme-toggle]').forEach(b => b.addEventListener('click', () =>
    aplicarTema(document.documentElement.dataset.theme === 'dark' ? 'light' : 'dark')));
  document.querySelectorAll('[data-theme-set]').forEach(b => b.addEventListener('click', () => aplicarTema(b.dataset.themeSet)));

  // olhinho da senha
  document.addEventListener('click', e => {
    const b = e.target.closest('[data-eye]');
    if (!b) return;
    const inp = b.parentElement.querySelector('input');
    const mostrar = inp.type === 'password';
    inp.type = mostrar ? 'text' : 'password';
    b.classList.toggle('on', mostrar);
    b.setAttribute('aria-label', mostrar ? 'Ocultar senha' : 'Mostrar senha');
    inp.focus();
  });

  // confirmação ao sair da conta
  const dlgSair = document.getElementById('dlgSair');
  let formSair = null;
  if (dlgSair) {
    document.addEventListener('submit', e => {
      const f = e.target;
      if (!f.matches || !f.matches('form[data-sair]') || f.dataset.ok) return;
      e.preventDefault();
      formSair = f;
      dlgSair.showModal();
    });
    document.getElementById('sairCancelar').addEventListener('click', () => dlgSair.close());
    document.getElementById('sairOk').addEventListener('click', () => {
      if (formSair) { formSair.dataset.ok = '1'; formSair.submit(); }
    });
  }

  // fecha menus abertos ao clicar fora
  document.addEventListener('click', e => {
    document.querySelectorAll('details.menu-wrap[open]').forEach(d => { if (!d.contains(e.target)) d.open = false; });
  });

  document.querySelectorAll('.flash').forEach(f => setTimeout(() => f.classList.add('hide'), 4500));

  // ---------- PWA: service worker + botão "Instalar app" ----------
  if ('serviceWorker' in navigator) {
    window.addEventListener('load', () => {
      navigator.serviceWorker.register('/sw.js', { scope: '/' }).then(reg => {
        reg.addEventListener('updatefound', () => {
          const novo = reg.installing;
          if (novo) novo.addEventListener('statechange', () => {
            if (novo.state === 'installed' && navigator.serviceWorker.controller) window.painel.toast && window.painel.toast('App atualizado. Ele usa a nova versão na próxima abertura.');
          });
        });
      }).catch(() => { });
    });
  }

  let convite = null;
  const botoes = () => document.querySelectorAll('[data-instalar]');
  window.addEventListener('beforeinstallprompt', e => {
    e.preventDefault();
    convite = e;
    botoes().forEach(b => { b.hidden = false; });
  });
  document.addEventListener('click', async e => {
    if (!e.target.closest('[data-instalar]') || !convite) return;
    convite.prompt();
    await convite.userChoice.catch(() => { });
    convite = null;
    botoes().forEach(b => { b.hidden = true; });
  });
  window.addEventListener('appinstalled', () => botoes().forEach(b => { b.hidden = true; }));
})();
