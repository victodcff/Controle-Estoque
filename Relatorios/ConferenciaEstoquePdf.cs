using PainelBotecos.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PainelBotecos.Relatorios;

public static class ConferenciaEstoquePdf
{
    const string Texto = "#1b1f27";
    const string Apagado = "#6b7280";
    const string Linha = "#e5e7eb";
    const string Alerta = "#c2410c";

    public static byte[] Gerar(ConferenciaEstoque d)
    {
        var cor = ListaComprasPdf.Hex(d.Cor);
        var tinta = ListaComprasPdf.Misturar(cor, 0.88f);

        var resumo = $"{d.TotalProdutos} {(d.TotalProdutos == 1 ? "produto" : "produtos")} · {d.TotalCategorias} {(d.TotalCategorias == 1 ? "categoria" : "categorias")}";

        var documento = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(34);
                page.MarginTop(0);
                page.MarginBottom(28);
                page.DefaultTextStyle(t => t.FontSize(10.5f).FontFamily(Fonts.Lato).FontColor(Texto));

                page.Header().Column(col =>
                {
                    col.Item().Height(10).Background(cor);

                    col.Item().PaddingTop(20).Row(row =>
                    {
                        if (d.Logo != null)
                            row.ConstantItem(62).Height(62).Image(d.Logo).FitArea();

                        row.RelativeItem().PaddingLeft(d.Logo != null ? 14 : 0).Column(c =>
                        {
                            c.Item().Text(d.Semanal ? "RELATÓRIO SEMANAL DE MOVIMENTAÇÕES" : "CONFERÊNCIA DE ESTOQUE").FontSize(9).Bold().FontColor(Apagado).LetterSpacing(0.14f);
                            c.Item().Text(d.BarNome).FontSize(26).Bold();
                            c.Item().PaddingTop(2).Text(resumo).FontSize(10).FontColor(Apagado);
                        });

                        row.ConstantItem(150).Column(c =>
                        {
                            if (d.Fim is DateOnly fim)
                            {
                                c.Item().AlignRight().Text($"{Fmt.DiaMes(d.Data)} a {Fmt.DiaMes(fim)}").FontSize(16).Bold();
                                c.Item().AlignRight().Text($"Semana de {d.Data:yyyy}").FontColor(Apagado);
                            }
                            else
                            {
                                c.Item().AlignRight().Text(Fmt.DataCompleta(d.Data)).FontSize(16).Bold();
                                c.Item().AlignRight().Text(Fmt.DiaSemanaLongo(d.Data)).FontColor(Apagado);
                            }
                            c.Item().AlignRight().PaddingTop(2).Text($"Emitida às {d.GeradoEm:HH:mm}").FontSize(9).FontColor(Apagado);
                        });
                    });

                    col.Item().PaddingTop(14).LineHorizontal(0.8f).LineColor(Linha);
                });

                page.Content().PaddingTop(12).Column(conteudo =>
                {
                    if (d.MaisVendidos.Count > 0)
                    {
                        conteudo.Item().PaddingBottom(4).ShowEntire().Column(top =>
                        {
                            top.Item().PaddingBottom(4).Text("MAIS VENDIDOS DA SEMANA").FontSize(9).Bold().FontColor(Apagado).LetterSpacing(0.12f);
                            var n = 1;
                            foreach (var t in d.MaisVendidos)
                                top.Item().PaddingVertical(2).Text(x =>
                                {
                                    x.Span($"{n++}.  ").FontColor(Apagado);
                                    x.Span(t.Produto).Bold();
                                    x.Span($"   {Fmt.Num(t.Quantidade)} {t.Unidade}").FontColor(Apagado);
                                });
                        });
                    }

                    conteudo.Item().Table(tabela =>
                {
                    tabela.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(3);
                        c.RelativeColumn();
                        c.RelativeColumn();
                        c.RelativeColumn();
                        c.RelativeColumn();
                    });

                    tabela.Header(h =>
                    {
                        h.Cell().Element(Cab).Text("PRODUTO");
                        h.Cell().Element(Cab).AlignCenter().Text("INICIAL");
                        h.Cell().Element(Cab).AlignCenter().Text("ABAST.");
                        h.Cell().Element(Cab).AlignCenter().Text("VENDIDOS");
                        h.Cell().Element(Cab).AlignCenter().Text("SOBRA");
                    });

                    foreach (var grupo in d.Grupos)
                    {
                        tabela.Cell().ColumnSpan(5).PaddingTop(10).BorderLeft(4).BorderColor(cor).Background(tinta)
                            .PaddingVertical(6).PaddingHorizontal(10)
                            .Text(grupo.Categoria.ToUpperInvariant()).FontSize(9.5f).Bold().LetterSpacing(0.1f);

                        foreach (var l in grupo.Linhas)
                        {
                            tabela.Cell().Element(Celula).PaddingLeft(10).Text(t =>
                            {
                                t.Span(l.Produto).FontSize(11);
                                t.Span($"  {l.Unidade}").FontSize(9).FontColor(Apagado);
                            });
                            tabela.Cell().Element(Celula).AlignCenter().Text(Fmt.Num(Math.Max(0, l.Inicial)));
                            tabela.Cell().Element(Celula).AlignCenter().Text(Fmt.Num(l.Entrada));
                            tabela.Cell().Element(Celula).AlignCenter().Text(Fmt.Num(l.Saida));
                            var sobra = tabela.Cell().Element(Celula).AlignCenter()
                                .Text(Fmt.Num(Math.Max(0, l.Sobra))).Bold().FontSize(11.5f);
                            if (l.EmAlerta) sobra.FontColor(Alerta);
                        }
                    }
                });
                });

                page.Footer().Column(f =>
                {
                    f.Item().LineHorizontal(0.6f).LineColor(Linha);
                    f.Item().PaddingTop(6).Row(row =>
                    {
                        row.RelativeItem().Text(t =>
                        {
                            t.DefaultTextStyle(x => x.FontSize(8.5f).FontColor(Apagado));
                            t.Span("Controle de Estoque").Bold();
                            t.Span($" · {d.BarNome} · gerado por {d.GeradoPor} em {d.GeradoEm:dd/MM/yyyy} às {d.GeradoEm:HH:mm}");
                        });

                        row.ConstantItem(90).AlignRight().Text(t =>
                        {
                            t.DefaultTextStyle(x => x.FontSize(8.5f).FontColor(Apagado));
                            t.Span("Página ");
                            t.CurrentPageNumber();
                            t.Span(" de ");
                            t.TotalPages();
                        });
                    });
                });
            });
        });

        return documento.GeneratePdf();
    }

    static IContainer Cab(IContainer c) =>
        c.BorderBottom(1).BorderColor(Linha).PaddingVertical(6).DefaultTextStyle(x => x.FontSize(8.5f).Bold().FontColor(Apagado).LetterSpacing(0.08f));

    static IContainer Celula(IContainer c) =>
        c.BorderBottom(0.6f).BorderColor(Linha).PaddingVertical(7).PaddingRight(6);
}
