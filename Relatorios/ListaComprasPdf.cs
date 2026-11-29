using PainelBotecos.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PainelBotecos.Relatorios;

/// <summary>
/// Modelo de PDF da lista de compras: A4, cabeçalho com a logo e a cor do bar,
/// resumo (itens, categorias, pendentes), itens por categoria com caixa para marcar e espaço para anotações.
/// </summary>
public static class ListaComprasPdf
{
    const string Texto = "#1b1f27";
    const string Apagado = "#6b7280";
    const string Linha = "#e5e7eb";
    const string Caixa = "#9ca3af";

    public static byte[] Gerar(ListaComprasRelatorio d)
    {
        var cor = Hex(d.Cor);
        var tinta = Misturar(cor, 0.88f);       // versão bem clara da cor do bar
        var sobre = Fmt.TextoSobre(cor);        // cor do visto dentro da caixinha

        var resumo = $"{d.TotalItens} {(d.TotalItens == 1 ? "item" : "itens")} · {d.TotalCategorias} {(d.TotalCategorias == 1 ? "categoria" : "categorias")}";
        if (d.SomentePendentes) resumo += " · só o que falta comprar";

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
                    // faixa na cor do bar
                    col.Item().Height(10).Background(cor);

                    col.Item().PaddingTop(20).Row(row =>
                    {
                        if (d.Logo != null)
                            row.ConstantItem(62).Height(62).Image(d.Logo).FitArea();

                        row.RelativeItem().PaddingLeft(d.Logo != null ? 14 : 0).Column(c =>
                        {
                            c.Item().Text("LISTA DE COMPRAS").FontSize(9).Bold().FontColor(Apagado).LetterSpacing(0.14f);
                            c.Item().Text(d.BarNome).FontSize(26).Bold().FontColor(Texto);
                            c.Item().PaddingTop(2).Text(resumo).FontSize(10).FontColor(Apagado);
                        });

                        row.ConstantItem(150).Column(c =>
                        {
                            c.Item().AlignRight().Text(Fmt.DataCompleta(d.Data)).FontSize(16).Bold();
                            c.Item().AlignRight().Text(Fmt.DiaSemanaLongo(d.Data)).FontColor(Apagado);
                            c.Item().AlignRight().PaddingTop(2).Text($"Emitida às {d.GeradoEm:HH:mm}").FontSize(9).FontColor(Apagado);
                        });
                    });

                    col.Item().PaddingTop(14).LineHorizontal(0.8f).LineColor(Linha);
                });

                page.Content().PaddingTop(14).Column(col =>
                {
                    col.Spacing(14);

                    foreach (var grupo in d.Grupos)
                    {
                        col.Item().ShowEntire().Column(sec =>
                        {
                            sec.Item().BorderLeft(4).BorderColor(cor).Background(tinta)
                                .PaddingVertical(6).PaddingHorizontal(10).Row(r =>
                                {
                                    r.RelativeItem().Text(grupo.Categoria.ToUpperInvariant())
                                        .FontSize(9.5f).Bold().LetterSpacing(0.1f);
                                    r.AutoItem().Text($"{grupo.Itens.Count}").FontSize(9.5f).Bold().FontColor(Apagado);
                                });

                            sec.Item().Table(tabela =>
                            {
                                tabela.ColumnsDefinition(c =>
                                {
                                    c.ConstantColumn(34);
                                    c.RelativeColumn();
                                    c.ConstantColumn(100);
                                });

                                foreach (var item in grupo.Itens)
                                {
                                    var cinza = item.Comprado ? Apagado : Texto;

                                    tabela.Cell().Element(Celula).PaddingLeft(10).AlignMiddle()
                                        .Width(14).Height(14).Svg(CaixaSvg(item.Comprado, cor, sobre));

                                    // item marcado: a linha inteira fica riscada
                                    var nome = tabela.Cell().Element(Celula).AlignMiddle()
                                        .Text(item.Produto).FontSize(11).FontColor(cinza);
                                    if (item.Comprado) nome.Strikethrough();

                                    tabela.Cell().Element(Celula).AlignMiddle().AlignRight().Text(t =>
                                    {
                                        var q = t.Span(Fmt.Num(item.Quantidade)).Bold().FontSize(12).FontColor(cinza);
                                        var u = t.Span($" {item.Unidade}").FontColor(Apagado);
                                        if (item.Comprado) { q.Strikethrough(); u.Strikethrough(); }
                                    });
                                }
                            });
                        });
                    }

                    // anotações
                    col.Item().PaddingTop(6).ShowEntire().Column(n =>
                    {
                        n.Item().PaddingBottom(2).Text("ANOTAÇÕES").FontSize(9).Bold().FontColor(Apagado).LetterSpacing(0.12f);
                        for (var i = 0; i < 3; i++)
                            n.Item().Height(24).BorderBottom(0.6f).BorderColor(Linha);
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

    /// <summary>Caixinha de marcar desenhada em SVG: vazia (borda cinza) ou preenchida com o visto na cor do bar.</summary>
    static string CaixaSvg(bool marcada, string cor, string visto) =>
        marcada
            ? $"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 16 16'><rect x='0.8' y='0.8' width='14.4' height='14.4' rx='4' fill='{cor}' stroke='{cor}' stroke-width='1.2'/><path d='M4.3 8.4l2.6 2.6 5-5.6' fill='none' stroke='{visto}' stroke-width='1.9' stroke-linecap='round' stroke-linejoin='round'/></svg>"
            : "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 16 16'><rect x='0.9' y='0.9' width='14.2' height='14.2' rx='4' fill='#ffffff' stroke='#9ca3af' stroke-width='1.4'/></svg>";

    static IContainer Celula(IContainer c) =>
        c.BorderBottom(0.6f).BorderColor(Linha).PaddingVertical(7).PaddingRight(6);

    /// <summary>Garante um #rrggbb válido.</summary>
    internal static string Hex(string? c) =>
        !string.IsNullOrWhiteSpace(c) && c.Length == 7 && c[0] == '#' ? c : "#eca71c";

    /// <summary>Mistura a cor com branco (fator 0..1 = quanto de branco).</summary>
    internal static string Misturar(string hex, float branco)
    {
        int Canal(int i) => Convert.ToInt32(hex.Substring(1 + i * 2, 2), 16);
        int M(int v) => (int)Math.Round(v + (255 - v) * branco);
        return $"#{M(Canal(0)):x2}{M(Canal(1)):x2}{M(Canal(2)):x2}";
    }
}
