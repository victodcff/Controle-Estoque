namespace PainelBotecos.Relatorios;

/// <summary>Dados do modelo predefinido de relatório da lista de compras (usados no PDF e no Excel).</summary>
public class ListaComprasRelatorio
{
    public string BarNome { get; set; } = "";
    /// <summary>Cor do bar (#rrggbb), usada nos destaques do PDF.</summary>
    public string Cor { get; set; } = "#eca71c";
    /// <summary>Logo do bar (PNG), se existir em wwwroot/img/bares.</summary>
    public byte[]? Logo { get; set; }
    public DateOnly Data { get; set; }
    public bool SomentePendentes { get; set; }
    public string GeradoPor { get; set; } = "";
    public DateTime GeradoEm { get; set; } = DateTime.UtcNow.AddHours(-3);
    public List<RelatorioGrupo> Grupos { get; set; } = new();

    public int TotalItens => Grupos.Sum(g => g.Itens.Count);
    public int TotalCategorias => Grupos.Count;
    public int TotalComprados => Grupos.Sum(g => g.Itens.Count(i => i.Comprado));
}
