namespace PainelBotecos.Relatorios;

public class RelatorioItem
{
    public string Produto { get; set; } = "";
    public string Unidade { get; set; } = "un";
    public decimal Quantidade { get; set; }
    public bool Comprado { get; set; }
}
