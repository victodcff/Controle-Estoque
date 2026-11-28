// Service worker do Controle de Estoque.
// - Páginas (têm dados e exigem login) NUNCA ficam em cache: sempre rede, e sem internet mostra /offline.html.
// - Arquivos estáticos (css, js, imagens, ícones) ficam em cache para o app abrir rápido.
// Ao mudar este arquivo, aumente VERSAO para limpar o cache antigo.
const VERSAO = 'v3';
const CACHE = 'controle-estoque-' + VERSAO;
const OFFLINE_URL = '/offline.html';
const PRE = [OFFLINE_URL, '/icon-192.png', '/icon-512.png', '/icon.svg'];

self.addEventListener('install', event => {
  event.waitUntil(caches.open(CACHE).then(c => c.addAll(PRE)));
  self.skipWaiting();
});

self.addEventListener('activate', event => {
  event.waitUntil((async () => {
    const nomes = await caches.keys();
    await Promise.all(nomes.filter(n => n.startsWith('controle-estoque-') && n !== CACHE).map(n => caches.delete(n)));
    if (self.registration.navigationPreload) await self.registration.navigationPreload.enable();
    await self.clients.claim();
  })());
});

const ESTATICO = /^\/(css|js|img|lib)\/|\.(png|svg|ico|webp|woff2?)$/;

self.addEventListener('fetch', event => {
  const req = event.request;
  if (req.method !== 'GET') return;                     // POST (salvar estoque etc.) vai direto à rede
  const url = new URL(req.url);
  if (url.origin !== location.origin) return;

  // páginas: rede primeiro; offline → tela de aviso
  if (req.mode === 'navigate') {
    event.respondWith((async () => {
      try {
        return (await event.preloadResponse) || (await fetch(req));
      } catch {
        return (await caches.match(OFFLINE_URL)) || Response.error();
      }
    })());
    return;
  }

  // estáticos: usa o cache e atualiza em segundo plano
  if (ESTATICO.test(url.pathname)) {
    event.respondWith((async () => {
      const cache = await caches.open(CACHE);
      const guardado = await cache.match(req);
      const rede = fetch(req).then(res => { if (res.ok) cache.put(req, res.clone()); return res; }).catch(() => guardado);
      return guardado || rede;
    })());
  }
});
