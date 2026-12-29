using DataEntry.Integration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Integration
{
    /// <summary>
    /// Configuração do Entity Framework para IntegrationEvent
    /// </summary>
    public class IntegrationEventConfiguration : IEntityTypeConfiguration<IntegrationEvent>
    {
        public void Configure(EntityTypeBuilder<IntegrationEvent> builder)
        {
            // Tabela e Schema
            builder.ToTable("IntegrationEvent", "Integration");

            // Chave Primária
            builder.HasKey(x => x.IntegrationEventID);

            // Propriedades
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            // Índices
            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.Name);

            builder.HasData(
                new IntegrationEvent { IntegrationEventID = 1, Name = "Cadastro", Code = "CREATE", Description = "Integração com Cadastro" },
                new IntegrationEvent { IntegrationEventID = 2, Name = "Atualização", Code = "UPDATE", Description = "Integração com Atualização" },
                new IntegrationEvent { IntegrationEventID = 3, Name = "Exclusão", Code = "DELETE", Description = "Integração com Exclusão" },
                new IntegrationEvent { IntegrationEventID = 4, Name = "Validação", Code = "VALIDATE", Description = "Integração com Validação" }
            );
        }
    }
} 