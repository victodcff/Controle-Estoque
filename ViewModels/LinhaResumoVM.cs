using PainelBotecos.Services;

namespace PainelBotecos.ViewModels;

public class LinhaResumoVM
{
    public string Nome { get; set; } = "";
    public string Unidade { get; set; } = "un";
    public decimal Entradas { get; set; }
    public decimal Saidas { get; set; }
    public decimal Estoque { get; set; }
    public decimal Minimo { get; set; }
    public string Nivel => EstoqueCalc.Nivel(Estoque, Minimo);
}
