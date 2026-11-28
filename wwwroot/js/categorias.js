(() => {
  const shelf = document.getElementById('shelf');
  if (!shelf) return;

  const dlgCat = document.getElementById('dlgCat');
  const formCat = document.getElementById('formCat');
  const catNome = document.getElementById('catNome');
  const dlgEx = document.getElementById('dlgExcluir');

  // ---------- criar / editar: cartão pequeno com o nome ----------
  function abrirCat(tile) {
    const editando = !!tile;
    formCat.action = editando ? formCat.dataset.urlRenomear : formCat.dataset.urlCriar;
    document.getElementById('catId').value = editando ? tile.dataset.id : '';
    document.getElementById('catTitulo').textContent = editando ? 'Editar categoria' : 'Nova categoria';
    document.getElementById('catSub').textContent = editando ? 'Mude o nome. Os produtos continuam nela.' : 'Categorias valem para os dois bares.';
    document.getElementById('catOk').textContent = editando ? 'Salvar' : 'Criar';
    catNome.value = editando ? tile.dataset.nome : '';
    dlgCat.showModal();
    catNome.focus(); catNome.select();
  }

  document.getElementById('novaAbrir').addEventListener('click', () => abrirCat(null));
  document.getElementById('catCancelar').addEventListener('click', () => dlgCat.close());

  // ---------- excluir: avisa se tem produtos, mas deixa excluir mesmo assim ----------
  function abrirExcluir(tile) {
    const total = Number(tile.dataset.total);
    document.getElementById('excluirId').value = tile.dataset.id;
    document.getElementById('excluirTitulo').textContent = `Excluir “${tile.dataset.nome}”?`;
    const temProdutos = total > 0;
    document.getElementById('excluirForcar').value = temProdutos ? 'true' : 'false';
    document.getElementById('excluirIc').hidden = !temProdutos;
    document.getElementById('excluirIr').hidden = !temProdutos;
    document.getElementById('excluirOk').textContent = temProdutos ? 'Excluir mesmo assim' : 'Excluir categoria';
    document.getElementById('excluirTexto').textContent = temProdutos
      ? `Ela tem ${total} ${total === 1 ? 'produto' : 'produtos'} (somando os dois bares). O ideal é mudar ${total === 1 ? 'esse produto' : 'esses produtos'} para outra categoria antes. Se excluir mesmo assim, ${total === 1 ? 'ele será apagado' : 'eles serão apagados'} junto, com todo o histórico de estoque e das listas. Não dá para desfazer.`
      : 'Ela não tem nenhum produto. Essa ação não pode ser desfeita.';
    dlgEx.showModal();
  }

  shelf.addEventListener('click', e => {
    const btn = e.target.closest('[data-act]');
    if (!btn) return;
    const tile = btn.closest('.tile');
    if (btn.dataset.act === 'editar') abrirCat(tile);
    if (btn.dataset.act === 'excluir') abrirExcluir(tile);
  });

  document.getElementById('excluirFechar').addEventListener('click', () => dlgEx.close());
})();
