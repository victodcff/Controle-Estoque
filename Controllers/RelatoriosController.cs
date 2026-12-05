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
    private readonly ConferenciaEstoqueService _conferencia;

    public RelatoriosController(AppDbContext db, ListaComprasRelatorioService lista, ConferenciaEstoqueService conferencia) : base(db)
    {
        _lista = lista;
        _conferencia = conferencia;
    }

    [HttpGet]
    public async Task<IActionResult> EstoquePdf(DateOnly data)
    {
        var dados = await _conferencia.MontarAsync(RestauranteId, data, NomeUsuario);
        if (dados.TotalProdutos == 0) return VazioEstoque(data);

        return File(ConferenciaEstoquePdf.Gerar(dados), "application/pdf", $"estoque-{Fmt.Slug(dados.BarNome)}-{Fmt.Iso(data)}.pdf");
    }

    [HttpGet]
    public async Task<IActionResult> SemanalPdf(DateOnly data)
    {
        var inicio = data.AddDays(-(((int)data.DayOfWeek + 6) % 7));
        var fim = inicio.AddDays(6);
        var dados = await _conferencia.MontarAsync(RestauranteId, inicio, NomeUsuario, fim);
        if (dados.TotalProdutos == 0)
        {
            TempData["erro"] = "Não há produtos cadastrados para exportar.";
            return RedirectToAction("Index", "Resumo", new { data = Fmt.Iso(data) });
        }

        return File(ConferenciaEstoquePdf.Gerar(dados), "application/pdf", $"relatorio-semanal-{Fmt.Slug(dados.BarNome)}-{Fmt.Iso(inicio)}.pdf");
    }

    [HttpGet]
    public async Task<IActionResult> EstoqueExcel(DateOnly data)
    {
        var dados = await _conferencia.MontarAsync(RestauranteId, data, NomeUsuario);
        if (dados.TotalProdutos == 0) return VazioEstoque(data);

        return File(ConferenciaEstoqueExcel.Gerar(dados),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"estoque-{Fmt.Slug(dados.BarNome)}-{Fmt.Iso(data)}.xlsx");
    }

    private IActionResult VazioEstoque(DateOnly data)
    {
        TempData["erro"] = "Não há produtos cadastrados para exportar.";
        return RedirectToAction("Index", "Estoque", new { data = Fmt.Iso(data) });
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
