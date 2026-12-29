using DataEntry.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Identity
{
    /// <summary>
    /// Configuração da entidade DocumentsType - Tipos de documentos de identificação
    /// </summary>
    public class DocumentsTypeConfiguration : IEntityTypeConfiguration<DocumentsType>
    {
        public void Configure(EntityTypeBuilder<DocumentsType> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("DocumentsType", "Identity");
            
            // Chave primária
            builder.HasKey(dt => dt.DocumentTypeID);

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES BÁSICAS =====
            builder.Property(dt => dt.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(dt => dt.Code)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(dt => dt.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DO STATUS E AUDITORIA =====
            builder.Property(dt => dt.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(dt => dt.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(dt => dt.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== INDEXES PARA PERFORMANCE =====

            // Index para código (único)
            builder.HasIndex(dt => dt.Code)
                .IsUnique()
                .HasDatabaseName("IX_DocumentsType_Code");

            // Index para nome
            builder.HasIndex(dt => dt.Name)
                .HasDatabaseName("IX_DocumentsType_Name");

            // Index para status
            builder.HasIndex(dt => dt.IsActive)
                .HasDatabaseName("IX_DocumentsType_IsActive");

            // Indexes para auditoria
            builder.HasIndex(dt => dt.CreatedDate)
                .HasDatabaseName("IX_DocumentsType_CreatedDate");

            builder.HasIndex(dt => dt.ModifiedDate)
                .HasDatabaseName("IX_DocumentsType_ModifiedDate");

            // ===== DADOS INICIAIS =====
            // Baseado no diagrama ER - Tipos de documento: CPF, CNPJ, NIF
            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new DocumentsType
                {
                    DocumentTypeID = 1,
                    Name = "CPF",
                    Code = "CPF",
                    Description = "Cadastro de Pessoa Física - Documento brasileiro",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new DocumentsType
                {
                    DocumentTypeID = 2,
                    Name = "CNPJ",
                    Code = "CNPJ",
                    Description = "Cadastro Nacional da Pessoa Jurídica - Documento brasileiro",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new DocumentsType
                {
                    DocumentTypeID = 3,
                    Name = "NIF",
                    Code = "NIF",
                    Description = "Número de Identificação Fiscal - Documento português",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new DocumentsType
                {
                    DocumentTypeID = 4,
                    Name = "Não Aplicável",
                    Code = "NA",
                    Description = "Tipo de documento utilizado quando nenhum documento é aplicável ao caso.",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                }
            );
        }
    }
} 