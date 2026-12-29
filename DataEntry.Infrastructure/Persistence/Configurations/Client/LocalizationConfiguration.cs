using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade Localization - Países e regiões
    /// </summary>
    public class LocalizationConfiguration : IEntityTypeConfiguration<Localization>
    {
        public void Configure(EntityTypeBuilder<Localization> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("Localization", "Client");
            
            // Chave primária
            builder.HasKey(l => l.LocalizationID);

            // ===== CONFIGURAÇÃO DAS PROPRIEDADES BÁSICAS =====
            
            // Configuração do LocalizationID como auto-increment
            builder.Property(l => l.LocalizationID)
                .ValueGeneratedOnAdd();

            // Configuração do RegionID como chave auxiliar obrigatória
            builder.Property(l => l.RegionID)
                .IsRequired();

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES DA LOCALIZAÇÃO =====
            builder.Property(l => l.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(l => l.IsoCode)
                .HasMaxLength(10)
                .IsRequired(false);

            builder.Property(l => l.RegionCode)
                .HasMaxLength(50)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DO STATUS E AUDITORIA =====
            builder.Property(l => l.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(l => l.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(l => l.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== INDEXES PARA PERFORMANCE =====

            // Index para código ISO
            builder.HasIndex(l => l.IsoCode)
                .HasDatabaseName("IX_Localization_IsoCode");

            // Index para código da região
            builder.HasIndex(l => l.RegionCode)
                .HasDatabaseName("IX_Localization_RegionCode");

            // Index único para RegionID (chave auxiliar)
            builder.HasIndex(l => l.RegionID)
                .HasDatabaseName("IX_Localization_RegionID")
                .IsUnique();

            // Index para nome
            builder.HasIndex(l => l.Name)
                .HasDatabaseName("IX_Localization_Name");

            // Index para status
            builder.HasIndex(l => l.IsActive)
                .HasDatabaseName("IX_Localization_IsActive");

            // Indexes compostos
            builder.HasIndex(l => new { l.IsoCode, l.IsActive })
                .HasDatabaseName("IX_Localization_IsoCode_IsActive");

            builder.HasIndex(l => new { l.RegionCode, l.IsActive })
                .HasDatabaseName("IX_Localization_RegionCode_IsActive");

            builder.HasIndex(l => new { l.RegionID, l.IsActive })
                .HasDatabaseName("IX_Localization_RegionID_IsActive");

            builder.HasIndex(l => new { l.Name, l.IsActive })
                .HasDatabaseName("IX_Localization_Name_IsActive");

            // Indexes para auditoria
            builder.HasIndex(l => l.CreatedDate)
                .HasDatabaseName("IX_Localization_CreatedDate");

            builder.HasIndex(l => l.ModifiedDate)
                .HasDatabaseName("IX_Localization_ModifiedDate");

            // ===== DADOS INICIAIS (SEED DATA) =====
            //var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            //builder.HasData(
            //    new Localization { LocalizationID = 1, Name = "Brasil", IsoCode = "BR", RegionCode = "AMERICA_DO_SUL", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 2, Name = "Argentina", IsoCode = "AR", RegionCode = "AMERICA_DO_SUL", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 3, Name = "Chile", IsoCode = "CL", RegionCode = "AMERICA_DO_SUL", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 4, Name = "Colômbia", IsoCode = "CO", RegionCode = "AMERICA_DO_SUL", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 5, Name = "Peru", IsoCode = "PE", RegionCode = "AMERICA_DO_SUL", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 6, Name = "Venezuela", IsoCode = "VE", RegionCode = "AMERICA_DO_SUL", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 7, Name = "Estados Unidos", IsoCode = "US", RegionCode = "AMERICA_DO_NORTE", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 8, Name = "Canadá", IsoCode = "CA", RegionCode = "AMERICA_DO_NORTE", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 9, Name = "México", IsoCode = "MX", RegionCode = "AMERICA_DO_NORTE", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 10, Name = "Reino Unido", IsoCode = "GB", RegionCode = "EUROPA", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 11, Name = "Alemanha", IsoCode = "DE", RegionCode = "EUROPA", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 12, Name = "França", IsoCode = "FR", RegionCode = "EUROPA", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 13, Name = "Itália", IsoCode = "IT", RegionCode = "EUROPA", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 14, Name = "Espanha", IsoCode = "ES", RegionCode = "EUROPA", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 15, Name = "Portugal", IsoCode = "PT", RegionCode = "EUROPA", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 16, Name = "China", IsoCode = "CN", RegionCode = "ASIA", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 17, Name = "Japão", IsoCode = "JP", RegionCode = "ASIA", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 18, Name = "Índia", IsoCode = "IN", RegionCode = "ASIA", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 19, Name = "Austrália", IsoCode = "AU", RegionCode = "OCEANIA", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate },
            //    new Localization { LocalizationID = 20, Name = "Nova Zelândia", IsoCode = "NZ", RegionCode = "OCEANIA", IsActive = true, CreatedDate = seedDate, ModifiedDate = seedDate }
            //);
        }
    }
} 