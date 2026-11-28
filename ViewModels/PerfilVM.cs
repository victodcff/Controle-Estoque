using System.ComponentModel.DataAnnotations;

namespace PainelBotecos.ViewModels;

public class PerfilVM
{
    [Required(ErrorMessage = "Informe o nome"), StringLength(60, ErrorMessage = "Máximo de 60 caracteres")]
    public string Nome { get; set; } = "";

    public string Email { get; set; } = "";
}
