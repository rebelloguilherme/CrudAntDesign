using CrudAntDesign.Application.Interfaces;
using CrudAntDesign.Domain.Entities;
using CrudAntDesign.Infrastructure.Data;
using Dapper;

namespace CrudAntDesign.Infrastructure.Repositories;

public class ProdutoDapperRepository : IProdutoDapperRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ProdutoDapperRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Produto>> GetAllAsync(string? nome, string? categoria)
    {
        const string sql = """
            SELECT Id, Nome, Descricao, Preco, Estoque, Categoria, CriadoEm
            FROM produtos
            WHERE (@Nome IS NULL OR Nome LIKE CONCAT('%', @Nome, '%'))
              AND (@Categoria IS NULL OR Categoria = @Categoria)
            ORDER BY Nome
            """;

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Produto>(sql, new { Nome = nome, Categoria = categoria });
    }

    public async Task<Produto?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT Id, Nome, Descricao, Preco, Estoque, Categoria, CriadoEm
            FROM produtos
            WHERE Id = @Id
            """;

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Produto>(sql, new { Id = id });
    }

    public async Task<Produto> AddAsync(Produto produto)
    {
        const string sql = """
            INSERT INTO produtos (Nome, Descricao, Preco, Estoque, Categoria, CriadoEm)
            VALUES (@Nome, @Descricao, @Preco, @Estoque, @Categoria, @CriadoEm);
            SELECT LAST_INSERT_ID();
            """;

        using var connection = _connectionFactory.CreateConnection();
        var id = await connection.QuerySingleAsync<int>(sql, produto);
        produto.Id = id;
        return produto;
    }

    public async Task<bool> UpdateAsync(Produto produto)
    {
        const string sql = """
            UPDATE produtos
            SET Nome = @Nome, Descricao = @Descricao, Preco = @Preco, Estoque = @Estoque, Categoria = @Categoria
            WHERE Id = @Id
            """;

        using var connection = _connectionFactory.CreateConnection();
        var linhasAfetadas = await connection.ExecuteAsync(sql, produto);
        return linhasAfetadas > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM produtos WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var linhasAfetadas = await connection.ExecuteAsync(sql, new { Id = id });
        return linhasAfetadas > 0;
    }

    public async Task AdicionarHistoricoAsync(ProdutoHistorico historico)
    {
        const string sql = """
            INSERT INTO produto_historicos (ProdutoId, Acao, Descricao, DataHora)
            VALUES (@ProdutoId, @Acao, @Descricao, @DataHora)
            """;

        using var connection = _connectionFactory.CreateConnection();
        await connection.ExecuteAsync(sql, historico);
    }

    public async Task<IEnumerable<ProdutoHistorico>> GetHistoricoAsync(int produtoId)
    {
        const string sql = """
            SELECT Id, ProdutoId, Acao, Descricao, DataHora
            FROM produto_historicos
            WHERE ProdutoId = @ProdutoId
            ORDER BY DataHora DESC
            """;

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<ProdutoHistorico>(sql, new { ProdutoId = produtoId });
    }
}
