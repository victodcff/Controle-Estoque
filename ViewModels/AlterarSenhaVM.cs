using System.ComponentModel.DataAnnotations;

namespace PainelBotecos.ViewModels;

public class AlterarSenhaVM
{
    [Required(ErrorMessage = "Informe a senha atual"), DataType(DataType.Password)]
    public string SenhaAtual { get; set; } = "";

    [Required(ErrorMessage = "Informe a nova senha"), MinLength(8, ErrorMessage = "Mínimo de 8 caracteres"), DataType(DataType.Password)]
    public string NovaSenha { get; set; } = "";

    [Compare(nameof(NovaSenha), ErrorMessage = "As senhas não conferem"), DataType(DataType.Password)]
    public string Confirmar { get; set; } = "";
}
