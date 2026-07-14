using CrudAntDesign.Application.DTOs;

namespace CrudAntDesign.Application.Interfaces;

public interface IProdutoDapperService
{
    Task<IEnumerable<ProdutoDto>> ListarAsync(string? nome, string? categoria);
    Task<ProdutoDto?> ObterPorIdAsync(int id);
    Task<ProdutoDto> CriarAsync(CriarProdutoDto dto);
    Task<bool> AtualizarAsync(int id, AtualizarProdutoDto dto);
    Task<bool> ExcluirAsync(int id);
    Task<IEnumerable<ProdutoHistoricoDto>> ObterHistoricoAsync(int produtoId);
}
