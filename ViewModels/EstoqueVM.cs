namespace PainelBotecos.ViewModels;

public class EstoqueVM
{
    public DateOnly Data { get; set; }
    public DateOnly Hoje { get; set; }
    public List<DateOnly> Dias { get; set; } = new();
    public DateOnly SemanaAnterior => Dias[0].AddDays(-7);
    public DateOnly SemanaSeguinte => Dias[0].AddDays(7);
    public List<GrupoEstoqueVM> Grupos { get; set; } = new();

    public int TotalProdutos => Grupos.Sum(g => g.Linhas.Count);
    public int EmAlerta => Grupos.Sum(g => g.Linhas.Count(l => l.Nivel != "ok"));
}
