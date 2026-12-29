using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade Person - Entidade central para dados pessoais
    /// </summary>
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("Person", "Client");
            
            // Chave primária
            builder.HasKey(p => p.PersonID);

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES PESSOAIS =====
            builder.Property(p => p.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.MiddleName)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(p => p.LastName)
                .HasMaxLength(100);

            builder.Property(p => p.DocumentNumber)
                .IsRequired()
                .HasMaxLength(20);

            // ===== CONFIGURAÇÃO DAS CHAVES ESTRANGEIRAS =====
            builder.Property(p => p.DocumentTypeID)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DO STATUS E AUDITORIA =====
            builder.Property(p => p.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(p => p.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(p => p.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== RELACIONAMENTOS =====

            // Relacionamento com DocumentsType (N:1) - Cross-context
            builder.HasOne<DataEntry.Identity.Domain.Entities.DocumentsType>()
                .WithMany()
                .HasForeignKey(p => p.DocumentTypeID)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com BCKPerson (1:N)
            builder.HasMany(p => p.BCKPeople)
                .WithOne(bp => bp.Person)
                .HasForeignKey(bp => bp.PersonID)
                .OnDelete(DeleteBehavior.Cascade);

            // Relacionamento com PersonContacts (1:N)
            builder.HasMany(p => p.PersonContacts)
                .WithOne(pc => pc.Person)
                .HasForeignKey(pc => pc.PersonID)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== INDEXES PARA PERFORMANCE =====

            // Index para documento (único)
            builder.HasIndex(p => p.DocumentNumber)
                .IsUnique()
                .HasDatabaseName("IX_Person_DocumentNumber");

            // Index para nome completo
            builder.HasIndex(p => new { p.FirstName, p.LastName })
                .HasDatabaseName("IX_Person_FirstName_LastName");

            // Index para tipo de documento
            builder.HasIndex(p => p.DocumentTypeID)
                .HasDatabaseName("IX_Person_DocumentTypeID");

            // Index para status
            builder.HasIndex(p => p.IsActive)
                .HasDatabaseName("IX_Person_IsActive");

            // Indexes para auditoria
            builder.HasIndex(p => p.CreatedDate)
                .HasDatabaseName("IX_Person_CreatedDate");

            builder.HasIndex(p => p.ModifiedDate)
                .HasDatabaseName("IX_Person_ModifiedDate");

            // Index composto para consultas por status e tipo de documento
            builder.HasIndex(p => new { p.IsActive, p.DocumentTypeID })
                .HasDatabaseName("IX_Person_IsActive_DocumentTypeID");
        }
    }
} 