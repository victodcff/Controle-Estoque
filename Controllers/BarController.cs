using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PainelBotecos.Data;

namespace PainelBotecos.Controllers;

[Authorize]
public class BarController : BaseController
{
    public BarController(AppDbContext db) : base(db) { }

    /// <summary>Tela cheia para escolher o bar (aparece depois do login e pelo seletor).</summary>
    [HttpGet]
    public IActionResult Escolher(string? voltar)
    {
        if (Restrito) return RedirectToAction("Index", "Estoque");
        ViewBag.Voltar = voltar;
        return View();
    }

    [HttpPost]
    public IActionResult Selecionar(int id, string? voltar)
    {
        if (Restrito) return RedirectToAction("Index", "Estoque");

        Response.Cookies.Append(CookieBar, id.ToString(), new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax
        });

        if (!string.IsNullOrEmpty(voltar) && Url.IsLocalUrl(voltar))
            return LocalRedirect(voltar);

        return RedirectToAction("Index", "Estoque");
    }
}
