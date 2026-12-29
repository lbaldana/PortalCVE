using DataEntry.Opportunity.Domain.Entities.HUB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.HUB;

public class HUBOpportunityPesquisaQsaConfiguration : IEntityTypeConfiguration<HUBOpportunityPesquisaQsa>
{
    public void Configure(EntityTypeBuilder<HUBOpportunityPesquisaQsa> builder)
    {
        builder.ToTable("HUBOpportunityPesquisaQsa", "HUB");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.NomeCompleto).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Funcao).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Cpf).HasMaxLength(11).IsUnicode(false).IsRequired();
        builder.Property(x => x.CriadoPorEmail).HasMaxLength(256).IsRequired();
        builder.Property(x => x.DataCriacao).IsRequired();
    }
}
