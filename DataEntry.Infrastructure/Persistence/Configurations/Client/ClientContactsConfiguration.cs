using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DataEntry.Identity.Domain.Entities;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade ClientContacts - Contatos dos clientes
    /// </summary>
    public class ClientContactsConfiguration : IEntityTypeConfiguration<ClientContacts>
    {
        public void Configure(EntityTypeBuilder<ClientContacts> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("ClientContacts", "Client");
            
            // Chave primária
            builder.HasKey(p => p.ClientContactID);

            // ===== CONFIGURAÇÃO DAS PROPRIEDADES BÁSICAS =====
            
            // Configuração do ClientContactID como auto-increment
            builder.Property(p => p.ClientContactID)
                .ValueGeneratedOnAdd();

            // Chaves estrangeiras
            builder.Property(p => p.ClientID)
                .IsRequired();

            builder.Property(p => p.ContactsTypeID)
                .IsRequired();

            // Informações de contato
            builder.Property(p => p.ContactValue)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Name)
                .HasMaxLength(255)
                .IsRequired(false);

            builder.Property(p => p.Phone)
              .HasMaxLength(255)
              .IsRequired(false);

            builder.Property(p => p.Email)
              .HasMaxLength(255)
              .IsRequired(false);

            builder.Property(p => p.Description)
              .HasMaxLength(500)
              .IsRequired(false);

            builder.Property(p => p.IsPrimary)
                .IsRequired()
                .HasDefaultValue(false);

            // Status
            builder.Property(p => p.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // ===== CONFIGURAÇÃO DA AUDITORIA =====
            builder.Property(p => p.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(p => p.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== RELACIONAMENTOS =====

            // Relacionamento com ClientInfo (N:1)
            builder.HasOne(p => p.Client)
                .WithMany(c => c.ClientContacts)
                .HasForeignKey(p => p.ClientID)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            // Relacionamento com ContactsTypes (N:1) - Cross-context
            builder.HasOne<ContactsType>()
                .WithMany()
                .HasForeignKey(p => p.ContactsTypeID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            // ===== INDEXES PARA PERFORMANCE =====

            // Indexes para campos de busca
            builder.HasIndex(p => p.ClientID)
                .HasDatabaseName("IX_ClientContacts_ClientID");

            builder.HasIndex(p => p.ContactsTypeID)
                .HasDatabaseName("IX_ClientContacts_ContactsTypeID");

            builder.HasIndex(p => p.ContactValue)
                .HasDatabaseName("IX_ClientContacts_ContactValue");

            builder.HasIndex(p => p.IsPrimary)
                .HasDatabaseName("IX_ClientContacts_IsPrimary");

            builder.HasIndex(p => p.IsActive)
                .HasDatabaseName("IX_ClientContacts_IsActive");

            // Índices compostos
            builder.HasIndex(p => new { p.ClientID, p.IsActive })
                .HasDatabaseName("IX_ClientContacts_ClientID_IsActive");

            builder.HasIndex(p => new { p.ClientID, p.IsPrimary })
                .HasDatabaseName("IX_ClientContacts_ClientID_IsPrimary");

            builder.HasIndex(p => new { p.ClientID, p.ContactsTypeID })
                .HasDatabaseName("IX_ClientContacts_ClientID_ContactsTypeID");

            // Índice único para contato principal por cliente
            builder.HasIndex(p => new { p.ClientID, p.IsPrimary })
                .HasDatabaseName("IX_ClientContacts_ClientID_IsPrimary_Unique")
                .IsUnique()
                .HasFilter("[IsPrimary] = 1");
        }
    }
}
