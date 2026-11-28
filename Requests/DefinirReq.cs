namespace PainelBotecos.Requests;

public record DefinirReq(int ProdutoId, DateOnly Data, int Tipo, decimal Quantidade);
