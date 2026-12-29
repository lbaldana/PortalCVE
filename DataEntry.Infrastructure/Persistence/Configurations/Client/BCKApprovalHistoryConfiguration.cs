using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade BCKApprovalHistory
    /// </summary>
    public class BCKApprovalHistoryConfiguration : IEntityTypeConfiguration<BCKApprovalHistory>
    {
        public void Configure(EntityTypeBuilder<BCKApprovalHistory> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("BCKApprovalHistory", "Client");

            // Chave primária
            builder.HasKey(b => b.BCKApprovalHistoryId);

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES DO NEGÓCIO =====
            builder.Property(b => b.ApprovalStatusId)
                .IsRequired();

            builder.Property(b => b.ReasonReject)
                .HasMaxLength(800)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DAS CHAVES ESTRANGEIRAS ====
            builder.Property(b => b.UserId)
                .IsRequired();

            builder.Property(b => b.BCKId)
               .IsRequired();

            // ===== CONFIGURAÇÃO DA AUDITORIA =====
            builder.Property(b => b.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== RELACIONAMENTOS =====

            // Relacionamento com BCK (N:1)
            // Relacionamento com User (N:1)
            builder.HasOne(b => b.User)
               .WithMany()
               .HasForeignKey(b => b.UserId)
               .OnDelete(DeleteBehavior.SetNull);

            // ===== INDEXES PARA PERFORMANCE =====

            // Index para chave estrangeira
            builder.HasIndex(b => b.UserId)
                .HasDatabaseName("IX_BCKApprovalHistory_UserId");

            builder.HasIndex(b => b.BCKId)
               .HasDatabaseName("IX_BCKApprovalHistory_BCKId");
            
        }
    }
}
