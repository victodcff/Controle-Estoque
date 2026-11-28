using System.ComponentModel.DataAnnotations;

namespace PainelBotecos.ViewModels;

public class LoginVM
{
    [Required(ErrorMessage = "Informe o e-mail"), EmailAddress(ErrorMessage = "E-mail inválido")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Informe a senha"), DataType(DataType.Password)]
    public string Senha { get; set; } = "";

    public bool Lembrar { get; set; } = true;
    public string? ReturnUrl { get; set; }
}
