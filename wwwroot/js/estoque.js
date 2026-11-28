(() => {
  const root = document.getElementById('estoque');
  if (!root) return;

  const { post, setStatus, toast, fmt, num } = window.painel;
  const data = root.dataset.data;
  const urlDefinir = root.dataset.urlDefinir;
  const urlContar = root.dataset.urlContar;

  const timers = new Map();   // debounce por produto+tipo
  const filas = new Map();    // garante que os salvamentos do mesmo campo saiam em ordem
  let emAndamento = 0;
  let ultimoErro = false;

  function marcarEstoque(row, res) {
    const badge = row.querySelector('.stock');
    badge.className = 'stock ' + res.nivel;
    badge.querySelector('.num').textContent = fmt(Math.max(0, res.estoque));
    badge.title = res.estoque < 0 ? tituloNeg(res.estoque, row.dataset.un) : 'Toque para contar o estoque';
    badge.querySelector('.tag').textContent =
      res.estoque < 0 ? `Faltou ${fmt(-res.estoque)}` : res.nivel === 'vazio' ? 'Zerado' : res.nivel === 'baixo' ? 'Baixo' : '';
    row.dataset.estoque = res.estoque;
    row.dataset.nivel = res.nivel;
    contarAlertas();
    aplicarFiltros();
  }

  function tituloNeg(v, un) {
    return `Saiu ${fmt(Math.abs(v))} ${un} a mais do que o sistema tinha. Toque para contar o estoque e acertar.`;
  }

  function contarAlertas() {
    const n = root.querySelectorAll('.prod:not([data-nivel="ok"])').length;
    const c = document.getElementById('contAlerta');
    if (c) c.textContent = n;
  }

  function salvar(row, input, confirmado) {
    if (input.dataset.tipo === '2' && !confirmado && precisaAviso(row, input)) {
      abrirAviso(row, input);
      return Promise.resolve();
    }
    const chave = row.dataset.id + ':' + input.dataset.tipo;
    const quantidade = Math.max(0, num(input.value));
    const anterior = filas.get(chave) || Promise.resolve();

    emAndamento++;
    ultimoErro = false;
    setStatus('saving', 'Salvando…');

    const p = anterior
      .catch(() => { })
      .then(() => post(urlDefinir, {
        produtoId: Number(row.dataset.id),
        data,
        tipo: Number(input.dataset.tipo),
        quantidade
      }))
      .then(res => { input.dataset.ultimo = String(quantidade); marcarEstoque(row, res); })
      .catch(err => {
        ultimoErro = true;
        setStatus('err', (err && err.message) || 'Falha ao salvar');
      })
      .finally(() => {
        emAndamento--;
        if (emAndamento === 0 && !ultimoErro) setStatus('ok', 'Sincronizado');
      });

    filas.set(chave, p);
    return p;
  }

  // valor salvo de cada campo (para saber quanto a venda aumentou)
  root.querySelectorAll('.prod input[type=number]').forEach(i => { i.dataset.ultimo = String(num(i.value)); });

  // ---------- aviso: vendido maior que o estoque ----------
  const dlgAviso = document.getElementById('dlgAviso');
  const avisoQtd = document.getElementById('avisoQtd');
  let avisoCtx = null;

  /** Só avisa ao CRUZAR o zero (estoque ok → faltando). Depois de aceitar, não pergunta de novo a cada +1. */
  function precisaAviso(row, input) {
    const v = Math.max(0, num(input.value));
    const ultimo = num(input.dataset.ultimo || '0');
    if (v <= ultimo) return false;
    const estoque = parseFloat(row.dataset.estoque) || 0;
    return estoque >= 0 && estoque - (v - ultimo) < 0;
  }

  function abrirAviso(row, input) {
    const v = Math.max(0, num(input.value));
    const ultimo = num(input.dataset.ultimo || '0');
    const estoque = Math.max(0, parseFloat(row.dataset.estoque) || 0);
    const falta = Math.round((v - ultimo - estoque) * 100) / 100;
    const un = row.dataset.un;
    avisoCtx = { row, input, resolvido: false };

    document.getElementById('avisoTitulo').textContent = `${row.dataset.nomeExib} está sem estoque suficiente`;
    document.getElementById('avisoTexto').textContent = estoque > 0
      ? `Tem ${fmt(estoque)} ${un} no estoque e você está vendendo ${fmt(v - ultimo)} ${un}. Faltam ${fmt(falta)} ${un}.`
      : `O estoque está zerado e você está vendendo ${fmt(v - ultimo)} ${un}.`;
    document.getElementById('avisoUn').textContent = un;
    avisoQtd.value = String(falta);
    dlgAviso.showModal();
    avisoQtd.select();
  }

  function desfazerVenda(ctx) {
    ctx.input.value = ctx.input.dataset.ultimo || '0';
  }

  dlgAviso.querySelectorAll('[data-d]').forEach(b => b.addEventListener('click', () => {
    const passo = parseFloat(avisoCtx.row.dataset.passo) || 1;
    avisoQtd.value = String(Math.round(Math.max(0, num(avisoQtd.value) + Number(b.dataset.d) * passo) * 100) / 100);
  }));

  document.getElementById('formAviso').addEventListener('submit', e => {
    e.preventDefault();
    const acao = e.submitter ? e.submitter.value : 'cancel';
    const ctx = avisoCtx;
    ctx.resolvido = true;
    dlgAviso.close();

    if (acao === 'cancel') { desfazerVenda(ctx); return; }

    if (acao === 'abastecer') {
      const ab = ctx.row.querySelector('input[data-tipo="1"]');
      const qtd = Math.max(0, num(avisoQtd.value));
      ab.value = String(Math.round((num(ab.value) + qtd) * 100) / 100);
      salvar(ctx.row, ab).then(() => salvar(ctx.row, ctx.input, true));
      toast('Abastecimento lançado');
    } else {
      salvar(ctx.row, ctx.input, true);
    }
  });

  // Esc ou clique fora = cancelar
  dlgAviso.addEventListener('close', () => {
    if (avisoCtx && !avisoCtx.resolvido) { desfazerVenda(avisoCtx); avisoCtx.resolvido = true; }
  });

  function agendar(row, input, atraso) {
    const chave = row.dataset.id + ':' + input.dataset.tipo;
    clearTimeout(timers.get(chave));
    setStatus('saving', 'Salvando…');
    timers.set(chave, setTimeout(() => salvar(row, input), atraso));
  }

  // + e − e botão de contagem
  root.addEventListener('click', e => {
    const btn = e.target.closest('button[data-act]');
    if (!btn) return;
    const row = btn.closest('.prod');

    if (btn.dataset.act === 'contar') {
      abrirContagem(row);
      return;
    }

    const input = btn.parentElement.querySelector('input');
    const passo = parseFloat(row.dataset.passo) || 1;
    let v = num(input.value);
    v = btn.dataset.act === 'mais' ? v + passo : Math.max(0, v - passo);
    input.value = String(Math.round(v * 100) / 100);
    agendar(row, input, 450);
  });

  // digitação direta
  root.addEventListener('input', e => {
    if (e.target.matches('input[type=number]')) agendar(e.target.closest('.prod'), e.target, 700);
  });
  root.addEventListener('change', e => {
    if (e.target.matches('input[type=number]')) {
      const row = e.target.closest('.prod');
      clearTimeout(timers.get(row.dataset.id + ':' + e.target.dataset.tipo));
      salvar(row, e.target);
    }
  });
  root.addEventListener('focusin', e => {
    if (e.target.matches('input[type=number]')) e.target.select();
  });
  root.addEventListener('keydown', e => {
    if (e.key === 'Enter' && e.target.matches('input[type=number]')) e.target.blur();
  });

  // busca + filtro (todos / em alerta)
  const busca = document.getElementById('busca');
  const semResultado = document.getElementById('semResultado');
  let filtro = 'todos';

  function aplicarFiltros() {
    const q = busca ? busca.value.trim().toLowerCase() : '';
    let total = 0;
    root.querySelectorAll('details.grp').forEach(grp => {
      let visiveis = 0;
      grp.querySelectorAll('.prod').forEach(r => {
        const ok = (!q || r.dataset.nome.includes(q)) && (filtro === 'todos' || r.dataset.nivel !== 'ok');
        r.hidden = !ok;
        if (ok) visiveis++;
      });
      grp.hidden = visiveis === 0;
      if ((q || filtro !== 'todos') && visiveis) grp.open = true;
      total += visiveis;
    });
    if (semResultado) semResultado.hidden = total > 0;
  }

  if (busca) busca.addEventListener('input', aplicarFiltros);
  document.querySelectorAll('[data-filtro]').forEach(b => b.addEventListener('click', () => {
    filtro = b.dataset.filtro;
    document.querySelectorAll('[data-filtro]').forEach(x => x.classList.toggle('on', x === b));
    aplicarFiltros();
  }));

  // contagem de estoque
  const dlg = document.getElementById('dlgContar');
  const formContar = document.getElementById('formContar');
  const campo = document.getElementById('contarValor');
  let linhaAtual = null;

  function abrirContagem(row) {
    linhaAtual = row;
    document.getElementById('contarTitulo').textContent = row.dataset.nomeExib;
    document.getElementById('contarUn').textContent = row.dataset.un;
    const est = parseFloat(row.dataset.estoque) || 0;
    const aviso = document.getElementById('contarAviso');
    aviso.hidden = est >= 0;
    if (est < 0) aviso.textContent = `Foram vendidos ${fmt(-est)} ${row.dataset.un} a mais do que o sistema tinha. Conte o que tem de verdade e salve para acertar.`;
    campo.value = Math.max(0, est);
    dlg.showModal();
    campo.select();
  }

  dlg.querySelectorAll('[data-d]').forEach(b => b.addEventListener('click', () => {
    const passo = parseFloat(linhaAtual.dataset.passo) || 1;
    const v = Math.max(0, num(campo.value) + Number(b.dataset.d) * passo);
    campo.value = String(Math.round(v * 100) / 100);
  }));

  formContar.addEventListener('submit', async e => {
    if (e.submitter && e.submitter.value === 'cancel') return; // fecha sozinho
    e.preventDefault();
    const row = linhaAtual;
    setStatus('saving', 'Salvando…');
    try {
      const res = await post(urlContar, { produtoId: Number(row.dataset.id), quantidade: Math.max(0, num(campo.value)) });
      marcarEstoque(row, res);
      setStatus('ok', 'Sincronizado');
      toast('Contagem salva');
      dlg.close();
    } catch (err) {
      setStatus('err', (err && err.message) || 'Falha ao salvar');
    }
  });
})();
