namespace PainelBotecos.ViewModels;

public class ItemListaVM
{
    public int ItemId { get; set; }
    public int ProdutoId { get; set; }
    public string Nome { get; set; } = "";
    public string Unidade { get; set; } = "un";
    public decimal Passo { get; set; } = 1;
    public decimal Quantidade { get; set; }
    public bool Comprado { get; set; }
}
