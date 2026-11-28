using System.ComponentModel.DataAnnotations;

namespace PainelBotecos.ViewModels;

public class AlterarEmailVM
{
    [Required(ErrorMessage = "Informe o novo e-mail"), EmailAddress(ErrorMessage = "E-mail inválido"), StringLength(120)]
    public string NovoEmail { get; set; } = "";

    [Required(ErrorMessage = "Informe sua senha para confirmar")]
    public string Senha { get; set; } = "";
}
