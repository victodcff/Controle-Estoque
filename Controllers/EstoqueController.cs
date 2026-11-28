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
public class EstoqueController : BaseController
{
    public EstoqueController(AppDbContext db) : base(db) { }

    public async Task<IActionResult> Index(DateOnly? data)
    {
        var dia = data ?? Hoje;
        var inicioSemana = dia.AddDays(-(((int)dia.DayOfWeek + 6) % 7)); // semana começa na segunda
        var dias = Enumerable.Range(0, 7).Select(i => inicioSemana.AddDays(i)).ToList();

        var produtos = await Db.Produtos.AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.RestauranteId == RestauranteId && p.Ativo)
            .OrderBy(p => p.Categoria!.Ordem).ThenBy(p => p.Categoria!.Nome).ThenBy(p => p.Nome)
            .ToListAsync();

        var movDia = await Db.Movimentos.AsNoTracking()
            .Where(m => m.Produto!.RestauranteId == RestauranteId && m.Data == dia && m.Tipo != TipoMovimento.Ajuste)
            .ToListAsync();

        var saldos = await EstoqueCalc.SaldosAsync(Db, RestauranteId);

        var linhas = produtos.Select(p => new LinhaEstoqueVM
        {
            Id = p.Id,
            Nome = p.Nome,
            Categoria = p.Categoria!.Nome,
            Unidade = Fmt.Un(p.Unidade),
            Passo = Fmt.Passo(p.Unidade),
            Entrada = movDia.Where(m => m.ProdutoId == p.Id && m.Tipo == TipoMovimento.Entrada).Sum(m => m.Quantidade),
            Saida = movDia.Where(m => m.ProdutoId == p.Id && m.Tipo == TipoMovimento.Saida).Sum(m => m.Quantidade),
            Estoque = saldos.GetValueOrDefault(p.Id),
            Minimo = p.EstoqueMinimo
        }).ToList();

        var vm = new EstoqueVM
        {
            Data = dia,
            Hoje = Hoje,
            Dias = dias,
            Grupos = linhas.GroupBy(l => l.Categoria)
                .Select(g => new GrupoEstoqueVM { Categoria = g.Key, Linhas = g.ToList() })
                .ToList()
        };
        return View(vm);
    }

    /// <summary>Define o total do dia (abastecimento ou venda) de um produto. Zero remove o lançamento.</summary>
    [HttpPost]
    public async Task<IActionResult> Definir([FromBody] DefinirReq req)
    {
        var tipo = (TipoMovimento)req.Tipo;
        if (tipo != TipoMovimento.Entrada && tipo != TipoMovimento.Saida)
            return BadRequest(new { erro = "Tipo inválido" });
        if (req.Quantidade < 0 || req.Quantidade > 1_000_000)
            return BadRequest(new { erro = "Quantidade inválida" });

        var produto = await Db.Produtos.FirstOrDefaultAsync(p => p.Id == req.ProdutoId && p.RestauranteId == RestauranteId);
        if (produto == null) return NotFound(new { erro = "Produto não encontrado" });

        var mov = await Db.Movimentos.FirstOrDefaultAsync(m =>
            m.ProdutoId == produto.Id && m.Data == req.Data && m.Tipo == tipo);

        if (req.Quantidade == 0)
        {
            if (mov != null) Db.Movimentos.Remove(mov);
        }
        else if (mov == null)
        {
            Db.Movimentos.Add(new MovimentoEstoque
            {
                ProdutoId = produto.Id,
                Data = req.Data,
                Tipo = tipo,
                Quantidade = req.Quantidade,
                UsuarioId = UsuarioId,
                UsuarioNome = NomeUsuario
            });
        }
        else
        {
            mov.Quantidade = req.Quantidade;
            mov.UsuarioId = UsuarioId;
            mov.UsuarioNome = NomeUsuario;
            mov.CriadoEm = DateTime.UtcNow;
        }

        await Db.SaveChangesAsync();
        return Json(await EstadoAsync(produto));
    }

    /// <summary>Contagem física: o usuário informa quanto tem agora e o sistema grava o ajuste.</summary>
    [HttpPost]
    public async Task<IActionResult> Contar([FromBody] ContarReq req)
    {
        if (req.Quantidade < 0 || req.Quantidade > 1_000_000)
            return BadRequest(new { erro = "Quantidade inválida" });

        var produto = await Db.Produtos.FirstOrDefaultAsync(p => p.Id == req.ProdutoId && p.RestauranteId == RestauranteId);
        if (produto == null) return NotFound(new { erro = "Produto não encontrado" });

        var saldo = await EstoqueCalc.SaldoAsync(Db, produto.Id);
        var diferenca = req.Quantidade - saldo;

        if (diferenca != 0)
        {
            Db.Movimentos.Add(new MovimentoEstoque
            {
                ProdutoId = produto.Id,
                Data = Hoje,
                Tipo = TipoMovimento.Ajuste,
                Quantidade = diferenca,
                UsuarioId = UsuarioId,
                UsuarioNome = NomeUsuario
            });
            await Db.SaveChangesAsync();
        }

        return Json(await EstadoAsync(produto));
    }

    private async Task<object> EstadoAsync(Produto p)
    {
        var saldo = await EstoqueCalc.SaldoAsync(Db, p.Id);
        return new { estoque = saldo, nivel = EstoqueCalc.Nivel(saldo, p.EstoqueMinimo) };
    }
}
