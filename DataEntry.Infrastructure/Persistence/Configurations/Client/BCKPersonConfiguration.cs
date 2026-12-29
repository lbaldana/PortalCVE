using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade BCKPerson - Executivos do cliente que precisam de BCK
    /// </summary>
    public class BCKPersonConfiguration : IEntityTypeConfiguration<BCKPerson>
    {
        public void Configure(EntityTypeBuilder<BCKPerson> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("BCKPerson", "Client");
            
            // Chave primária
            builder.HasKey(bp => bp.BCKPersonID);

            // ===== CONFIGURAÇÃO DAS CHAVES ESTRANGEIRAS =====
            builder.Property(bp => bp.PersonID)
                .IsRequired();

            builder.Property(bp => bp.ClientID)
                .IsRequired();

            builder.Property(bp => bp.BCKPersonnelTypeId)
                .IsRequired();

            builder.Property(bp => bp.BCKId)
                .IsRequired();

            // ===== CONFIGURAÇÃO DO STATUS E AUDITORIA =====
            builder.Property(bp => bp.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(bp => bp.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(bp => bp.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== RELACIONAMENTOS =====

            // Relacionamento com Person (N:1)
            builder.HasOne(bp => bp.Person)
                .WithMany(p => p.BCKPeople)
                .HasForeignKey(bp => bp.PersonID)
                .OnDelete(DeleteBehavior.Cascade);

            // Relacionamento com BCK (N:1)
            builder.HasOne(b => b.BCK)
                .WithMany(c => c.BCKPeople)
                .HasForeignKey(bp => bp.BCKId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relacionamento com BCKPersonnelTypes (N:1)
            builder.HasOne(bp => bp.BCKPersonnelType)
                .WithMany()
                .HasForeignKey(bp => bp.BCKPersonnelTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com BCK (N:1) - Configurado apenas na BCKConfiguration

            // ===== INDEXES PARA PERFORMANCE =====

            // Indexes para chaves estrangeiras
            builder.HasIndex(bp => bp.PersonID)
                .HasDatabaseName("IX_BCKPerson_PersonID");

            builder.HasIndex(bp => bp.ClientID)
                .HasDatabaseName("IX_BCKPerson_ClientID");

            builder.HasIndex(bp => bp.BCKPersonnelTypeId)
                .HasDatabaseName("IX_BCKPerson_BCKPersonnelTypeId");

            builder.HasIndex(bp => bp.BCKId)
                .HasDatabaseName("IX_BCKPerson_BCKId");

            // Index para status
            builder.HasIndex(bp => bp.IsActive)
                .HasDatabaseName("IX_BCKPerson_IsActive");

            // Indexes compostos para consultas específicas
            builder.HasIndex(bp => new { bp.ClientID, bp.BCKPersonnelTypeId })
                .HasDatabaseName("IX_BCKPerson_ClientID_BCKPersonnelTypeId");

            builder.HasIndex(bp => new { bp.ClientID, bp.IsActive })
                .HasDatabaseName("IX_BCKPerson_ClientID_IsActive");

            builder.HasIndex(bp => new { bp.BCKId, bp.IsActive })
                .HasDatabaseName("IX_BCKPerson_BCKId_IsActive");

            builder.HasIndex(bp => new { bp.PersonID, bp.ClientID })
                .HasDatabaseName("IX_BCKPerson_PersonID_ClientID");

            // Indexes para auditoria
            builder.HasIndex(bp => bp.CreatedDate)
                .HasDatabaseName("IX_BCKPerson_CreatedDate");

            builder.HasIndex(bp => bp.ModifiedDate)
                .HasDatabaseName("IX_BCKPerson_ModifiedDate");
        }
    }
} 