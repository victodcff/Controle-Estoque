using ClosedXML.Excel;
using PainelBotecos.Services;

namespace PainelBotecos.Relatorios;

/// <summary>Modelo de planilha da lista de compras: cabeçalho, filtro e uma linha por produto.</summary>
public static class ListaComprasExcel
{
    public static byte[] Gerar(ListaComprasRelatorio d)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Lista de compras");

        ws.Cell(1, 1).Value = "Lista de compras";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 16;

        ws.Cell(2, 1).Value = d.BarNome;
        ws.Cell(2, 1).Style.Font.FontColor = XLColor.FromHtml("#667085");

        ws.Cell(3, 1).Value = $"{Fmt.DiaSemanaLongo(d.Data)}, {Fmt.DataCompleta(d.Data)}";
        ws.Cell(3, 1).Style.Font.FontColor = XLColor.FromHtml("#667085");

        const int cab = 5;
        string[] titulos = { "Categoria", "Produto", "Quantidade", "Unidade", "Comprado" };
        for (var i = 0; i < titulos.Length; i++)
            ws.Cell(cab, i + 1).Value = titulos[i];

        var topo = ws.Range(cab, 1, cab, 5);
        topo.Style.Font.Bold = true;
        topo.Style.Font.FontColor = XLColor.White;
        topo.Style.Fill.BackgroundColor = XLColor.FromHtml("#1f2937");

        var linha = cab;
        foreach (var grupo in d.Grupos)
        {
            foreach (var item in grupo.Itens)
            {
                linha++;
                ws.Cell(linha, 1).Value = grupo.Categoria;
                ws.Cell(linha, 2).Value = item.Produto;
                ws.Cell(linha, 3).Value = item.Quantidade;
                ws.Cell(linha, 3).Style.NumberFormat.Format = "0.##";
                ws.Cell(linha, 4).Value = item.Unidade;
                ws.Cell(linha, 5).Value = item.Comprado ? "Sim" : "";
            }
        }

        if (linha > cab)
        {
            var tabela = ws.Range(cab, 1, linha, 5);
            tabela.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            tabela.Style.Border.InsideBorder = XLBorderStyleValues.Hair;
            tabela.Style.Border.OutsideBorderColor = XLColor.FromHtml("#d0d5dd");
            tabela.Style.Border.InsideBorderColor = XLColor.FromHtml("#d0d5dd");
            tabela.SetAutoFilter();

            ws.Range(cab + 1, 3, linha, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            ws.Range(cab + 1, 4, linha, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            ws.Cell(linha + 2, 1).Value = "Total de itens";
            ws.Cell(linha + 2, 1).Style.Font.Bold = true;
            ws.Cell(linha + 2, 2).Value = d.TotalItens;
            ws.Cell(linha + 2, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        }

        ws.Column(1).Width = 26;
        ws.Column(2).Width = 34;
        ws.Column(3).Width = 14;
        ws.Column(4).Width = 12;
        ws.Column(5).Width = 12;

        ws.SheetView.FreezeRows(cab);
        ws.PageSetup.PageOrientation = XLPageOrientation.Portrait;
        ws.PageSetup.FitToPages(1, 0);

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }
}
