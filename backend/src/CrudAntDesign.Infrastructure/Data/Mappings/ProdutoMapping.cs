using CrudAntDesign.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrudAntDesign.Infrastructure.Data.Mappings;

public class ProdutoMapping : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("produtos");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Nome).IsRequired().HasMaxLength(150);
        builder.Property(p => p.Descricao).HasMaxLength(1000);
        builder.Property(p => p.Preco).HasColumnType("decimal(10,2)");
        builder.Property(p => p.Estoque).IsRequired();
        builder.Property(p => p.Categoria).IsRequired().HasMaxLength(80);
        builder.Property(p => p.CriadoEm).IsRequired();
    }
}
