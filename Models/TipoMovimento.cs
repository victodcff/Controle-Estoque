namespace PainelBotecos.Models;

/// <summary>Entrada = abastecimento; Saida = vendidos; Ajuste = correção feita na contagem (pode ser negativo).</summary>
public enum TipoMovimento
{
    Entrada = 1,
    Saida = 2,
    Ajuste = 3
}
