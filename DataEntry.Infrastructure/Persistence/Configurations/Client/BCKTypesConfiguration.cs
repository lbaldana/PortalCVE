using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade BCKTypes - Tipos de BCK
    /// </summary>
    public class BCKTypesConfiguration : IEntityTypeConfiguration<BCKTypes>
    {
        public void Configure(EntityTypeBuilder<BCKTypes> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("BCKTypes", "Client");
            
            // Chave primária
            builder.HasKey(x => x.BCKTypeId);
            builder.Property(x => x.BCKTypeId)
                .HasColumnName("BCKTypeId")
                .ValueGeneratedOnAdd();

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES BÁSICAS =====
            builder.Property(x => x.Name)
                .HasColumnName("Name")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Code)
                .HasColumnName("Code")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasColumnName("Description")
                .HasMaxLength(500)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DO STATUS E AUDITORIA =====
            builder.Property(x => x.IsActive)
                .HasColumnName("IsActive")
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(x => x.CreatedDate)
                .HasColumnName("CreatedDate")
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.ModifiedDate)
                .HasColumnName("ModifiedDate")
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== RELACIONAMENTOS =====
            // Relacionamento com BCK (1:N)
            builder.HasMany(x => x.BCKs)
                .WithOne(x => x.BCKType)
                .HasForeignKey(x => x.BCKTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== INDEXES PARA PERFORMANCE =====
            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("IX_BCKTypes_Code");
                
            builder.HasIndex(x => x.IsActive)
                .HasDatabaseName("IX_BCKTypes_IsActive");

            // ===== DADOS INICIAIS =====
            // Baseado no diagrama ER - Tipos de BCK: Auditoria e Não Auditoria
            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new BCKTypes
                {
                    BCKTypeId = 1,
                    Name = "Auditoria",
                    Code = "AUDIT",
                    Description = "Background Check para clientes de auditoria",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKTypes
                {
                    BCKTypeId = 2,
                    Name = "Não Auditoria",
                    Code = "NON_AUDIT",
                    Description = "Background Check para clientes que não são de auditoria",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                }
            );
        }
    }
} 