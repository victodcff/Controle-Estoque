using System.ComponentModel.DataAnnotations;

namespace PainelBotecos.Models;

public enum UnidadeMedida
{
    [Display(Name = "Unidade (un)")] Un = 0,
    [Display(Name = "Quilo (kg)")] Kg = 1,
    [Display(Name = "Caixa (cx)")] Cx = 2,
    [Display(Name = "Litro (L)")] L = 3,
    [Display(Name = "Pacote (pct)")] Pct = 4
}
