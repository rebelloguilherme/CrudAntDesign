using CrudAntDesign.Domain.Entities;

namespace CrudAntDesign.Application.Services;

public static class ProdutoHistoricoFactory
{
    public static ProdutoHistorico Criar(Produto produto, string acao) => new()
    {
        ProdutoId = produto.Id,
        Acao = acao,
        Descricao = $"Nome: {produto.Nome}, Preço: {produto.Preco:C}, Estoque: {produto.Estoque}, Categoria: {produto.Categoria}",
        DataHora = DateTime.UtcNow
    };
}
