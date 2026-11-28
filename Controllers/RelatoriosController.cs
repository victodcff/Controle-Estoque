using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PainelBotecos.Data;
using PainelBotecos.Relatorios;
using PainelBotecos.Services;

namespace PainelBotecos.Controllers;

[Authorize]
public class RelatoriosController : BaseController
{
    private readonly ListaComprasRelatorioService _lista;

    public RelatoriosController(AppDbContext db, ListaComprasRelatorioService lista) : base(db)
    {
        _lista = lista;
    }

    [HttpGet]
    public async Task<IActionResult> BaixarPdf(DateOnly data, bool pendentes)
    {
        var dados = await _lista.MontarAsync(RestauranteId, data, pendentes, NomeUsuario);
        if (dados.TotalItens == 0) return Vazio(data, pendentes);

        var bytes = ListaComprasPdf.Gerar(dados);
        return File(bytes, "application/pdf", NomeArquivo(dados, "pdf"));
    }

    [HttpGet]
    public async Task<IActionResult> BaixarExcel(DateOnly data, bool pendentes)
    {
        var dados = await _lista.MontarAsync(RestauranteId, data, pendentes, NomeUsuario);
        if (dados.TotalItens == 0) return Vazio(data, pendentes);

        var bytes = ListaComprasExcel.Gerar(dados);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", NomeArquivo(dados, "xlsx"));
    }

    private IActionResult Vazio(DateOnly data, bool pendentes)
    {
        TempData["erro"] = pendentes
            ? "Não há nada pendente nessa lista (tudo já foi comprado ou a lista está vazia). Marque “Incluir itens já comprados” para exportar mesmo assim."
            : "Não há itens nessa lista para exportar.";
        return RedirectToAction("Index", "ListaCompras", new { data = Fmt.Iso(data) });
    }

    private static string NomeArquivo(ListaComprasRelatorio d, string extensao) =>
        $"lista-de-compras-{Fmt.Slug(d.BarNome)}-{Fmt.Iso(d.Data)}.{extensao}";
}
