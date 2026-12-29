using DataEntry.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Identity
{
    /// <summary>
    /// Configuração da entidade ContactsTypes - Tipos de contato padronizados
    /// </summary>
    public class ContactsTypeConfiguration : IEntityTypeConfiguration<ContactsType>
    {
        public void Configure(EntityTypeBuilder<ContactsType> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("ContactsTypes", "Identity");
            
            // Chave primária
            builder.HasKey(c => c.ContactsTypeID);

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES DO TIPO DE CONTATO =====
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DO STATUS E AUDITORIA =====
            builder.Property(c => c.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(c => c.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(c => c.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== INDEXES PARA PERFORMANCE =====

            // Index para código (único)
            builder.HasIndex(c => c.Code)
                .IsUnique()
                .HasDatabaseName("IX_ContactsTypes_Code");

            // Index para nome
            builder.HasIndex(c => c.Name)
                .HasDatabaseName("IX_ContactsTypes_Name");

            // Index para status
            builder.HasIndex(c => c.IsActive)
                .HasDatabaseName("IX_ContactsTypes_IsActive");

            // Indexes compostos
            builder.HasIndex(c => new { c.Code, c.IsActive })
                .HasDatabaseName("IX_ContactsTypes_Code_IsActive");

            builder.HasIndex(c => new { c.Name, c.IsActive })
                .HasDatabaseName("IX_ContactsTypes_Name_IsActive");

            // Indexes para auditoria
            builder.HasIndex(c => c.CreatedDate)
                .HasDatabaseName("IX_ContactsTypes_CreatedDate");

            builder.HasIndex(c => c.ModifiedDate)
                .HasDatabaseName("IX_ContactsTypes_ModifiedDate");

            // ===== DADOS INICIAIS (SEED DATA) =====
            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new ContactsType
                {
                    ContactsTypeID = 1,
                    Code = "WEBSITE",
                    Name = "Website",
                    Description = "Site oficial da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new ContactsType
                {
                    ContactsTypeID = 2,
                    Code = "PHONE",
                    Name = "Telefone",
                    Description = "Número de telefone comercial",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new ContactsType
                {
                    ContactsTypeID = 3,
                    Code = "EMAIL",
                    Name = "Email",
                    Description = "Endereço de email corporativo",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new ContactsType
                {
                    ContactsTypeID = 4,
                    Code = "WHATSAPP",
                    Name = "WhatsApp",
                    Description = "Número do WhatsApp comercial",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new ContactsType
                {
                    ContactsTypeID = 5,
                    Code = "LINKEDIN",
                    Name = "LinkedIn",
                    Description = "Perfil do LinkedIn corporativo",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new ContactsType
                {
                    ContactsTypeID = 6,
                    Code = "CELLPHONE",
                    Name = "Celular",
                    Description = "Número de celular pessoal",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                }   
            );
        }
    }
} 