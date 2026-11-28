namespace PainelBotecos.Requests;

public record NovoProdutoReq(int ListaId, string Nome, int CategoriaId, int Unidade, decimal Quantidade);
