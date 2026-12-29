using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade ResponsibilityType - Tipos de responsabilidade
    /// </summary>
    public class ResponsibilityTypeConfiguration : IEntityTypeConfiguration<ResponsibilityType>
    {
        public void Configure(EntityTypeBuilder<ResponsibilityType> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("ResponsibilityType", "Client");
            
            // Chave primária
            builder.HasKey(rt => rt.ResponsibilityTypeID);

            // ===== CONFIGURAÇÃO DOS CAMPOS =====
            builder.Property(rt => rt.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(rt => rt.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(rt => rt.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DO STATUS =====
            builder.Property(rt => rt.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // ===== CONFIGURAÇÃO DA AUDITORIA =====
            builder.Property(rt => rt.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(rt => rt.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== RELACIONAMENTOS =====

            // Relacionamento com ClientResponsiblePersonnel (1:N)
            builder.HasMany(rt => rt.ClientResponsiblePersonnel)
                .WithOne(crp => crp.ResponsibilityType)
                .HasForeignKey(crp => crp.ResponsibilityTypeID)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== INDEXES PARA PERFORMANCE =====

            // Index único para o código
            builder.HasIndex(rt => rt.Code)
                .IsUnique()
                .HasDatabaseName("IX_ResponsibilityType_Code_Unique");

            // Index para o nome
            builder.HasIndex(rt => rt.Name)
                .HasDatabaseName("IX_ResponsibilityType_Name");

            // Index para status
            builder.HasIndex(rt => rt.IsActive)
                .HasDatabaseName("IX_ResponsibilityType_IsActive");

            // Indexes para auditoria
            builder.HasIndex(rt => rt.CreatedDate)
                .HasDatabaseName("IX_ResponsibilityType_CreatedDate");

            builder.HasIndex(rt => rt.ModifiedDate)
                .HasDatabaseName("IX_ResponsibilityType_ModifiedDate");
            
            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            //builder.HasData(
            //    new ResponsibilityType { ResponsibilityTypeID = 1, Name = "LCSP", Code = "LCSP", Description = "LCSP", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new ResponsibilityType { ResponsibilityTypeID = 2, Name = "Client Lead", Code = "CL", Description = "Client Lead", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new ResponsibilityType { ResponsibilityTypeID = 3, Name = "Client Risk", Code = "CR", Description = "Client Risk", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new ResponsibilityType { ResponsibilityTypeID = 4, Name = "Company Ownership 1", Code = "CO1", Description = "Company Ownership 1", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new ResponsibilityType { ResponsibilityTypeID = 5, Name = "Company Ownership 2", Code = "CO2", Description = "Company Ownership 2", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new ResponsibilityType { ResponsibilityTypeID = 6, Name = "Company Ownership 3", Code = "CO3", Description = "Company Ownership 3", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new ResponsibilityType { ResponsibilityTypeID = 7, Name = "First Check", Code = "FC", Description = "First Check", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new ResponsibilityType { ResponsibilityTypeID = 8, Name = "Partner", Code = "P", Description = "Partner", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new ResponsibilityType { ResponsibilityTypeID = 9, Name = "Reviewing Partner", Code = "RP", Description = "Reviewing Partner", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new ResponsibilityType { ResponsibilityTypeID = 10, Name = "Risk G or M - BR", Code = "RGM-BRL", Description = "Risk G or M - BRL", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new ResponsibilityType { ResponsibilityTypeID = 11, Name = "Risk M - BL", Code = "RM-BL", Description = "Risk M - BL", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new ResponsibilityType { ResponsibilityTypeID = 12, Name = "Risk M - CRO", Code = "RM-CRO", Description = "Risk M - CRO", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new ResponsibilityType { ResponsibilityTypeID = 13, Name = "Account Manager", Code = "AM", Description = "Account Manager", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate }
            //);
        }
    }
} 