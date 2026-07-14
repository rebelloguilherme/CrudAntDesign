using CrudAntDesign.Domain.Entities;

namespace CrudAntDesign.Application.Interfaces;

public interface IProdutoDapperRepository
{
    Task<IEnumerable<Produto>> GetAllAsync(string? nome, string? categoria);
    Task<Produto?> GetByIdAsync(int id);
    Task<Produto> AddAsync(Produto produto);
    Task<bool> UpdateAsync(Produto produto);
    Task<bool> DeleteAsync(int id);
    Task AdicionarHistoricoAsync(ProdutoHistorico historico);
    Task<IEnumerable<ProdutoHistorico>> GetHistoricoAsync(int produtoId);
}
