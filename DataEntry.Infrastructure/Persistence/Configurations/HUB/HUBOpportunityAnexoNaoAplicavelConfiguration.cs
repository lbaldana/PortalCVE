using DataEntry.Opportunity.Domain.Entities.HUB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.HUB;

public class HUBOpportunityAnexoNaoAplicavelConfiguration : IEntityTypeConfiguration<HUBOpportunityAnexoNaoAplicavel>
{
    public void Configure(EntityTypeBuilder<HUBOpportunityAnexoNaoAplicavel> builder)
    {
        builder.ToTable("HUBOpportunityAnexoNaoAplicavel", "HUB");
        builder.HasKey(x => new { x.HUBOpportunityId, x.CategoriaId });
        builder.Property(x => x.MarcadoPorEmail).HasMaxLength(256).IsRequired();
        builder.Property(x => x.DataMarcacao).IsRequired();
    }
}
