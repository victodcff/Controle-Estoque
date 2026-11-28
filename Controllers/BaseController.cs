using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using PainelBotecos.Data;
using PainelBotecos.Models;

namespace PainelBotecos.Controllers;

/// <summary>
/// Descobre qual bar está selecionado (cookie "bar") e entrega a lista de bares para o layout.
/// Todas as consultas das telas usam RestauranteId, então um bar nunca enxerga os dados do outro.
/// </summary>
public abstract class BaseController : Controller
{
    public const string CookieBar = "bar";

    protected readonly AppDbContext Db;
    protected BaseController(AppDbContext db) => Db = db;

    protected int RestauranteId { get; private set; }
    protected Restaurante RestauranteAtual { get; private set; } = default!;

    /// <summary>Data de hoje em Fortaleza (UTC-3, sem horário de verão).</summary>
    protected static DateOnly Hoje => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-3));

    protected string? UsuarioId => User.FindFirstValue(ClaimTypes.NameIdentifier);
    protected string NomeUsuario => User.FindFirstValue("nome") ?? User.Identity?.Name ?? "";

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var bares = await Db.Restaurantes.AsNoTracking().OrderBy(r => r.Id).ToListAsync();
            if (bares.Count == 0)
            {
                context.Result = Content("Nenhum restaurante cadastrado.");
                return;
            }

            int.TryParse(Request.Cookies[CookieBar], out var id);
            var atual = bares.FirstOrDefault(b => b.Id == id) ?? bares[0];

            RestauranteId = atual.Id;
            RestauranteAtual = atual;
            ViewBag.Restaurantes = bares;
            ViewBag.RestauranteAtual = atual;
        }

        await next();
    }
}
