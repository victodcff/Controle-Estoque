using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PainelBotecos.Data;
using PainelBotecos.Models;
using PainelBotecos.Services;
using QuestPDF.Infrastructure;

// Licença gratuita do QuestPDF (Community): vale para empresas com faturamento anual abaixo de US$ 1 milhão.
QuestPDF.Settings.License = LicenseType.Community;

// Números sempre com ponto no envio/recebimento; a exibição em português é feita pelo Fmt.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

var connectionString = ConnectionStringHelper.Resolve(builder.Configuration);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(connectionString, npg => npg.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null)));

// O Neon "dorme" quando fica sem uso; o retry acima cobre o primeiro acesso após acordar.

builder.Services.AddDataProtection()
    .PersistKeysToDbContext<AppDbContext>()
    .SetApplicationName("PainelBotecos");

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(o =>
    {
        o.Password.RequiredLength = 8;
        o.Lockout.MaxFailedAccessAttempts = 5;
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        o.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders()
    .AddClaimsPrincipalFactory<AppClaimsFactory>();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Conta/Login";
    o.AccessDeniedPath = "/Conta/AcessoNegado";
    o.ExpireTimeSpan = TimeSpan.FromDays(30);   // o tablet fica logado
    o.SlidingExpiration = true;
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
});

// Tudo exige login, exceto o que tiver [AllowAnonymous].
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

builder.Services.AddAntiforgery(o => o.HeaderName = "RequestVerificationToken");

builder.Services.AddScoped<ListaComprasRelatorioService>();
builder.Services.AddScoped<ConferenciaEstoqueService>();

builder.Services.AddControllersWithViews(o =>
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

// Atrás de proxy (Render, Railway, Azure...) o HTTPS chega via cabeçalho.
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownIPNetworks.Clear();
    o.KnownProxies.Clear();
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await DbSeeder.SeedAsync(scope.ServiceProvider);

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/erro");

app.UseStaticFiles(new StaticFileOptions
{
    // o service worker e o manifest precisam ser revalidados sempre, senão o app não atualiza
    OnPrepareResponse = ctx =>
    {
        var nome = ctx.File.Name;
        if (nome == "sw.js" || nome == "manifest.webmanifest" || nome == "offline.html")
            ctx.Context.Response.Headers.CacheControl = "no-cache";
    }
});
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/erro", () => Results.Text("Ops, algo deu errado. Volte e tente de novo.")).AllowAnonymous();
app.MapGet("/healthz", () => Results.Text("ok")).AllowAnonymous();

app.MapControllerRoute("default", "{controller=Estoque}/{action=Index}/{id?}");

app.Run();
