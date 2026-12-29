using DataEntry.Client.Domain.Entities;
using DataEntry.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade PersonContacts - Contatos específicos da pessoa
    /// </summary>
    public class PersonContactsConfiguration : IEntityTypeConfiguration<PersonContacts>
    {
        public void Configure(EntityTypeBuilder<PersonContacts> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("PersonContacts", "Client");
            
            // Chave primária
            builder.HasKey(pc => pc.PersonContactID);

            // ===== CONFIGURAÇÃO DAS CHAVES ESTRANGEIRAS =====
            builder.Property(pc => pc.PersonID)
                .IsRequired();

            builder.Property(pc => pc.ContactsTypeID)
                .IsRequired();

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES DE CONTATO =====
            builder.Property(pc => pc.ContactValue)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(pc => pc.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DO STATUS E AUDITORIA =====
            builder.Property(pc => pc.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(pc => pc.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(pc => pc.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== RELACIONAMENTOS =====

            // Relacionamento com Person (N:1)
            builder.HasOne(pc => pc.Person)
                .WithMany(p => p.PersonContacts)
                .HasForeignKey(pc => pc.PersonID)
                .OnDelete(DeleteBehavior.Cascade);

            // Relacionamento com ContactsTypes (N:1) - Cross-context
            builder.HasOne<ContactsType>()
                .WithMany()
                .HasForeignKey(pc => pc.ContactsTypeID)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== INDEXES PARA PERFORMANCE =====

            // Indexes para chaves estrangeiras
            builder.HasIndex(pc => pc.PersonID)
                .HasDatabaseName("IX_PersonContacts_PersonID");

            builder.HasIndex(pc => pc.ContactsTypeID)
                .HasDatabaseName("IX_PersonContacts_ContactsTypeID");

            // Index para status
            builder.HasIndex(pc => pc.IsActive)
                .HasDatabaseName("IX_PersonContacts_IsActive");

            // Index para valor do contato
            builder.HasIndex(pc => pc.ContactValue)
                .HasDatabaseName("IX_PersonContacts_ContactValue");

            // Indexes compostos para consultas específicas
            builder.HasIndex(pc => new { pc.PersonID, pc.ContactsTypeID })
                .HasDatabaseName("IX_PersonContacts_PersonID_ContactsTypeID");

            builder.HasIndex(pc => new { pc.PersonID, pc.IsActive })
                .HasDatabaseName("IX_PersonContacts_PersonID_IsActive");

            builder.HasIndex(pc => new { pc.ContactsTypeID, pc.IsActive })
                .HasDatabaseName("IX_PersonContacts_ContactsTypeID_IsActive");

            // Indexes para auditoria
            builder.HasIndex(pc => pc.CreatedDate)
                .HasDatabaseName("IX_PersonContacts_CreatedDate");

            builder.HasIndex(pc => pc.ModifiedDate)
                .HasDatabaseName("IX_PersonContacts_ModifiedDate");
        }
    }
} 