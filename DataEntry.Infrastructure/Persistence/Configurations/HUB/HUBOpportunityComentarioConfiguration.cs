using DataEntry.Opportunity.Domain.Entities.HUB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.HUB;

public class HUBOpportunityComentarioConfiguration : IEntityTypeConfiguration<HUBOpportunityComentario>
{
    public void Configure(EntityTypeBuilder<HUBOpportunityComentario> builder)
    {
        builder.ToTable("HUBOpportunityComentario", "HUB");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Comentario).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.CriadoPorEmail).HasMaxLength(256).IsRequired();
        builder.Property(x => x.CriadoPorNome).HasMaxLength(256);
        builder.Property(x => x.DataCriacao).IsRequired();
        builder.HasOne<HUBOpportunity>().WithMany().HasForeignKey(x => x.HUBOpportunityId).OnDelete(DeleteBehavior.NoAction);
    }
}
