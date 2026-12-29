using DataEntry.Integration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Integration
{
    /// <summary>
    /// Configuração do Entity Framework para IntegrationControl
    /// </summary>
    public class IntegrationControlConfiguration : IEntityTypeConfiguration<IntegrationControl>
    {
        public void Configure(EntityTypeBuilder<IntegrationControl> builder)
        {
            // Tabela e Schema
            builder.ToTable("IntegrationControl", "Integration");

            // Chave Primária com Auto-Increment
            builder.HasKey(x => x.IntegrationControlID);
            builder.Property(x => x.IntegrationControlID)
                .ValueGeneratedOnAdd(); // Configura para auto-increment

            // Propriedades
            builder.Property(x => x.EntityName)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.ExternalKey)
                .HasMaxLength(255);

            builder.Property(x => x.SendStatusMessage)
                .HasMaxLength(1000);

            builder.Property(x => x.ReturnStatusMessage)
                .HasMaxLength(1000);

            builder.Property(x => x.Data)
                .HasColumnType("nvarchar(max)");

            // Relacionamentos
            builder.HasOne(x => x.EntityType)
                .WithMany(x => x.IntegrationControls)
                .HasForeignKey(x => x.EntityTypeID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.IntegrationType)
                .WithMany(x => x.IntegrationControls)
                .HasForeignKey(x => x.IntegrationTypeID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.IntegrationEvent)
                .WithMany(x => x.IntegrationControls)
                .HasForeignKey(x => x.IntegrationEventID)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento SendStatus (muitos para um)
            builder.HasOne(x => x.SendStatus)
                .WithMany(x => x.SendStatusControls)
                .HasForeignKey(x => x.SendStatusID)
                .HasPrincipalKey(x => x.StatusID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // Relacionamento ReturnStatus (muitos para um)
            builder.HasOne(x => x.ReturnStatus)
                .WithMany(x => x.ReturnStatusControls)
                .HasForeignKey(x => x.ReturnStatusID)
                .HasPrincipalKey(x => x.StatusID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // Índices para performance
            builder.HasIndex(x => x.EntityTypeID);
            builder.HasIndex(x => x.SourceEntityID);
            builder.HasIndex(x => x.IntegrationTypeID);
            builder.HasIndex(x => x.SendStatusID);
            builder.HasIndex(x => x.ReturnStatusID);
            builder.HasIndex(x => x.CreatedDate);
            builder.HasIndex(x => new { x.EntityTypeID, x.SourceEntityID });
        }
    }
} 