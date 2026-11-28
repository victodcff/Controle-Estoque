using Microsoft.EntityFrameworkCore;
using PainelBotecos.Data;
using PainelBotecos.Models;

namespace PainelBotecos.Services;

public static class EstoqueCalc
{
    /// <summary>
    /// ok    = sem alerta
    /// baixo = no mínimo ou abaixo (só quando o produto tem mínimo definido)
    /// vazio = zerado (com mínimo definido) ou negativo (vendeu mais do que estava registrado)
    /// </summary>
    public static string Nivel(decimal saldo, decimal minimo)
    {
        if (saldo < 0) return "vazio";
        if (minimo <= 0) return "ok";
        if (saldo <= 0) return "vazio";
        return saldo <= minimo ? "baixo" : "ok";
    }

    /// <summary>Estoque atual = entradas + ajustes − saídas, de todos os produtos do bar.</summary>
    public static Task<Dictionary<int, decimal>> SaldosAsync(AppDbContext db, int restauranteId) =>
        db.Movimentos.AsNoTracking()
            .Where(m => m.Produto!.RestauranteId == restauranteId)
            .GroupBy(m => m.ProdutoId)
            .Select(g => new
            {
                Id = g.Key,
                Saldo = g.Sum(m => m.Tipo == TipoMovimento.Saida ? -m.Quantidade : m.Quantidade)
            })
            .ToDictionaryAsync(x => x.Id, x => x.Saldo);

    public static async Task<decimal> SaldoAsync(AppDbContext db, int produtoId) =>
        await db.Movimentos.Where(m => m.ProdutoId == produtoId)
            .SumAsync(m => m.Tipo == TipoMovimento.Saida ? -m.Quantidade : m.Quantidade);
}
