using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PainelBotecos.Data;
using PainelBotecos.Models;
using PainelBotecos.Services;
using PainelBotecos.ViewModels;

namespace PainelBotecos.Controllers;

/// <summary>Cadastro de produtos do bar selecionado. Só o Admin acessa.</summary>
[Authorize]
public class ProdutosController : BaseController
{
    public ProdutosController(AppDbContext db) : base(db) { }

    public async Task<IActionResult> Index()
    {
        var produtos = await Db.Produtos.AsNoTracking().Include(p => p.Categoria)
            .Where(p => p.RestauranteId == RestauranteId)
            .OrderBy(p => p.Categoria!.Ordem).ThenBy(p => p.Categoria!.Nome).ThenBy(p => p.Nome)
            .ToListAsync();

        var vm = new ProdutosVM
        {
            Categorias = await Db.Categorias.AsNoTracking().OrderBy(c => c.Ordem).ThenBy(c => c.Nome).ToListAsync(),
            Produtos = produtos.Select(p => new ProdutoLinhaVM
            {
                Id = p.Id,
                Nome = p.Nome,
                Categoria = p.Categoria!.Nome,
                Unidade = Fmt.Un(p.Unidade),
                Ativo = p.Ativo
            }).ToList()
        };
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Criar()
    {
        await CarregarCategorias();
        return View("Form", new ProdutoForm());
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var p = await Db.Produtos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && x.RestauranteId == RestauranteId);
        if (p == null) return NotFound();

        await CarregarCategorias();
        return View("Form", new ProdutoForm
        {
            Id = p.Id,
            Nome = p.Nome,
            CategoriaId = p.CategoriaId,
            Unidade = p.Unidade,
            EstoqueMinimo = p.EstoqueMinimo,
            EstoqueIdeal = p.EstoqueIdeal,
            Ativo = p.Ativo
        });
    }

    [HttpPost]
    public async Task<IActionResult> Salvar(ProdutoForm f)
    {
        f.Nome = (f.Nome ?? "").Trim();
        f.NovaCategoria = (f.NovaCategoria ?? "").Trim();

        if (f.NovaCategoria.Length == 0 && f.CategoriaId <= 0)
            ModelState.AddModelError(nameof(f.CategoriaId), "Escolha uma categoria ou crie uma nova.");

        if (f.NovaCategoria.Length is > 0 and < 2)
            ModelState.AddModelError(nameof(f.NovaCategoria), "O nome da categoria é muito curto.");

        if (f.Nome.Length > 0 &&
            await Db.Produtos.AnyAsync(p => p.RestauranteId == RestauranteId && p.Id != f.Id && p.Nome.ToLower() == f.Nome.ToLower()))
            ModelState.AddModelError(nameof(f.Nome), "Já existe um produto com esse nome neste bar.");

        if (!ModelState.IsValid)
        {
            await CarregarCategorias();
            return View("Form", f);
        }

        var categoriaId = f.CategoriaId;
        if (f.NovaCategoria.Length > 0)
        {
            var existente = await Db.Categorias.FirstOrDefaultAsync(c => c.Nome.ToLower() == f.NovaCategoria.ToLower());
            if (existente == null)
            {
                var maior = await Db.Categorias.MaxAsync(c => (int?)c.Ordem) ?? 0;
                existente = new Categoria { Nome = f.NovaCategoria, Ordem = maior + 1 };
                Db.Categorias.Add(existente);
                await Db.SaveChangesAsync();
            }
            categoriaId = existente.Id;
        }
        else if (!await Db.Categorias.AnyAsync(c => c.Id == categoriaId))
        {
            ModelState.AddModelError(nameof(f.CategoriaId), "Categoria inválida.");
            await CarregarCategorias();
            return View("Form", f);
        }

        Produto? p;
        if (f.Id == 0)
        {
            p = new Produto { RestauranteId = RestauranteId };
            Db.Produtos.Add(p);
        }
        else
        {
            p = await Db.Produtos.FirstOrDefaultAsync(x => x.Id == f.Id && x.RestauranteId == RestauranteId);
            if (p == null) return NotFound();
        }

        p.Nome = f.Nome;
        p.CategoriaId = categoriaId;
        p.Unidade = f.Unidade;
        p.EstoqueMinimo = f.EstoqueMinimo;
        p.EstoqueIdeal = f.EstoqueIdeal;
        p.Ativo = f.Id == 0 || f.Ativo;

        await Db.SaveChangesAsync();
        TempData["ok"] = "Produto salvo.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarCategorias()
    {
        var cats = await Db.Categorias.AsNoTracking().OrderBy(c => c.Ordem).ThenBy(c => c.Nome).ToListAsync();
        ViewBag.Categorias = new SelectList(cats, "Id", "Nome");
    }
}
