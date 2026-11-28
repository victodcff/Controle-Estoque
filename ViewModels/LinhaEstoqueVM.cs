using PainelBotecos.Services;

namespace PainelBotecos.ViewModels;

public class LinhaEstoqueVM
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Categoria { get; set; } = "";
    public string Unidade { get; set; } = "un";
    public decimal Passo { get; set; } = 1;
    public decimal Entrada { get; set; }
    public decimal Saida { get; set; }
    public decimal Estoque { get; set; }
    public decimal Minimo { get; set; }
    public string Nivel => EstoqueCalc.Nivel(Estoque, Minimo);
}
