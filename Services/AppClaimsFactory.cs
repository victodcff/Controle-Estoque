using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using PainelBotecos.Models;

namespace PainelBotecos.Services;

/// <summary>Coloca o nome do usuário nos claims para mostrar no topo e registrar nos movimentos.</summary>
public class AppClaimsFactory : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
{
    public AppClaimsFactory(UserManager<ApplicationUser> um, RoleManager<IdentityRole> rm,
        IOptions<IdentityOptions> options) : base(um, rm, options) { }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var id = await base.GenerateClaimsAsync(user);
        id.AddClaim(new Claim("nome", string.IsNullOrWhiteSpace(user.Nome) ? (user.UserName ?? "") : user.Nome));
        return id;
    }
}
