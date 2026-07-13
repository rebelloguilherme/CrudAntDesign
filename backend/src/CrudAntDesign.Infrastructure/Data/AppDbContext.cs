using CrudAntDesign.Domain.Entities;
using CrudAntDesign.Infrastructure.Data.Mappings;
using Microsoft.EntityFrameworkCore;

namespace CrudAntDesign.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ProdutoMapping());
    }
}
