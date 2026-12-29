
using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade Category - Categorias de clientes
    /// </summary>
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("Category", "Client");
            
            // Chave primária
            builder.HasKey(c => c.Id);

            // ===== CONFIGURAÇÃO DAS PROPRIEDADES BÁSICAS =====
            
            // Configuração do Id como auto-increment
            builder.Property(c => c.Id)
                .ValueGeneratedOnAdd();

            // Configuração do CategoryID como chave auxiliar obrigatória
            builder.Property(c => c.CategoryID)
                .IsRequired();

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES DA CATEGORIA =====
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(c => c.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(c => c.Code)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(c => c.CategoryCode)
                .HasMaxLength(20)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DAS CONFIGURAÇÕES =====
            builder.Property(c => c.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(c => c.SortKey)
                .IsRequired(false);

            builder.Property(c => c.Priority)
                .IsRequired(false);

            builder.Property(c => c.RelationshipFlag)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DA AUDITORIA =====
            builder.Property(c => c.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(c => c.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== INDEXES PARA PERFORMANCE =====

            // Index único para CategoryID (chave auxiliar)
            builder.HasIndex(c => c.CategoryID)
                .HasDatabaseName("IX_Category_CategoryID")
                .IsUnique();

            // Index para nome
            builder.HasIndex(c => c.Name)
                .HasDatabaseName("IX_Category_Name");

            // Index para código
            builder.HasIndex(c => c.Code)
                .HasDatabaseName("IX_Category_Code");

            // Index para CategoryCode
            builder.HasIndex(c => c.CategoryCode)
                .HasDatabaseName("IX_Category_CategoryCode");

            // Index para status
            builder.HasIndex(c => c.IsActive)
                .HasDatabaseName("IX_Category_IsActive");

            // Index para SortKey
            builder.HasIndex(c => c.SortKey)
                .HasDatabaseName("IX_Category_SortKey");

            // Index para Priority
            builder.HasIndex(c => c.Priority)
                .HasDatabaseName("IX_Category_Priority");

            // Index para RelationshipFlag
            builder.HasIndex(c => c.RelationshipFlag)
                .HasDatabaseName("IX_Category_RelationshipFlag");

            // Indexes compostos
            builder.HasIndex(c => new { c.CategoryCode, c.IsActive })
                .HasDatabaseName("IX_Category_CategoryCode_IsActive");

            builder.HasIndex(c => new { c.SortKey, c.IsActive })
                .HasDatabaseName("IX_Category_SortKey_IsActive");

            // ===== DADOS INICIAIS (SEED DATA) =====
            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new Category { Id = 1, CategoryID = 1, Name = "Audit Client", Description = "Audit Client", CategoryCode = "SCAC", IsActive = true, SortKey = 1, RelationshipFlag = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new Category { Id = 2, CategoryID = 2, Name = "Audit Target", Description = "Audit Target", CategoryCode = "SCAT", IsActive = true, SortKey = 2, RelationshipFlag = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new Category { Id = 3, CategoryID = 3, Name = "Relationship Client", Description = "Relationship Client", CategoryCode = "SCRC", IsActive = true, SortKey = 3, RelationshipFlag = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new Category { Id = 4, CategoryID = 4, Name = "Relationship Target", Description = "Relationship Target", CategoryCode = "SCRT", IsActive = true, SortKey = 4, RelationshipFlag = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new Category { Id = 5, CategoryID = 9, Name = "Others", Description = "Others", CategoryCode = "OUT", IsActive = true, SortKey = 9, RelationshipFlag = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new Category { Id = 6, CategoryID = 10, Name = "Audit Credential", Description = "Audit Credential", CategoryCode = "SCCC", IsActive = false, SortKey = 10, RelationshipFlag = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new Category { Id = 7, CategoryID = 11, Name = "Relationship Credential", Description = "Relationship Credential", CategoryCode = "SCCT", IsActive = false, SortKey = 11, RelationshipFlag = true, CreatedDate = seedDate, ModifiedDate = seedDate }
            );
        }
    }
}
