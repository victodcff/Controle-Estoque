namespace PainelBotecos.Relatorios;

public class ConferenciaEstoque
{
    public string BarNome { get; set; } = "";
    public string Cor { get; set; } = "#eca71c";
    public byte[]? Logo { get; set; }
    public DateOnly Data { get; set; }
    public DateOnly? Fim { get; set; }
    public bool Semanal => Fim != null;
    public List<ConferenciaTop> MaisVendidos { get; set; } = new();
    public string GeradoPor { get; set; } = "";
    public DateTime GeradoEm { get; set; } = DateTime.UtcNow.AddHours(-3);
    public List<ConferenciaGrupo> Grupos { get; set; } = new();

    public int TotalProdutos => Grupos.Sum(g => g.Linhas.Count);
    public int TotalCategorias => Grupos.Count;
}

public class ConferenciaGrupo
{
    public string Categoria { get; set; } = "";
    public List<ConferenciaLinha> Linhas { get; set; } = new();
}

public class ConferenciaLinha
{
    public string Produto { get; set; } = "";
    public string Unidade { get; set; } = "un";
    public decimal Inicial { get; set; }
    public decimal Entrada { get; set; }
    public decimal Saida { get; set; }
    public decimal Sobra { get; set; }
    public decimal Minimo { get; set; }

    public bool EmAlerta => Sobra < 0 || (Minimo > 0 && Sobra <= Minimo);
}

public class ConferenciaTop
{
    public string Produto { get; set; } = "";
    public string Unidade { get; set; } = "un";
    public decimal Quantidade { get; set; }
}
