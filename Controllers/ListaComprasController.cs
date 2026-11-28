using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PainelBotecos.Data;
using PainelBotecos.Models;
using PainelBotecos.Requests;
using PainelBotecos.Services;
using PainelBotecos.ViewModels;

namespace PainelBotecos.Controllers;

[Authorize]
public class ListaComprasController : BaseController
{
    public ListaComprasController(AppDbContext db) : base(db) { }

    public async Task<IActionResult> Index(DateOnly? data)
    {
        var dia = data ?? Hoje;

        var lista = await Db.ListasCompra.FirstOrDefaultAsync(l => l.RestauranteId == RestauranteId && l.Data == dia);
        if (lista == null)
        {
            lista = new ListaCompra { RestauranteId = RestauranteId, Data = dia, UsuarioId = UsuarioId };
            Db.ListasCompra.Add(lista);
            await Db.SaveChangesAsync();
        }

        var itens = await Db.ItensLista.AsNoTracking()
            .Include(i => i.Produto).ThenInclude(p => p!.Categoria)
            .Where(i => i.ListaCompraId == lista.Id)
            .ToListAsync();

        var grupos = itens
            .OrderBy(i => i.Produto!.Categoria!.Ordem).ThenBy(i => i.Produto!.Nome)
            .GroupBy(i => i.Produto!.Categoria!.Nome)
            .Select(g => new GrupoListaVM
            {
                Categoria = g.Key,
                Itens = g.Select(i => new ItemListaVM
                {
                    ItemId = i.Id,
                    ProdutoId = i.ProdutoId,
                    Nome = i.Produto!.Nome,
                    Unidade = Fmt.Un(i.Produto.Unidade),
                    Passo = Fmt.Passo(i.Produto.Unidade),
                    Quantidade = i.Quantidade,
                    Comprado = i.Comprado
                }).ToList()
            }).ToList();

        var produtos = await Db.Produtos.AsNoTracking().Include(p => p.Categoria)
            .Where(p => p.RestauranteId == RestauranteId && p.Ativo)
            .OrderBy(p => p.Categoria!.Ordem).ThenBy(p => p.Categoria!.Nome).ThenBy(p => p.Nome)
            .ToListAsync();

        var naLista = itens.GroupBy(i => i.ProdutoId).ToDictionary(g => g.Key, g => g.Sum(i => i.Quantidade));

        var vm = new ListaVM
        {
            ListaId = lista.Id,
            BarNome = RestauranteAtual.Nome,
            Data = dia,
            Hoje = Hoje,
            Grupos = grupos,
            Produtos = produtos.Select(p => new ProdutoOpcaoVM
            {
                Id = p.Id,
                Nome = p.Nome,
                Categoria = p.Categoria!.Nome,
                Unidade = Fmt.Un(p.Unidade),
                Passo = Fmt.Passo(p.Unidade),
                NaLista = naLista.GetValueOrDefault(p.Id)
            }).ToList(),
            Categorias = await Db.Categorias.AsNoTracking().OrderBy(c => c.Ordem).ThenBy(c => c.Nome).ToListAsync()
        };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> AdicionarItem([FromBody] AddItemReq req)
    {
        if (req.Quantidade <= 0 || req.Quantidade > 1_000_000) return BadRequest(new { erro = "Quantidade inválida" });

        var lista = await ListaDoBar(req.ListaId);
        if (lista == null) return NotFound(new { erro = "Lista não encontrada" });

        var produto = await Db.Produtos.FirstOrDefaultAsync(p => p.Id == req.ProdutoId && p.RestauranteId == RestauranteId);
        if (produto == null) return NotFound(new { erro = "Produto não encontrado" });

        await AdicionarOuSomar(lista.Id, produto.Id, req.Quantidade);
        await Db.SaveChangesAsync();
        return Json(new { ok = true });
    }

    [HttpPost]
    public async Task<IActionResult> AtualizarItem([FromBody] UpdItemReq req)
    {
        if (req.Quantidade < 0 || req.Quantidade > 1_000_000) return BadRequest(new { erro = "Quantidade inválida" });

        var item = await ItemDoBar(req.ItemId);
        if (item == null) return NotFound(new { erro = "Item não encontrado" });

        if (req.Quantidade == 0) Db.ItensLista.Remove(item);
        else
        {
            item.Quantidade = req.Quantidade;
            item.Comprado = req.Comprado;
        }

        await Db.SaveChangesAsync();
        return Json(new { ok = true });
    }

    [HttpPost]
    public async Task<IActionResult> RemoverItem([FromBody] IdReq req)
    {
        var item = await ItemDoBar(req.Id);
        if (item == null) return NotFound(new { erro = "Item não encontrado" });

        Db.ItensLista.Remove(item);
        await Db.SaveChangesAsync();
        return Json(new { ok = true });
    }

    /// <summary>Copia os itens da última lista anterior que tinha itens.</summary>
    [HttpPost]
    public async Task<IActionResult> CopiarUltima([FromBody] ListaReq req)
    {
        var lista = await ListaDoBar(req.ListaId);
        if (lista == null) return NotFound(new { erro = "Lista não encontrada" });

        var anterior = await Db.ListasCompra.Include(l => l.Itens)
            .Where(l => l.RestauranteId == RestauranteId && l.Data < lista.Data && l.Itens.Any())
            .OrderByDescending(l => l.Data)
            .FirstOrDefaultAsync();

        if (anterior == null) return Json(new { adicionados = 0 });

        var existentes = await Db.ItensLista.Where(i => i.ListaCompraId == lista.Id)
            .Select(i => i.ProdutoId).ToListAsync();

        var adicionados = 0;
        foreach (var i in anterior.Itens.Where(i => !existentes.Contains(i.ProdutoId)))
        {
            Db.ItensLista.Add(new ItemLista { ListaCompraId = lista.Id, ProdutoId = i.ProdutoId, Quantidade = i.Quantidade });
            adicionados++;
        }

        await Db.SaveChangesAsync();
        return Json(new { adicionados });
    }

    /// <summary>Cadastra um produto novo na hora, sem sair da lista, e já coloca na lista.</summary>
    [HttpPost]
    public async Task<IActionResult> NovoProduto([FromBody] NovoProdutoReq req)
    {
        var nome = (req.Nome ?? "").Trim();
        if (nome.Length < 2 || nome.Length > 120) return BadRequest(new { erro = "Informe o nome do produto" });
        if (req.Quantidade <= 0 || req.Quantidade > 1_000_000) return BadRequest(new { erro = "Quantidade inválida" });
        if (!Enum.IsDefined(typeof(UnidadeMedida), req.Unidade)) return BadRequest(new { erro = "Unidade inválida" });

        var lista = await ListaDoBar(req.ListaId);
        if (lista == null) return NotFound(new { erro = "Lista não encontrada" });

        if (!await Db.Categorias.AnyAsync(c => c.Id == req.CategoriaId))
            return BadRequest(new { erro = "Escolha a categoria" });

        var produto = await Db.Produtos.FirstOrDefaultAsync(p =>
            p.RestauranteId == RestauranteId && p.Nome.ToLower() == nome.ToLower());

        if (produto == null)
        {
            produto = new Produto
            {
                RestauranteId = RestauranteId,
                CategoriaId = req.CategoriaId,
                Nome = nome,
                Unidade = (UnidadeMedida)req.Unidade
            };
            Db.Produtos.Add(produto);
            await Db.SaveChangesAsync();
        }
        else if (!produto.Ativo)
        {
            produto.Ativo = true;
        }

        await AdicionarOuSomar(lista.Id, produto.Id, req.Quantidade);
        await Db.SaveChangesAsync();
        return Json(new { ok = true });
    }

    // ---------- helpers ----------

    private Task<ListaCompra?> ListaDoBar(int id) =>
        Db.ListasCompra.FirstOrDefaultAsync(l => l.Id == id && l.RestauranteId == RestauranteId);

    private Task<ItemLista?> ItemDoBar(int id) =>
        Db.ItensLista.Include(i => i.ListaCompra)
            .FirstOrDefaultAsync(i => i.Id == id && i.ListaCompra!.RestauranteId == RestauranteId);

    private async Task AdicionarOuSomar(int listaId, int produtoId, decimal quantidade)
    {
        var existente = await Db.ItensLista.FirstOrDefaultAsync(i => i.ListaCompraId == listaId && i.ProdutoId == produtoId);
        if (existente != null)
        {
            existente.Quantidade += quantidade;
            existente.Comprado = false;
        }
        else
        {
            Db.ItensLista.Add(new ItemLista { ListaCompraId = listaId, ProdutoId = produtoId, Quantidade = quantidade });
        }
    }
}
