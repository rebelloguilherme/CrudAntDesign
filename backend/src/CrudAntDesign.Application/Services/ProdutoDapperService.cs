using CrudAntDesign.Application.DTOs;
using CrudAntDesign.Application.Interfaces;
using CrudAntDesign.Domain.Entities;
using FluentValidation;

namespace CrudAntDesign.Application.Services;

public class ProdutoDapperService : IProdutoDapperService
{
    private readonly IProdutoDapperRepository _repositorio;
    private readonly IValidator<CriarProdutoDto> _criarValidator;
    private readonly IValidator<AtualizarProdutoDto> _atualizarValidator;

    public ProdutoDapperService(
        IProdutoDapperRepository repositorio,
        IValidator<CriarProdutoDto> criarValidator,
        IValidator<AtualizarProdutoDto> atualizarValidator)
    {
        _repositorio = repositorio;
        _criarValidator = criarValidator;
        _atualizarValidator = atualizarValidator;
    }

    public async Task<IEnumerable<ProdutoDto>> ListarAsync(string? nome, string? categoria)
    {
        var produtos = await _repositorio.GetAllAsync(nome, categoria);
        return produtos.Select(ParaDto);
    }

    public async Task<ProdutoDto?> ObterPorIdAsync(int id)
    {
        var produto = await _repositorio.GetByIdAsync(id);
        return produto is null ? null : ParaDto(produto);
    }

    public async Task<ProdutoDto> CriarAsync(CriarProdutoDto dto)
    {
        await _criarValidator.ValidateAndThrowAsync(dto);

        var produto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Preco = dto.Preco,
            Estoque = dto.Estoque,
            Categoria = dto.Categoria,
            CriadoEm = DateTime.UtcNow
        };

        var criado = await _repositorio.AddAsync(produto);
        await _repositorio.AdicionarHistoricoAsync(ProdutoHistoricoFactory.Criar(criado, "Criado"));

        return ParaDto(criado);
    }

    public async Task<bool> AtualizarAsync(int id, AtualizarProdutoDto dto)
    {
        await _atualizarValidator.ValidateAndThrowAsync(dto);

        var existente = await _repositorio.GetByIdAsync(id);
        if (existente is null) return false;

        existente.Nome = dto.Nome;
        existente.Descricao = dto.Descricao;
        existente.Preco = dto.Preco;
        existente.Estoque = dto.Estoque;
        existente.Categoria = dto.Categoria;

        var atualizado = await _repositorio.UpdateAsync(existente);
        await _repositorio.AdicionarHistoricoAsync(ProdutoHistoricoFactory.Criar(existente, "Atualizado"));

        return atualizado;
    }

    public Task<bool> ExcluirAsync(int id) => _repositorio.DeleteAsync(id);

    public async Task<IEnumerable<ProdutoHistoricoDto>> ObterHistoricoAsync(int produtoId)
    {
        var historico = await _repositorio.GetHistoricoAsync(produtoId);
        return historico.Select(h => new ProdutoHistoricoDto
        {
            Id = h.Id,
            ProdutoId = h.ProdutoId,
            Acao = h.Acao,
            Descricao = h.Descricao,
            DataHora = h.DataHora
        });
    }

    private static ProdutoDto ParaDto(Produto produto) => new()
    {
        Id = produto.Id,
        Nome = produto.Nome,
        Descricao = produto.Descricao,
        Preco = produto.Preco,
        Estoque = produto.Estoque,
        Categoria = produto.Categoria,
        CriadoEm = produto.CriadoEm
    };
}
