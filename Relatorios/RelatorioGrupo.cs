namespace PainelBotecos.Relatorios;

public class RelatorioGrupo
{
    public string Categoria { get; set; } = "";
    public List<RelatorioItem> Itens { get; set; } = new();
}
