using PainelBotecos.Models;

namespace PainelBotecos.ViewModels;

public class HistoricoItemVM
{
    public DateTime CriadoEm { get; set; }
    public DateOnly Data { get; set; }
    public string Usuario { get; set; } = "";
    public string Produto { get; set; } = "";
    public string Unidade { get; set; } = "un";
    public TipoMovimento Tipo { get; set; }
    public decimal Quantidade { get; set; }
}
