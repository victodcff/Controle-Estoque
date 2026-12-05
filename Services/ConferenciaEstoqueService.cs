using Microsoft.EntityFrameworkCore;
using PainelBotecos.Data;
using PainelBotecos.Models;
using PainelBotecos.Relatorios;

namespace PainelBotecos.Services;

public class ConferenciaEstoqueService
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;
    public ConferenciaEstoqueService(AppDbContext db, IWebHostEnvironment env) { _db = db; _env = env; }

    public async Task<ConferenciaEstoque> MontarAsync(int restauranteId, DateOnly data, string geradoPor, DateOnly? fim = null)
    {
        var ate = fim ?? data;
        var bar = await _db.Restaurantes.AsNoTracking().FirstAsync(r => r.Id == restauranteId);

        var produtos = await _db.Produtos.AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.RestauranteId == restauranteId && p.Ativo)
            .OrderBy(p => p.Categoria!.Ordem).ThenBy(p => p.Categoria!.Nome).ThenBy(p => p.Nome)
            .ToListAsync();

        var movs = await _db.Movimentos.AsNoTracking()
            .Where(m => m.Produto!.RestauranteId == restauranteId && m.Data <= ate)
            .ToListAsync();
        var porProduto = movs.ToLookup(m => m.ProdutoId);

        static decimal Soma(IEnumerable<MovimentoEstoque> ms, TipoMovimento t) => ms.Where(m => m.Tipo == t).Sum(m => m.Quantidade);

        var linhas = produtos.Select(p =>
        {
            var todos = porProduto[p.Id].ToList();
            var dia = todos.Where(m => m.Data >= data && m.Data <= ate).ToList();

            var entrada = Soma(dia, TipoMovimento.Entrada);
            var saida = Soma(dia, TipoMovimento.Saida);
            var sobra = Soma(todos, TipoMovimento.Entrada) + Soma(todos, TipoMovimento.Ajuste) - Soma(todos, TipoMovimento.Saida);

            return new
            {
                Categoria = p.Categoria!.Nome,
                Linha = new ConferenciaLinha
                {
                    Produto = p.Nome,
                    Unidade = Fmt.Un(p.Unidade),
                    Inicial = sobra - entrada + saida,
                    Entrada = entrada,
                    Saida = saida,
                    Sobra = sobra,
                    Minimo = p.EstoqueMinimo
                }
            };
        }).ToList();

        byte[]? logo = null;
        var arquivo = Path.Combine(_env.WebRootPath ?? "", "img", "bares", $"{Fmt.Slug(bar.Nome)}.png");
        if (File.Exists(arquivo)) logo = await File.ReadAllBytesAsync(arquivo);

        return new ConferenciaEstoque
        {
            BarNome = bar.Nome,
            Cor = string.IsNullOrWhiteSpace(bar.Cor) ? "#eca71c" : bar.Cor,
            Logo = logo,
            Data = data,
            Fim = fim,
            GeradoPor = geradoPor,
            Grupos = linhas.GroupBy(x => x.Categoria)
                .Select(g => new ConferenciaGrupo { Categoria = g.Key, Linhas = g.Select(x => x.Linha).ToList() })
                .ToList(),
            MaisVendidos = fim == null ? new() : linhas
                .Where(x => x.Linha.Saida > 0)
                .OrderByDescending(x => x.Linha.Saida)
                .Take(5)
                .Select(x => new ConferenciaTop { Produto = x.Linha.Produto, Unidade = x.Linha.Unidade, Quantidade = x.Linha.Saida })
                .ToList()
        };
    }
}
