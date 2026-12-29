using DataEntry.Integration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Integration
{
    /// <summary>
    /// Configuração do Entity Framework para IntegrationEntityType
    /// </summary>
    public class IntegrationEntityTypeConfiguration : IEntityTypeConfiguration<IntegrationEntityType>
    {
        public void Configure(EntityTypeBuilder<IntegrationEntityType> builder)
        {
            // Tabela e Schema
            builder.ToTable("IntegrationEntityType", "Integration");

            // Chave Primária
            builder.HasKey(x => x.EntityTypeID);

            // Propriedades
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.TableName)
                .HasMaxLength(100);

            // Índices
            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.Name);

            builder.HasData(
            new IntegrationEntityType { EntityTypeID = 1, Name = "Cliente", Code = "CLIENT", Description = "Integração com Clientes", TableName = "Client", IsActive = true },
            new IntegrationEntityType { EntityTypeID = 2, Name = "Oportunidade", Code = "OPPORTUNITY", Description = "Integração com Oportunidades", TableName = "Opportunity", IsActive = true },
            new IntegrationEntityType { EntityTypeID = 3, Name = "Background Check", Code = "BCK", Description = "Integração com BCK", TableName = "BackgroundCheck", IsActive = true }
        );
        }
    }
} 