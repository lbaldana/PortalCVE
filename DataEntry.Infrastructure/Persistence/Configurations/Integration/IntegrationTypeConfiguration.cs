using DataEntry.Integration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Integration
{
    /// <summary>
    /// Configuração do Entity Framework para IntegrationType
    /// </summary>
    public class IntegrationTypeConfiguration : IEntityTypeConfiguration<IntegrationType>
    {
        public void Configure(EntityTypeBuilder<IntegrationType> builder)
        {
            // Tabela e Schema
            builder.ToTable("IntegrationType", "Integration");

            // Chave Primária
            builder.HasKey(x => x.IntegrationTypeID);

            // Propriedades
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.Endpoint)
                .HasMaxLength(500);

            // Índices
            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.Name);

            builder.HasData(
                new IntegrationType { IntegrationTypeID = 1, Name = "DRM", Code = "DRM", Description = "Integração com DRM", Endpoint = "https://api.drm", IsActive = true },
                new IntegrationType { IntegrationTypeID = 2, Name = "DCCS", Code = "DCCS", Description = "Integração com DCCS", Endpoint = "https://api.dccs", IsActive = true },
                new IntegrationType { IntegrationTypeID = 3, Name = "DESC", Code = "DESC", Description = "Integração com DESC", Endpoint = "https://api.desc", IsActive = true }, 
                new IntegrationType { IntegrationTypeID = 4, Name = "BCK", Code = "BCK", Description = "Integração com BCK", Endpoint = "https://api.bck", IsActive = true },
                new IntegrationType { IntegrationTypeID = 5, Name = "RPA", Code = "RPA", Description = "Integração com RPA", Endpoint = "https://api.rpa", IsActive = true },
                new IntegrationType { IntegrationTypeID = 6, Name = "CRM", Code = "CRM", Description = "Integração com CRM", Endpoint = "https://api.crm", IsActive = true }
            );
        }
    }
} 