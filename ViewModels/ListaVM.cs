using PainelBotecos.Models;

namespace PainelBotecos.ViewModels;

public class ListaVM
{
    public int ListaId { get; set; }
    public string BarNome { get; set; } = "";
    public DateOnly Data { get; set; }
    public DateOnly Hoje { get; set; }
    public List<GrupoListaVM> Grupos { get; set; } = new();
    public List<ProdutoOpcaoVM> Produtos { get; set; } = new();
    public List<Categoria> Categorias { get; set; } = new();

    public int Total => Grupos.Sum(g => g.Itens.Count);
    public int Comprados => Grupos.Sum(g => g.Itens.Count(i => i.Comprado));
}
