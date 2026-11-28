namespace PainelBotecos.Models;

public class ItemLista
{
    public int Id { get; set; }

    public int ListaCompraId { get; set; }
    public ListaCompra? ListaCompra { get; set; }

    public int ProdutoId { get; set; }
    public Produto? Produto { get; set; }

    public decimal Quantidade { get; set; }
    public bool Comprado { get; set; }
}
