using System.Globalization;
using System.Text;
using PainelBotecos.Models;

namespace PainelBotecos.Services;

/// <summary>Formatação em português sem depender de cultura instalada no servidor.</summary>
public static class Fmt
{
    static readonly string[] Dias = { "Dom", "Seg", "Ter", "Qua", "Qui", "Sex", "Sáb" };
    static readonly string[] DiasLongos = { "Domingo", "Segunda", "Terça", "Quarta", "Quinta", "Sexta", "Sábado" };

    /// <summary>Para exibir: 1,5</summary>
    public static string Num(decimal v) => v.ToString("0.##", CultureInfo.InvariantCulture).Replace('.', ',');

    /// <summary>Para value de input type=number: 1.5</summary>
    public static string In(decimal v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    public static string Iso(DateOnly d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    public static string DiaMes(DateOnly d) => d.ToString("dd/MM", CultureInfo.InvariantCulture);
    public static string DataCompleta(DateOnly d) => d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
    public static string DiaSemana(DateOnly d) => Dias[(int)d.DayOfWeek];
    public static string DiaSemanaLongo(DateOnly d) => DiasLongos[(int)d.DayOfWeek];
    public static string Quando(DateTime utc) => utc.AddHours(-3).ToString("dd/MM HH:mm", CultureInfo.InvariantCulture);

    public static string Un(UnidadeMedida u) => u switch
    {
        UnidadeMedida.Kg => "kg",
        UnidadeMedida.Cx => "cx",
        UnidadeMedida.L => "L",
        UnidadeMedida.Pct => "pct",
        _ => "un"
    };

    /// <summary>Tamanho do passo dos botões + e − para cada unidade.</summary>
    public static decimal Passo(UnidadeMedida u) => u is UnidadeMedida.Kg or UnidadeMedida.L ? 0.5m : 1m;

    /// <summary>Cor do texto (escuro ou branco) que dá contraste sobre a cor de destaque informada.</summary>
    public static string TextoSobre(string? hex)
    {
        try
        {
            var h = (hex ?? "").TrimStart('#');
            if (h.Length == 3) h = string.Concat(h.Select(c => $"{c}{c}"));
            var r = Convert.ToInt32(h.Substring(0, 2), 16);
            var g = Convert.ToInt32(h.Substring(2, 2), 16);
            var b = Convert.ToInt32(h.Substring(4, 2), 16);
            var luz = (0.299 * r + 0.587 * g + 0.114 * b) / 255;
            return luz > 0.5 ? "#111827" : "#ffffff";
        }
        catch
        {
            return "#111827";
        }
    }

    /// <summary>"Tô chegando" -> "to-chegando" (para nome de arquivo).</summary>
    public static string Slug(string? texto)
    {
        const string de = "áàâãäéèêëíìîïóòôõöúùûüçñ";
        const string para = "aaaaaeeeeiiiiooooouuuucn";

        var sb = new StringBuilder();
        foreach (var c in (texto ?? "").Trim().ToLowerInvariant())
        {
            var i = de.IndexOf(c);
            var x = i >= 0 ? para[i] : c;
            if (char.IsLetterOrDigit(x) && x < 128) sb.Append(x);
            else if (sb.Length > 0 && sb[^1] != '-') sb.Append('-');
        }
        return sb.ToString().Trim('-');
    }
}
