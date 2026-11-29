using ClosedXML.Excel;
using PainelBotecos.Services;

namespace PainelBotecos.Relatorios;

public static class ConferenciaEstoqueExcel
{
    public static byte[] Gerar(ConferenciaEstoque d)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Conferência");

        ws.Cell(1, 1).Value = "Conferência de estoque";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 16;

        ws.Cell(2, 1).Value = d.BarNome;
        ws.Cell(2, 1).Style.Font.FontColor = XLColor.FromHtml("#667085");

        ws.Cell(3, 1).Value = $"{Fmt.DiaSemanaLongo(d.Data)}, {Fmt.DataCompleta(d.Data)}";
        ws.Cell(3, 1).Style.Font.FontColor = XLColor.FromHtml("#667085");

        const int cab = 5;
        string[] titulos = { "Categoria", "Produto", "Unidade", "Inicial", "Abastecimento", "Vendidos", "Sobra" };
        for (var i = 0; i < titulos.Length; i++)
            ws.Cell(cab, i + 1).Value = titulos[i];

        var topo = ws.Range(cab, 1, cab, titulos.Length);
        topo.Style.Font.Bold = true;
        topo.Style.Font.FontColor = XLColor.White;
        topo.Style.Fill.BackgroundColor = XLColor.FromHtml("#1f2937");

        var linha = cab;
        foreach (var g in d.Grupos)
        {
            foreach (var l in g.Linhas)
            {
                linha++;
                ws.Cell(linha, 1).Value = g.Categoria;
                ws.Cell(linha, 2).Value = l.Produto;
                ws.Cell(linha, 3).Value = l.Unidade;
                ws.Cell(linha, 4).Value = Math.Max(0, l.Inicial);
                ws.Cell(linha, 5).Value = l.Entrada;
                ws.Cell(linha, 6).Value = l.Saida;
                ws.Cell(linha, 7).Value = Math.Max(0, l.Sobra);
                if (l.EmAlerta) ws.Cell(linha, 7).Style.Font.FontColor = XLColor.FromHtml("#c2410c");
                ws.Cell(linha, 7).Style.Font.Bold = true;
            }
        }

        if (linha > cab)
        {
            var tabela = ws.Range(cab, 1, linha, titulos.Length);
            tabela.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            tabela.Style.Border.InsideBorder = XLBorderStyleValues.Hair;
            tabela.Style.Border.OutsideBorderColor = XLColor.FromHtml("#d0d5dd");
            tabela.Style.Border.InsideBorderColor = XLColor.FromHtml("#d0d5dd");
            tabela.SetAutoFilter();

            ws.Range(cab + 1, 4, linha, 7).Style.NumberFormat.Format = "0.##";
            ws.Range(cab + 1, 3, linha, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        ws.Column(1).Width = 22;
        ws.Column(2).Width = 32;
        ws.Column(3).Width = 10;
        ws.Column(4).Width = 11;
        ws.Column(5).Width = 16;
        ws.Column(6).Width = 12;
        ws.Column(7).Width = 11;

        ws.SheetView.FreezeRows(cab);
        ws.PageSetup.PageOrientation = XLPageOrientation.Portrait;
        ws.PageSetup.FitToPages(1, 0);

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }
}
