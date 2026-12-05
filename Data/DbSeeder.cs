using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PainelBotecos.Models;

namespace PainelBotecos.Data;

/// <summary>
/// Cria só o essencial na primeira execução: os dois bares, as roles e os usuários.
/// Produtos e categorias são cadastrados pelo Admin no painel.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        var cfg = sp.GetRequiredService<IConfiguration>();
        var log = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Seed");
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var users = sp.GetRequiredService<UserManager<ApplicationUser>>();

        // Aplica as migrations. Se você esqueceu de criar a migration inicial, cria as tabelas direto
        // (funciona, mas o recomendado é rodar: dotnet ef migrations add Inicial).
        if (db.Database.GetMigrations().Any())
            await db.Database.MigrateAsync();
        else
        {
            log.LogWarning("Nenhuma migration encontrada. Usando EnsureCreated. Rode 'dotnet ef migrations add Inicial'.");
            await db.Database.EnsureCreatedAsync();
        }

        foreach (var r in new[] { "Admin", ToChegandoRole })
            if (!await roles.RoleExistsAsync(r))
                await roles.CreateAsync(new IdentityRole(r));

        if (!await db.Restaurantes.AnyAsync())
        {
            db.Restaurantes.AddRange(
                new Restaurante { Nome = "Tô chegando", Cor = CorToChegando },
                new Restaurante { Nome = "Oh di casa", Cor = CorOhDiCasa });
            await db.SaveChangesAsync();
        }
        else
        {
            // Atualiza as cores dos dois bares para as da identidade visual (logos).
            foreach (var b in await db.Restaurantes.ToListAsync())
            {
                var nova = b.Nome == "Tô chegando" ? CorToChegando : b.Nome == "Oh di casa" ? CorOhDiCasa : null;
                if (nova != null && b.Cor != nova) b.Cor = nova;
            }
            await db.SaveChangesAsync();
        }

        // Usuários vêm das chaves (variáveis de ambiente), ex.: Seed__AdminEmail / Seed__AdminSenha.
        // - e-mail novo na chave: se só existir um usuário "antigo" que não está nas chaves, ele é renomeado;
        //   senão, um usuário novo é criado.
        // - senha: só é redefinida pela chave quando Seed__RedefinirSenha = true (depois volte para false).
        var emails = new[] { cfg["Seed:AdminEmail"], cfg["Seed:Admin2Email"], cfg["Seed:ToChegandoEmail"] }
            .Where(e => !string.IsNullOrWhiteSpace(e)).Select(e => e!.Trim().ToLowerInvariant()).ToHashSet();
        var redefinir = cfg.GetValue<bool>("Seed:RedefinirSenha");

        await Sincronizar(users, log, emails, cfg["Seed:AdminEmail"], cfg["Seed:AdminSenha"], redefinir, "Admin", "Administrador", true);
        await Sincronizar(users, log, emails, cfg["Seed:Admin2Email"], cfg["Seed:Admin2Senha"], redefinir, "Admin", "Administrador", true);
        await Sincronizar(users, log, emails, cfg["Seed:ToChegandoEmail"], cfg["Seed:ToChegandoSenha"], redefinir, ToChegandoRole, "Tô chegando", false);
    }

    public const string ToChegandoRole = "ToChegando";
    const string CorToChegando = "#c98a4b";
    const string CorOhDiCasa = "#eca71c";

    static async Task Sincronizar(UserManager<ApplicationUser> um, ILogger log, HashSet<string> emailsDasChaves,
        string? email, string? senha, bool redefinir, string role, string nomePadrao, bool permiteRenomear)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha)) return;
        email = email.Trim();

        var u = await um.FindByEmailAsync(email);
        if (u == null)
        {
            var antigos = await um.Users
                .Where(x => x.Email == null || !emailsDasChaves.Contains(x.Email.ToLower()))
                .ToListAsync();

            if (permiteRenomear && antigos.Count == 1)
            {
                u = antigos[0];
                u.Email = email;
                u.UserName = email;
                var ren = await um.UpdateAsync(u);
                if (!ren.Succeeded)
                {
                    log.LogError("Falha ao trocar o e-mail: {Erros}", string.Join("; ", ren.Errors.Select(e => e.Description)));
                    return;
                }
            }
            else
            {
                var novo = new ApplicationUser { UserName = email, Email = email, Nome = nomePadrao, EmailConfirmed = true };
                var res = await um.CreateAsync(novo, senha);
                if (res.Succeeded) await um.AddToRoleAsync(novo, role);
                else log.LogError("Falha ao criar {Email}: {Erros}", email, string.Join("; ", res.Errors.Select(e => e.Description)));
                return;
            }
        }

        if (!await um.IsInRoleAsync(u, role)) await um.AddToRoleAsync(u, role);
        if (role != "Admin" && await um.IsInRoleAsync(u, "Admin")) await um.RemoveFromRoleAsync(u, "Admin");

        if (redefinir && !await um.CheckPasswordAsync(u, senha))
        {
            var token = await um.GeneratePasswordResetTokenAsync(u);
            var r = await um.ResetPasswordAsync(u, token, senha);
            if (!r.Succeeded)
                log.LogError("Falha ao redefinir a senha: {Erros}", string.Join("; ", r.Errors.Select(e => e.Description)));
        }
    }
}
