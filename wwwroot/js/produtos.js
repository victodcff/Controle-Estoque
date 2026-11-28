(() => {
  const tbl = document.getElementById('tblProdutos');
  if (!tbl) return;
  const busca = document.getElementById('buscaProd');
  const cat = document.getElementById('filtroCat');
  const inativos = document.getElementById('mostrarInativos');
  const vazio = document.getElementById('semProdutos');

  function filtrar() {
    const q = busca.value.trim().toLowerCase();
    let n = 0;
    tbl.querySelectorAll('tbody tr').forEach(tr => {
      const ok = (!q || tr.dataset.nome.includes(q))
        && (!cat.value || tr.dataset.cat === cat.value)
        && (inativos.checked || tr.dataset.ativo === '1');
      tr.hidden = !ok;
      if (ok) n++;
    });
    vazio.hidden = n > 0;
  }
  [busca, cat, inativos].forEach(el => el.addEventListener('input', filtrar));
  filtrar();
})();
