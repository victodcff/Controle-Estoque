namespace PainelBotecos.ViewModels;

public class GrupoListaVM
{
    public string Categoria { get; set; } = "";
    public List<ItemListaVM> Itens { get; set; } = new();
}
