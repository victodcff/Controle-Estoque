(() => {
  const root = document.getElementById('lista');
  if (!root) return;

  const { post, setStatus, toast, fmt, num } = window.painel;
  const d = root.dataset;
  const listaId = Number(d.listaId);
  const timers = new Map();
  let emAndamento = 0;
  let ultimoErro = false;

  async function comStatus(fn) {
    emAndamento++;
    ultimoErro = false;
    setStatus('saving', 'Salvando…');
    try {
      return await fn();
    } catch (err) {
      ultimoErro = true;
      setStatus('err', (err && err.message) || 'Falha ao salvar');
      toast((err && err.message) || 'Falha ao salvar');
      throw err;
    } finally {
      emAndamento--;
      if (emAndamento === 0 && !ultimoErro) setStatus('ok', 'Sincronizado');
    }
  }

  function atualizarResumo() {
    const itens = [...root.querySelectorAll('.item')];
    const feitos = itens.filter(i => i.querySelector('.chk').checked).length;
    document.getElementById('resumoLista').textContent = `${itens.length} itens · ${feitos} comprados`;
    document.getElementById('barra').style.width = itens.length ? (feitos * 100 / itens.length) + '%' : '0%';
  }

  function salvarItem(item) {
    const quantidade = Math.max(0, num(item.querySelector('input[type=number]').value));
    const comprado = item.querySelector('.chk').checked;
    item.classList.toggle('done', comprado);
    atualizarResumo();
    marcarChip(item.dataset.produto, quantidade, item.dataset.un);
    comStatus(() => post(d.urlUpd, { itemId: Number(item.dataset.id), quantidade, comprado }))
      .then(() => { if (quantidade === 0) removerDaTela(item); })
      .catch(() => { });
  }

  function agendar(item, atraso) {
    clearTimeout(timers.get(item.dataset.id));
    setStatus('saving', 'Salvando…');
    timers.set(item.dataset.id, setTimeout(() => salvarItem(item), atraso));
  }

  function removerDaTela(item) {
    const secao = item.closest('section');
    item.remove();
    if (secao && !secao.querySelector('.item')) secao.remove();
    marcarChip(item.dataset.produto, 0, item.dataset.un);
    mostrarVazio();
    atualizarResumo();
  }

  function mostrarVazio() {
    const grupos = document.getElementById('grupos');
    if (grupos.querySelector('.item') || document.getElementById('vazio')) return;
    grupos.insertAdjacentHTML('beforeend',
      '<div class="empty card" id="vazio"><h2>Lista vazia</h2><p class="muted">Toque nos produtos para incluir, ou copie a última lista.</p></div>');
  }

  root.addEventListener('click', e => {
    const btn = e.target.closest('button[data-act]');
    if (!btn) return;
    const item = btn.closest('.item');

    if (btn.dataset.act === 'remover') {
      comStatus(() => post(d.urlRem, { id: Number(item.dataset.id) }))
        .then(() => removerDaTela(item))
        .catch(() => { });
      return;
    }

    const input = item.querySelector('input[type=number]');
    const passo = parseFloat(item.dataset.passo) || 1;
    let v = num(input.value);
    v = btn.dataset.act === 'mais' ? v + passo : Math.max(0, v - passo);
    input.value = String(Math.round(v * 100) / 100);
    agendar(item, 450);
  });

  root.addEventListener('change', e => {
    const item = e.target.closest('.item');
    if (!item) return;
    if (e.target.classList.contains('chk')) salvarItem(item);
    else if (e.target.matches('input[type=number]')) {
      clearTimeout(timers.get(item.dataset.id));
      salvarItem(item);
    }
  });
  root.addEventListener('focusin', e => {
    if (e.target.matches('.item input[type=number]')) e.target.select();
  });

  // ---------- catálogo (tocar para incluir) ----------
  const catalogo = document.getElementById('catalogoLista');
  const busca = document.getElementById('catBusca');
  const btnNovo = document.getElementById('btnNovo');
  let fila = Promise.resolve();

  function chipDe(id) { return catalogo.querySelector(`.chip[data-id="${id}"]`); }

  function marcarChip(produtoId, qtd, un) {
    const chip = chipDe(produtoId);
    if (!chip) return;
    chip.classList.toggle('on', qtd > 0);
    chip.querySelector('.chip-q').textContent = qtd > 0 ? `${fmt(qtd)} ${un}` : '';
  }

  /** Busca a página de novo e troca só a lista e o catálogo (sem recarregar a tela toda). */
  async function recarregar() {
    const r = await fetch(location.href, { credentials: 'same-origin' });
    if (!r.ok || r.redirected) { location.reload(); return; }
    const doc = new DOMParser().parseFromString(await r.text(), 'text/html');
    const g = doc.getElementById('grupos'), c = doc.getElementById('catalogoLista');
    if (!g || !c) { location.reload(); return; }
    document.getElementById('grupos').innerHTML = g.innerHTML;
    catalogo.innerHTML = c.innerHTML;
    filtrar();
    atualizarResumo();
  }

  function incluir(chip) {
    const produtoId = Number(chip.dataset.id);
    const passo = parseFloat(chip.dataset.passo) || 1;
    const atual = num((chip.querySelector('.chip-q').textContent || '0').split(' ')[0]);
    marcarChip(produtoId, Math.round((atual + passo) * 100) / 100, chip.dataset.un);
    chip.classList.add('pop');
    setTimeout(() => chip.classList.remove('pop'), 250);

    fila = fila.then(() => comStatus(() => post(d.urlAdd, { listaId, produtoId, quantidade: passo }))
      .then(recarregar)
      .catch(() => recarregar().catch(() => { })));
  }

  catalogo.addEventListener('click', e => {
    const chip = e.target.closest('.chip');
    if (chip) incluir(chip);
  });

  function filtrar() {
    const q = (busca.value || '').trim().toLowerCase();
    let total = 0;
    catalogo.querySelectorAll('.cat-grp').forEach(g => {
      let vis = 0;
      g.querySelectorAll('.chip').forEach(c => {
        const ok = !q || c.dataset.nome.includes(q);
        c.hidden = !ok;
        if (ok) vis++;
      });
      g.hidden = vis === 0;
      total += vis;
    });
    const vazio = document.getElementById('catVazio');
    if (catalogo.querySelector('.chip')) {
      vazio.hidden = total > 0;
      vazio.textContent = 'Nenhum produto com esse nome.';
    }
    const existe = [...catalogo.querySelectorAll('.chip')].some(c => c.dataset.nome === q);
    document.getElementById('btnNovoTxt').textContent = q && !existe ? `Criar “${busca.value.trim()}”` : 'Produto novo';
  }

  busca.addEventListener('input', filtrar);
  busca.addEventListener('keydown', e => {
    if (e.key !== 'Enter') return;
    e.preventDefault();
    const vis = [...catalogo.querySelectorAll('.chip:not([hidden])')];
    if (vis.length === 1) { incluir(vis[0]); busca.select(); }
    else if (!vis.length && busca.value.trim()) abrirNovo(busca.value.trim());
  });
  btnNovo.addEventListener('click', () => abrirNovo(busca.value.trim()));

  // no celular, com a lista já montada, o catálogo começa fechado
  const painel = document.getElementById('catalogo');
  if (window.matchMedia('(max-width: 999px)').matches && root.querySelector('.item')) painel.open = false;

  // ---------- produto novo ----------
  const dlg = document.getElementById('dlgNovo');
  const formNovo = document.getElementById('formNovo');

  function abrirNovo(nome) {
    document.getElementById('novoNome').value = nome || '';
    document.getElementById('novoQtd').value = 1;
    dlg.showModal();
    document.getElementById('novoCategoria').focus();
  }

  formNovo.addEventListener('submit', async e => {
    if (e.submitter && e.submitter.value === 'cancel') return;
    e.preventDefault();

    const categoriaId = Number(document.getElementById('novoCategoria').value);
    if (!categoriaId) { toast('Escolha a categoria'); return; }

    try {
      await comStatus(() => post(d.urlNovo, {
        listaId,
        nome: document.getElementById('novoNome').value.trim(),
        categoriaId,
        unidade: Number(document.getElementById('novoUnidade').value),
        quantidade: num(document.getElementById('novoQtd').value) || 1
      }));
      dlg.close();
      busca.value = '';
      await recarregar();
    } catch { /* aviso já mostrado */ }
  });

  // ---------- copiar última lista ----------
  document.getElementById('btnCopiar').addEventListener('click', async () => {
    try {
      const res = await comStatus(() => post(d.urlCopy, { listaId }));
      if (res.adicionados > 0) await recarregar();
      else toast('Não há lista anterior para copiar.');
    } catch { /* aviso já mostrado */ }
  });

  // ---------- compartilhar ----------
  function montarTexto() {
    let out = `*Lista de compras – ${d.bar}* (${d.dataTxt})\n`;
    root.querySelectorAll('section.cat-lista').forEach(secao => {
      const pendentes = [...secao.querySelectorAll('.item')].filter(i => !i.querySelector('.chk').checked);
      if (!pendentes.length) return;
      out += `\n*${secao.dataset.nome}*\n`;
      pendentes.forEach(i => {
        const q = fmt(num(i.querySelector('input[type=number]').value));
        out += `- ${i.dataset.nome}: ${q} ${i.dataset.un}\n`;
      });
    });
    return out.trim();
  }

  document.getElementById('btnTexto').addEventListener('click', async () => {
    const texto = montarTexto();
    try {
      await navigator.clipboard.writeText(texto);
      toast('Texto copiado');
    } catch {
      window.prompt('Copie o texto da lista:', texto);
    }
  });

  // ---------- exportar (PDF / Excel) ----------
  const expPend = document.getElementById('expPend');
  function ajustarLinks() {
    ['expPdf', 'expXls'].forEach(id => {
      const a = document.getElementById(id);
      a.href = a.dataset.base + (expPend.checked ? '' : '&pendentes=true');
    });
  }
  expPend.addEventListener('change', ajustarLinks);
  ajustarLinks();
})();
