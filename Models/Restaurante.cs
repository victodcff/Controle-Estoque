namespace PainelBotecos.Models;

public class Restaurante
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";

    /// <summary>Cor de destaque da interface quando este bar está selecionado (hex).</summary>
    public string Cor { get; set; } = "#f5a524";

    public List<Produto> Produtos { get; set; } = new();
}
