namespace PainelBotecos.ViewModels;

public class GrupoResumoVM
{
    public string Categoria { get; set; } = "";
    public List<LinhaResumoVM> Linhas { get; set; } = new();
}
