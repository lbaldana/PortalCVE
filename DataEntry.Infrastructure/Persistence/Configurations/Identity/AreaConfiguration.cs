using DataEntry.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Identity
{
    /// <summary>
    /// Configuração da entidade Area - Áreas da Deloitte
    /// </summary>
    public class AreaConfiguration : IEntityTypeConfiguration<Area>
    {
        public void Configure(EntityTypeBuilder<Area> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("Area", "Identity");
            
            // Chave primária
            builder.HasKey(p => p.AreaID);

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES BÁSICAS =====
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Code)
                .IsRequired()
                .HasMaxLength(50);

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

            // Relacionamento com User (1:N)
            builder.HasMany(p => p.Users)
                .WithOne(u => u.Area)
                .HasForeignKey(u => u.AreaID)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== INDEXES PARA PERFORMANCE =====

            // Indexes para informações básicas
            builder.HasIndex(p => p.Name)
                .HasDatabaseName("IX_Area_Name");

            builder.HasIndex(p => p.Code)
                .IsUnique()
                .HasDatabaseName("IX_Area_Code_Unique");

            // Index para status
            builder.HasIndex(p => p.IsActive)
                .HasDatabaseName("IX_Area_IsActive");

            // Indexes compostos para consultas específicas
            builder.HasIndex(p => new { p.Code, p.IsActive })
                .HasDatabaseName("IX_Area_Code_IsActive");

            builder.HasIndex(p => new { p.Name, p.IsActive })
                .HasDatabaseName("IX_Area_Name_IsActive");

            // Indexes para auditoria
            builder.HasIndex(p => p.CreatedDate)
                .HasDatabaseName("IX_Area_CreatedDate");

            builder.HasIndex(p => p.ModifiedDate)
                .HasDatabaseName("IX_Area_ModifiedDate");

            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new Area { AreaID = 1, Name = "T&T", Code = "01", Description = "T&T", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new Area { AreaID = 2, Name = "A&A", Code = "02", Description = "A&A", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new Area { AreaID = 3, Name = "T&L", Code = "03", Description = "T&L", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new Area { AreaID = 4, Name = "SRT", Code = "04", Description = "SRT", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new Area { AreaID = 5, Name = "T&L (BPS)", Code = "05", Description = "T&L (BPS)", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new Area { AreaID = 6, Name = "T&T (Cyber)", Code = "06", Description = "T&T (Cyber)", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
                new Area { AreaID = 7, Name = "ADM (Enabling Area)", Code = "07", Description = "ADM (Enabling Area)", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate }
            );
        }
    }
} 