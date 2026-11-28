namespace PainelBotecos.Models;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";

    public int RestauranteId { get; set; }
    public Restaurante? Restaurante { get; set; }

    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public UnidadeMedida Unidade { get; set; } = UnidadeMedida.Un;

    /// <summary>Quando o estoque chega nesse valor (ou menos), o produto entra em alerta.</summary>
    public decimal EstoqueMinimo { get; set; }

    /// <summary>Quantidade desejada após repor. Se 0, a sugestão usa o dobro do mínimo.</summary>
    public decimal EstoqueIdeal { get; set; }

    public bool Ativo { get; set; } = true;
}
