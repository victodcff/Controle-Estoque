namespace PainelBotecos.ViewModels;

public class ProdutoOpcaoVM
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Categoria { get; set; } = "";
    public string Unidade { get; set; } = "un";
    public decimal Passo { get; set; } = 1;
    /// <summary>Quantidade que já está na lista do dia (0 = não está).</summary>
    public decimal NaLista { get; set; }
}
