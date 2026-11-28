namespace PainelBotecos.ViewModels;

public class ResumoVM
{
    public DateOnly Inicio { get; set; }
    public DateOnly Fim { get; set; }
    public DateOnly SemanaAnterior => Inicio.AddDays(-7);
    public DateOnly SemanaSeguinte => Inicio.AddDays(7);
    public decimal TotalEntradas { get; set; }
    public decimal TotalSaidas { get; set; }
    public int AbaixoMinimo { get; set; }
    public List<GrupoResumoVM> Grupos { get; set; } = new();
    public List<LinhaResumoVM> TopVendidos { get; set; } = new();
}
