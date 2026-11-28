namespace PainelBotecos.ViewModels;

public class GrupoEstoqueVM
{
    public string Categoria { get; set; } = "";
    public List<LinhaEstoqueVM> Linhas { get; set; } = new();
}
