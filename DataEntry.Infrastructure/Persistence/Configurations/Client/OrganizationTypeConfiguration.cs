using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade OrganizationType - Tipos de organização
    /// </summary>
    public class OrganizationTypeConfiguration : IEntityTypeConfiguration<OrganizationType>
    {
        public void Configure(EntityTypeBuilder<OrganizationType> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("OrganizationType", "Client");
            
            // Chave primária
            builder.HasKey(o => o.OrganizationTypeID);

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES DO TIPO DE ORGANIZAÇÃO =====
            builder.Property(o => o.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(o => o.Code)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(o => o.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DO STATUS E AUDITORIA =====
            builder.Property(o => o.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(o => o.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(o => o.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== INDEXES PARA PERFORMANCE =====

            // Index para código
            builder.HasIndex(o => o.Code)
                .HasDatabaseName("IX_OrganizationType_Code");

            // Index para nome
            builder.HasIndex(o => o.Name)
                .HasDatabaseName("IX_OrganizationType_Name");

            // Index para status
            builder.HasIndex(o => o.IsActive)
                .HasDatabaseName("IX_OrganizationType_IsActive");

            // Indexes compostos
            builder.HasIndex(o => new { o.Code, o.IsActive })
                .HasDatabaseName("IX_OrganizationType_Code_IsActive");

            builder.HasIndex(o => new { o.Name, o.IsActive })
                .HasDatabaseName("IX_OrganizationType_Name_IsActive");

            // Indexes para auditoria
            builder.HasIndex(o => o.CreatedDate)
                .HasDatabaseName("IX_OrganizationType_CreatedDate");

            builder.HasIndex(o => o.ModifiedDate)
                .HasDatabaseName("IX_OrganizationType_ModifiedDate");

            // ===== DADOS INICIAIS (SEED DATA) =====
            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new OrganizationType { OrganizationTypeID = 1, Name = "Sociedade Limitada", Code = "LTDA", Description = "Sociedade Empresarial Limitada", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new OrganizationType { OrganizationTypeID = 2, Name = "Sociedade Anônima", Code = "SA", Description = "Sociedade Anônima", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new OrganizationType { OrganizationTypeID = 3, Name = "Microempreendedor Individual", Code = "MEI", Description = "Microempreendedor Individual", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new OrganizationType { OrganizationTypeID = 4, Name = "Empresa Individual", Code = "EI", Description = "Empresa Individual de Responsabilidade Limitada", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new OrganizationType { OrganizationTypeID = 5, Name = "Cooperativa", Code = "COOP", Description = "Sociedade Cooperativa", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new OrganizationType { OrganizationTypeID = 6, Name = "Associação", Code = "ASSOC", Description = "Associação sem fins lucrativos", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new OrganizationType { OrganizationTypeID = 7, Name = "Fundação", Code = "FUND", Description = "Fundação privada", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new OrganizationType { OrganizationTypeID = 99, Name = "Outros", Code = "OTHER", Description = "Outros tipos de organização", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate }
            );
        }
    }
} 