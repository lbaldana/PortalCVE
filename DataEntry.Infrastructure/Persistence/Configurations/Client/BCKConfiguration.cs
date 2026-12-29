using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade BCK - Know Your Client
    /// </summary>
    public class BCKConfiguration : IEntityTypeConfiguration<BCK>
    {
        public void Configure(EntityTypeBuilder<BCK> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("BCK", "Client");
            
            // Chave primária
            builder.HasKey(b => b.BCKId);

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES DO NEGÓCIO =====
            builder.Property(b => b.Business)
                .HasMaxLength(1000)
                .IsRequired(false);

            builder.Property(b => b.LastUpdate)
              .IsRequired(false);

            builder.Property(b => b.BCKID_SN)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(b => b.BCKCreation_SN)
                .IsRequired(false);

            builder.Property(b => b.BCKFinalization_SN)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DAS CHAVES ESTRANGEIRAS =====
            builder.Property(b => b.BCKTypeId)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DA AUDITORIA =====
            builder.Property(b => b.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(b => b.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== RELACIONAMENTOS =====

            // Relacionamento com BCKTypes (N:1)
            builder.HasOne(b => b.BCKType)
                .WithMany()
                .HasForeignKey(b => b.BCKTypeId)
                .OnDelete(DeleteBehavior.SetNull);

            // Relacionamento com BCKPerson (1:N)
            builder.HasMany(b => b.BCKPeople)
                .WithOne(bp => bp.BCK)
                .HasForeignKey(bp => bp.BCKId)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== INDEXES PARA PERFORMANCE =====

            // Index para chave estrangeira
            builder.HasIndex(b => b.BCKTypeId)
                .HasDatabaseName("IX_BCK_BCKTypeId");

            // Index para business (para consultas por atividade)
            builder.HasIndex(b => b.Business)
                .HasDatabaseName("IX_BCK_Business");

            builder.HasIndex(p => p.ClientId)
                .HasDatabaseName("IX_BCK_ClientId");

            // Indexes para auditoria
            builder.HasIndex(b => b.CreatedDate)
                .HasDatabaseName("IX_BCK_CreatedDate");

            builder.HasIndex(b => b.ModifiedDate)
                .HasDatabaseName("IX_BCK_ModifiedDate");

            // Index composto para consultas específicas
            builder.HasIndex(b => new { b.BCKTypeId, b.CreatedDate })
                .HasDatabaseName("IX_BCK_BCKTypeId_CreatedDate");
        }
    }
} 