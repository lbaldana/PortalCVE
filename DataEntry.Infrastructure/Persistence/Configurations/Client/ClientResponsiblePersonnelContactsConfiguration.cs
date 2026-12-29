using DataEntry.Client.Domain.Entities;
using DataEntry.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade ClientResponsiblePersonnelContacts - Contatos específicos do pessoal responsável pelo cliente
    /// </summary>
    public class ClientResponsiblePersonnelContactsConfiguration : IEntityTypeConfiguration<ClientResponsiblePersonnelContacts>
    {
        public void Configure(EntityTypeBuilder<ClientResponsiblePersonnelContacts> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("ClientResponsiblePersonnelContacts", "Client");
            
            // Chave primária
            builder.HasKey(p => p.ClientResponsiblePersonnelContactID);

            // ===== CONFIGURAÇÃO DAS CHAVES ESTRANGEIRAS =====
            builder.Property(p => p.ClientResponsiblePersonnelID)
                .IsRequired();

            builder.Property(p => p.ContactsTypeID)
                .IsRequired();

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES DE CONTATO ESPECÍFICAS =====
            builder.Property(p => p.ContactValue)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(p => p.Description)
                .HasMaxLength(500)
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

            // Relacionamento com ClientResponsiblePersonnel (N:1)
            builder.HasOne(p => p.ClientResponsiblePersonnel)
                .WithMany(crp => crp.ClientResponsiblePersonnelContacts)
                .HasForeignKey(p => p.ClientResponsiblePersonnelID)
                .OnDelete(DeleteBehavior.Cascade);

            // Relacionamento com ContactsTypes (N:1) - Cross-context
            builder.HasOne<ContactsType>()
                .WithMany()
                .HasForeignKey(p => p.ContactsTypeID)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== INDEXES PARA PERFORMANCE =====

            // Indexes para chaves estrangeiras
            builder.HasIndex(p => p.ClientResponsiblePersonnelID)
                .HasDatabaseName("IX_ClientResponsiblePersonnelContacts_ClientResponsiblePersonnelID");

            builder.HasIndex(p => p.ContactsTypeID)
                .HasDatabaseName("IX_ClientResponsiblePersonnelContacts_ContactsTypeID");

            // Index para status
            builder.HasIndex(p => p.IsActive)
                .HasDatabaseName("IX_ClientResponsiblePersonnelContacts_IsActive");

            // Index para valor do contato
            builder.HasIndex(p => p.ContactValue)
                .HasDatabaseName("IX_ClientResponsiblePersonnelContacts_ContactValue");

            // Indexes compostos para consultas específicas
            builder.HasIndex(p => new { p.ClientResponsiblePersonnelID, p.ContactsTypeID })
                .HasDatabaseName("IX_ClientResponsiblePersonnelContacts_ClientResponsiblePersonnelID_ContactsTypeID");

            builder.HasIndex(p => new { p.ClientResponsiblePersonnelID, p.IsActive })
                .HasDatabaseName("IX_ClientResponsiblePersonnelContacts_ClientResponsiblePersonnelID_IsActive");

            builder.HasIndex(p => new { p.ContactsTypeID, p.IsActive })
                .HasDatabaseName("IX_ClientResponsiblePersonnelContacts_ContactsTypeID_IsActive");

            // Indexes para auditoria
            builder.HasIndex(p => p.CreatedDate)
                .HasDatabaseName("IX_ClientResponsiblePersonnelContacts_CreatedDate");

            builder.HasIndex(p => p.ModifiedDate)
                .HasDatabaseName("IX_ClientResponsiblePersonnelContacts_ModifiedDate");
        }
    }
} 