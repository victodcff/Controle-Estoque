using PainelBotecos.Models;

namespace PainelBotecos.ViewModels;

public class ProdutosVM
{
    public List<ProdutoLinhaVM> Produtos { get; set; } = new();
    public List<Categoria> Categorias { get; set; } = new();
}
