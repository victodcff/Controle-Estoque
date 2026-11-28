using Microsoft.AspNetCore.Html;

namespace PainelBotecos.Services;

/// <summary>Ícones em SVG (conjunto definido em Views/Shared/_Icons.cshtml). Uso na view: @Icon.Of("box")</summary>
public static class Icon
{
    public static IHtmlContent Of(string nome, string? classe = null)
    {
        var css = string.IsNullOrEmpty(classe) ? "ic" : $"ic {classe}";
        return new HtmlString($"<svg class=\"{css}\" aria-hidden=\"true\" focusable=\"false\"><use href=\"#i-{nome}\"></use></svg>");
    }
}
