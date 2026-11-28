namespace PainelBotecos.Models;

public class ListaCompra
{
    public int Id { get; set; }

    public int RestauranteId { get; set; }
    public Restaurante? Restaurante { get; set; }

    public DateOnly Data { get; set; }
    public string? UsuarioId { get; set; }

    public List<ItemLista> Itens { get; set; } = new();
}
