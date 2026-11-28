using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PainelBotecos.Data;
using PainelBotecos.Models;
using PainelBotecos.Services;
using PainelBotecos.ViewModels;

namespace PainelBotecos.Controllers;

[Authorize]
public class ResumoController : BaseController
{
    public ResumoController(AppDbContext db) : base(db) { }

    public async Task<IActionResult> Index(DateOnly? data)
    {
        var dia = data ?? Hoje;
        var inicio = dia.AddDays(-(((int)dia.DayOfWeek + 6) % 7));
        var fim = inicio.AddDays(6);

        var produtos = await Db.Produtos.AsNoTracking().Include(p => p.Categoria)
            .Where(p => p.RestauranteId == RestauranteId && p.Ativo)
            .OrderBy(p => p.Categoria!.Ordem).ThenBy(p => p.Categoria!.Nome).ThenBy(p => p.Nome)
            .ToListAsync();

        var soma = await Db.Movimentos.AsNoTracking()
            .Where(m => m.Produto!.RestauranteId == RestauranteId && m.Data >= inicio && m.Data <= fim
                        && m.Tipo != TipoMovimento.Ajuste)
            .GroupBy(m => new { m.ProdutoId, m.Tipo })
            .Select(g => new { g.Key.ProdutoId, g.Key.Tipo, Total = g.Sum(m => m.Quantidade) })
            .ToListAsync();

        var saldos = await EstoqueCalc.SaldosAsync(Db, RestauranteId);

        decimal Soma(int id, TipoMovimento t) =>
            soma.Where(s => s.ProdutoId == id && s.Tipo == t).Sum(s => s.Total);

        var linhas = produtos.Select(p => new
        {
            Categoria = p.Categoria!.Nome,
            Linha = new LinhaResumoVM
            {
                Nome = p.Nome,
                Unidade = Fmt.Un(p.Unidade),
                Entradas = Soma(p.Id, TipoMovimento.Entrada),
                Saidas = Soma(p.Id, TipoMovimento.Saida),
                Estoque = saldos.GetValueOrDefault(p.Id),
                Minimo = p.EstoqueMinimo
            }
        }).ToList();

        var vm = new ResumoVM
        {
            Inicio = inicio,
            Fim = fim,
            TotalEntradas = linhas.Sum(l => l.Linha.Entradas),
            TotalSaidas = linhas.Sum(l => l.Linha.Saidas),
            AbaixoMinimo = linhas.Count(l => l.Linha.Nivel != "ok"),
            Grupos = linhas.GroupBy(l => l.Categoria)
                .Select(g => new GrupoResumoVM { Categoria = g.Key, Linhas = g.Select(x => x.Linha).ToList() })
                .ToList(),
            TopVendidos = linhas.Select(l => l.Linha).Where(l => l.Saidas > 0)
                .OrderByDescending(l => l.Saidas).Take(5).ToList()
        };
        return View(vm);
    }

    public async Task<IActionResult> Historico()
    {
        var itens = await Db.Movimentos.AsNoTracking().Include(m => m.Produto)
            .Where(m => m.Produto!.RestauranteId == RestauranteId)
            .OrderByDescending(m => m.CriadoEm)
            .Take(150)
            .ToListAsync();

        var vm = itens.Select(m => new HistoricoItemVM
        {
            CriadoEm = m.CriadoEm,
            Data = m.Data,
            Usuario = m.UsuarioNome ?? "",
            Produto = m.Produto!.Nome,
            Unidade = Fmt.Un(m.Produto.Unidade),
            Tipo = m.Tipo,
            Quantidade = m.Quantidade
        }).ToList();

        return View(vm);
    }
}
