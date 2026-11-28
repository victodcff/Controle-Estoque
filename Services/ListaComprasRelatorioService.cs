using Microsoft.EntityFrameworkCore;
using PainelBotecos.Data;
using PainelBotecos.Relatorios;

namespace PainelBotecos.Services;

/// <summary>Monta os dados do relatório da lista de compras (sem criar lista nova).</summary>
public class ListaComprasRelatorioService
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;
    public ListaComprasRelatorioService(AppDbContext db, IWebHostEnvironment env) { _db = db; _env = env; }

    public async Task<ListaComprasRelatorio> MontarAsync(int restauranteId, DateOnly data, bool somentePendentes, string geradoPor)
    {
        var bar = await _db.Restaurantes.AsNoTracking().FirstAsync(r => r.Id == restauranteId);

        var itens = await _db.ItensLista.AsNoTracking()
            .Include(i => i.Produto).ThenInclude(p => p!.Categoria)
            .Where(i => i.ListaCompra!.RestauranteId == restauranteId && i.ListaCompra.Data == data)
            .ToListAsync();

        if (somentePendentes) itens = itens.Where(i => !i.Comprado).ToList();

        byte[]? logo = null;
        var arquivo = Path.Combine(_env.WebRootPath ?? "", "img", "bares", $"{Fmt.Slug(bar.Nome)}.png");
        if (File.Exists(arquivo)) logo = await File.ReadAllBytesAsync(arquivo);

        return new ListaComprasRelatorio
        {
            BarNome = bar.Nome,
            Cor = string.IsNullOrWhiteSpace(bar.Cor) ? "#eca71c" : bar.Cor,
            Logo = logo,
            Data = data,
            SomentePendentes = somentePendentes,
            GeradoPor = geradoPor,
            Grupos = itens
                .OrderBy(i => i.Produto!.Categoria!.Ordem).ThenBy(i => i.Produto!.Nome)
                .GroupBy(i => i.Produto!.Categoria!.Nome)
                .Select(g => new RelatorioGrupo
                {
                    Categoria = g.Key,
                    Itens = g.Select(i => new RelatorioItem
                    {
                        Produto = i.Produto!.Nome,
                        Unidade = Fmt.Un(i.Produto.Unidade),
                        Quantidade = i.Quantidade,
                        Comprado = i.Comprado
                    }).ToList()
                }).ToList()
        };
    }
}
