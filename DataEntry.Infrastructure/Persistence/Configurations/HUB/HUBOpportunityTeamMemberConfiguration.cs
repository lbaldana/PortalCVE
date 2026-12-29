using DataEntry.Opportunity.Domain.Entities.HUB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.HUB;

public class HUBOpportunityTeamMemberConfiguration : IEntityTypeConfiguration<HUBOpportunityTeamMember>
{
    public void Configure(EntityTypeBuilder<HUBOpportunityTeamMember> builder)
    {
        builder.ToTable("HUBOpportunityTeamMember", "HUB");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.UsuarioEmail).HasMaxLength(256).IsRequired();
        builder.Property(x => x.UsuarioNome).HasMaxLength(256);
        builder.Property(x => x.PapelOportunidade).HasMaxLength(100);
        builder.Property(x => x.ParticipacaoPercentual).HasPrecision(5, 2);
        builder.Property(x => x.PapelSalesCredit).HasMaxLength(100);
        builder.Property(x => x.SalesCreditPercentual).HasPrecision(5, 2);
        builder.Property(x => x.AcessoOportunidade).HasMaxLength(20);
        builder.Property(x => x.CriadoPorEmail).HasMaxLength(256).IsRequired();
        builder.Property(x => x.DataCriacao).IsRequired();
    }
}
