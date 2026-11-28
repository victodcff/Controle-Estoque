using System.Collections.Concurrent;
using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Html;
using PainelBotecos.Models;

namespace PainelBotecos.Services;

/// <summary>
/// Logos dos bares. Os arquivos ficam em wwwroot/img/bares/{slug-do-nome}.png
/// (ex.: to-chegando.png, oh-di-casa.png). Sem arquivo, mostra a inicial do bar na cor dele.
/// Para trocar uma logo basta substituir o arquivo (ou colocar um bar novo com o nome em slug).
/// </summary>
public static class BarVisual
{
    static readonly ConcurrentDictionary<string, bool> Existe = new();

    static bool Tem(IWebHostEnvironment env, string arquivo) =>
        Existe.GetOrAdd(arquivo, a => File.Exists(Path.Combine(env.WebRootPath ?? "", "img", "bares", a)));

    /// <summary>URL de um arquivo do bar. sufixo: "" (logo), "-32" (favicon) ou "-apple". Null se não existir.</summary>
    public static string? Url(IWebHostEnvironment env, Restaurante? b, string sufixo = "")
    {
        if (b == null) return null;
        var arq = $"{Fmt.Slug(b.Nome)}{sufixo}.png";
        return Tem(env, arq) ? $"/img/bares/{arq}" : null;
    }

    /// <summary>Quadradinho com a logo (ou a inicial). classe: tamanho, ex. "sz-sm", "sz-lg".</summary>
    public static IHtmlContent Logo(IWebHostEnvironment env, Restaurante? b, string classe = "")
    {
        var url = Url(env, b);
        if (url != null)
            return new HtmlString($"<span class=\"logo {classe}\"><img src=\"{url}\" alt=\"\" /></span>");

        var inicial = string.IsNullOrWhiteSpace(b?.Nome) ? "?" : b!.Nome.Trim()[..1].ToUpperInvariant();
        var cor = WebUtility.HtmlEncode(b?.Cor ?? "#999999");
        var sobre = Fmt.TextoSobre(b?.Cor);
        return new HtmlString($"<span class=\"logo letra {classe}\" style=\"background:{cor};color:{sobre}\">{WebUtility.HtmlEncode(inicial)}</span>");
    }
}
