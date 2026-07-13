using CrudAntDesign.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrudAntDesign.Infrastructure.Data.Mappings;

public class ProdutoHistoricoMapping : IEntityTypeConfiguration<ProdutoHistorico>
{
    public void Configure(EntityTypeBuilder<ProdutoHistorico> builder)
    {
        builder.ToTable("produto_historicos");
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Acao).IsRequired().HasMaxLength(30);
        builder.Property(h => h.Descricao).IsRequired().HasMaxLength(500);
        builder.Property(h => h.DataHora).IsRequired();
    }
}
