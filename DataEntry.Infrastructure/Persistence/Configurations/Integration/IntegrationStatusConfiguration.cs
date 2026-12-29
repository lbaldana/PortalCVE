using DataEntry.Integration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Integration
{
    /// <summary>
    /// Configuração do Entity Framework para IntegrationStatus
    /// </summary>
    public class IntegrationStatusConfiguration : IEntityTypeConfiguration<IntegrationStatus>
    {
        public void Configure(EntityTypeBuilder<IntegrationStatus> builder)
        {
            // Tabela e Schema
            builder.ToTable("IntegrationStatus", "Integration");

            // Chave Primária
            builder.HasKey(x => x.StatusID);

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
            builder.HasIndex(x => x.IsSuccess);

            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new IntegrationStatus { StatusID = 1, Name = "Aceito", Code = "ACCEPTED", Description = "Integração aceita", IsSuccess = true, IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new IntegrationStatus { StatusID = 2, Name = "Conflito", Code = "CONFLICT", Description = "Integração com conflito", IsSuccess = false, IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new IntegrationStatus { StatusID = 3, Name = "Rejeitado", Code = "REJECTED", Description = "Integração rejeitada", IsSuccess = false, IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new IntegrationStatus { StatusID = 4, Name = "Pendente", Code = "PENDING", Description = "Integração pendente", IsSuccess = false, IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new IntegrationStatus { StatusID = 5, Name = "Em revisão", Code = "UNDER_REVIEW", Description = "Integração em revisão", IsSuccess = false, IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new IntegrationStatus { StatusID = 6, Name = "Falha", Code = "FAILED", Description = "Integração com falha", IsSuccess = false, IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new IntegrationStatus { StatusID = 7, Name = "Cancelado", Code = "CANCELLED", Description = "Integração cancelada", IsSuccess = false, IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate }
            );
        }
    }
} 