using CrudAntDesign.Application.Interfaces;
using CrudAntDesign.Domain.Entities;
using CrudAntDesign.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CrudAntDesign.Infrastructure.Repositories;

public class ProdutoEfRepository : IProdutoEfRepository
{
    private readonly AppDbContext _context;

    public ProdutoEfRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Produto>> GetAllAsync(string? nome, string? categoria)
    {
        var query = _context.Produtos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(nome))
            query = query.Where(p => p.Nome.Contains(nome));

        if (!string.IsNullOrWhiteSpace(categoria))
            query = query.Where(p => p.Categoria == categoria);

        return await query.OrderBy(p => p.Nome).ToListAsync();
    }

    public Task<Produto?> GetByIdAsync(int id) =>
        _context.Produtos.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Produto> AddAsync(Produto produto)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        return produto;
    }

    public async Task<bool> UpdateAsync(Produto produto)
    {
        _context.Produtos.Update(produto);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var produto = await _context.Produtos.FirstOrDefaultAsync(p => p.Id == id);
        if (produto is null) return false;

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task AdicionarHistoricoAsync(ProdutoHistorico historico)
    {
        _context.ProdutoHistoricos.Add(historico);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<ProdutoHistorico>> GetHistoricoAsync(int produtoId)
    {
        return await _context.ProdutoHistoricos
            .Where(h => h.ProdutoId == produtoId)
            .OrderByDescending(h => h.DataHora)
            .ToListAsync();
    }
}
