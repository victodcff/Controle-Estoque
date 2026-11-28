using System.ComponentModel.DataAnnotations;
using PainelBotecos.Models;

namespace PainelBotecos.ViewModels;

public class ProdutoForm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome"), StringLength(120)]
    public string Nome { get; set; } = "";

    public int CategoriaId { get; set; }

    /// <summary>Se preenchido, cria (ou reaproveita) a categoria com esse nome.</summary>
    [StringLength(80)]
    public string? NovaCategoria { get; set; }

    public UnidadeMedida Unidade { get; set; } = UnidadeMedida.Un;

    [Range(0, 1000000, ErrorMessage = "Valor inválido")]
    public decimal EstoqueMinimo { get; set; }

    [Range(0, 1000000, ErrorMessage = "Valor inválido")]
    public decimal EstoqueIdeal { get; set; }

    public bool Ativo { get; set; } = true;
}
