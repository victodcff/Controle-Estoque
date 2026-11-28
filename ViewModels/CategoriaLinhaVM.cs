namespace PainelBotecos.ViewModels;

public class CategoriaLinhaVM
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    /// <summary>Produtos nesta categoria no bar atual.</summary>
    public int Produtos { get; set; }
    /// <summary>Produtos nesta categoria nos dois bares (bloqueia a exclusão).</summary>
    public int ProdutosTotal { get; set; }
}
