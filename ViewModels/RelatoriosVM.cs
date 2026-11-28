namespace PainelBotecos.ViewModels;

public class RelatoriosVM
{
    public DateOnly Data { get; set; }
    public DateOnly Hoje { get; set; }
    public int TotalItens { get; set; }
    public int Comprados { get; set; }
    public int Categorias { get; set; }

    public int Pendentes => TotalItens - Comprados;
}
