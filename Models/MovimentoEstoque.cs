namespace PainelBotecos.Models;

public class MovimentoEstoque
{
    public int Id { get; set; }

    public int ProdutoId { get; set; }
    public Produto? Produto { get; set; }

    public DateOnly Data { get; set; }
    public TipoMovimento Tipo { get; set; }
    public decimal Quantidade { get; set; }

    public string? UsuarioId { get; set; }
    public string? UsuarioNome { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
