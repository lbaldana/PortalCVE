using DataEntry.Opportunity.Domain.Entities.HUB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.HUB;

public class HUBOpportunityGupHistoryConfiguration : IEntityTypeConfiguration<HUBOpportunityGupHistory>
{
    public void Configure(EntityTypeBuilder<HUBOpportunityGupHistory> builder)
    {
        builder.ToTable("HUBOpportunityGupHistory", "HUB");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.GupAnterior).HasMaxLength(HUBOpportunityGupHistory.TamanhoMaximoGup);
        builder.Property(x => x.GupNovo).HasMaxLength(HUBOpportunityGupHistory.TamanhoMaximoGup).IsRequired();
        builder.Property(x => x.UsuarioAlteracaoGup).HasMaxLength(256).IsRequired();
        builder.Property(x => x.DataHoraAlteracao).IsRequired();
        builder.Property(x => x.StatusCadastroAlteracao).IsRequired();
        builder.Property(x => x.UsuarioValidacaoGup).HasMaxLength(256);
        builder.HasIndex(x => new { x.HUBOpportunityId, x.DataHoraAlteracao })
            .IsDescending(false, true)
            .HasDatabaseName("IX_HUBOpportunityGupHistory_Opportunity");
        builder.HasOne<HUBOpportunity>().WithMany().HasForeignKey(x => x.HUBOpportunityId).OnDelete(DeleteBehavior.NoAction);
    }
}
