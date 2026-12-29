using DataEntry.Opportunity.Domain.Entities.HUB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.HUB;

public class HUBOpportunityAnexoCategoriaConfiguration : IEntityTypeConfiguration<HUBOpportunityAnexoCategoria>
{
    public void Configure(EntityTypeBuilder<HUBOpportunityAnexoCategoria> builder)
    {
        builder.ToTable("HUBOpportunityAnexoCategoria", "HUB");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Codigo).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Nome).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Aba).HasMaxLength(30);
    }
}

public class HUBOpportunityAnexoConfiguration : IEntityTypeConfiguration<HUBOpportunityAnexo>
{
    public void Configure(EntityTypeBuilder<HUBOpportunityAnexo> builder)
    {
        builder.ToTable("HUBOpportunityAnexo", "HUB");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Provedor).HasMaxLength(30).IsRequired();
        builder.Property(x => x.NomeArquivoOriginal).HasMaxLength(255).IsRequired();
        builder.Property(x => x.ContentType).HasMaxLength(255);
        builder.Property(x => x.HashSha256).HasMaxLength(32);
        builder.Property(x => x.IdArquivoExterno).HasMaxLength(400);
        builder.Property(x => x.CriadoPorEmail).HasMaxLength(255).IsRequired();
        builder.Property(x => x.ModificadoPorEmail).HasMaxLength(255);
        builder.Property(x => x.CreatedDate).IsRequired();
        builder.Property(x => x.ModifiedDate).IsRequired(false);
    }
}

public class HUBOpportunityAnexoConteudoConfiguration : IEntityTypeConfiguration<HUBOpportunityAnexoConteudo>
{
    public void Configure(EntityTypeBuilder<HUBOpportunityAnexoConteudo> builder)
    {
        builder.ToTable("HUBOpportunityAnexoConteudo", "HUB");
        builder.HasKey(x => x.AnexoId);
        builder.Property(x => x.AnexoId).ValueGeneratedNever();
        builder.Property(x => x.Conteudo).IsRequired();
        builder.Property(x => x.CreatedDate).IsRequired();
    }
}
