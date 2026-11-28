using Microsoft.AspNetCore.Identity;

namespace PainelBotecos.Models;

public class ApplicationUser : IdentityUser
{
    public string Nome { get; set; } = "";
}
