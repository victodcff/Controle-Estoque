using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PainelBotecos.Data;
using PainelBotecos.Models;
using PainelBotecos.ViewModels;

namespace PainelBotecos.Controllers;

/// <summary>Categorias (valem para os dois bares). Qualquer usuário logado acessa.</summary>
[Authorize]
public class CategoriasController : BaseController
{
    public CategoriasController(AppDbContext db) : base(db) { }

    public async Task<IActionResult> Index()
    {
        var contagem = await Db.Produtos.AsNoTracking()
            .Where(p => p.RestauranteId == RestauranteId)
            .GroupBy(p => p.CategoriaId)
            .Select(g => new { Id = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.Id, x => x.Total);

        var totais = await Db.Produtos.AsNoTracking()
            .GroupBy(p => p.CategoriaId)
            .Select(g => new { Id = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.Id, x => x.Total);

        var cats = await Db.Categorias.AsNoTracking().OrderBy(c => c.Ordem).ThenBy(c => c.Nome).ToListAsync();

        return View(cats.Select(c => new CategoriaLinhaVM
        {
            Id = c.Id,
            Nome = c.Nome,
            Produtos = contagem.GetValueOrDefault(c.Id),
            ProdutosTotal = totais.GetValueOrDefault(c.Id)
        }).ToList());
    }

    [HttpPost]
    public async Task<IActionResult> Criar(string nome)
    {
        nome = (nome ?? "").Trim();

        if (nome.Length < 2) TempData["erro"] = "Informe o nome da categoria.";
        else if (await Db.Categorias.AnyAsync(c => c.Nome.ToLower() == nome.ToLower())) TempData["erro"] = "Essa categoria já existe.";
        else
        {
            var maior = await Db.Categorias.MaxAsync(c => (int?)c.Ordem) ?? 0;
            Db.Categorias.Add(new Categoria { Nome = nome, Ordem = maior + 1 });
            await Db.SaveChangesAsync();
            TempData["ok"] = "Categoria criada.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Renomear(int id, string nome)
    {
        if (Restrito) return Forbid();
        nome = (nome ?? "").Trim();
        var c = await Db.Categorias.FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return NotFound();

        if (nome.Length < 2) TempData["erro"] = "Informe o nome da categoria.";
        else if (await Db.Categorias.AnyAsync(x => x.Id != id && x.Nome.ToLower() == nome.ToLower())) TempData["erro"] = "Essa categoria já existe.";
        else
        {
            c.Nome = nome;
            await Db.SaveChangesAsync();
            TempData["ok"] = "Categoria atualizada.";
        }
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Sem produtos: exclui. Com produtos: só exclui com forcar=true e apaga também os produtos da categoria
    /// (com os lançamentos de estoque e os itens de lista deles).
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Excluir(int id, bool forcar = false)
    {
        if (Restrito) return Forbid();
        var c = await Db.Categorias.FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return NotFound();

        var ids = await Db.Produtos.Where(p => p.CategoriaId == id).Select(p => p.Id).ToListAsync();
        if (ids.Count > 0 && !forcar)
        {
            TempData["erro"] = $"“{c.Nome}” tem {ids.Count} produto(s). Mude-os de categoria ou use “Excluir mesmo assim”.";
            return RedirectToAction(nameof(Index));
        }

        if (ids.Count > 0)
        {
            await Db.Movimentos.Where(m => ids.Contains(m.ProdutoId)).ExecuteDeleteAsync();
            await Db.ItensLista.Where(i => ids.Contains(i.ProdutoId)).ExecuteDeleteAsync();
            await Db.Produtos.Where(p => ids.Contains(p.Id)).ExecuteDeleteAsync();
        }

        Db.Categorias.Remove(c);
        await Db.SaveChangesAsync();
        TempData["ok"] = ids.Count > 0
            ? $"Categoria excluída junto com {ids.Count} produto(s)."
            : "Categoria excluída.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>direcao: -1 sobe, 1 desce.</summary>
    [HttpPost]
    public async Task<IActionResult> Mover(int id, int direcao)
    {
        if (Restrito) return Forbid();
        var lista = await Db.Categorias.OrderBy(c => c.Ordem).ThenBy(c => c.Nome).ToListAsync();
        for (var i = 0; i < lista.Count; i++) lista[i].Ordem = i + 1;

        var pos = lista.FindIndex(c => c.Id == id);
        var alvo = direcao < 0 ? pos - 1 : pos + 1;

        if (pos >= 0 && alvo >= 0 && alvo < lista.Count)
            (lista[pos].Ordem, lista[alvo].Ordem) = (lista[alvo].Ordem, lista[pos].Ordem);

        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
