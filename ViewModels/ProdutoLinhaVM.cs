namespace PainelBotecos.ViewModels;

public class ProdutoLinhaVM
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Categoria { get; set; } = "";
    public string Unidade { get; set; } = "un";
    public bool Ativo { get; set; }
}
