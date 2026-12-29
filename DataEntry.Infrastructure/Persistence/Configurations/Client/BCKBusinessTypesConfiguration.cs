using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade BCKBusinessTypes - Tipos de Business do BCK
    /// </summary>
    public class BCKBusinessTypesConfiguration : IEntityTypeConfiguration<BCKBusinessTypes>
    {
        public void Configure(EntityTypeBuilder<BCKBusinessTypes> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("BCKBusinessType", "Client");

            // Chave primária
            builder.HasKey(x => x.BCKBusinessTypeId);
            builder.Property(x => x.BCKBusinessTypeId)
                .HasColumnName("BCKBusinessTypeId")
                .ValueGeneratedOnAdd();

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES BÁSICAS =====
            builder.Property(x => x.Business)
                .HasColumnName("Business")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.Code)
                .HasColumnName("Code")
                .IsRequired();


            // ===== CONFIGURAÇÃO DE AUDITORIA =====
            builder.Property(x => x.CreatedDate)
                .HasColumnName("CreatedDate")
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== RELACIONAMENTOS =====


            // ===== INDEXES PARA PERFORMANCE =====
            builder.HasIndex(x => x.Business)
                .IsUnique()
                .HasDatabaseName("UQ_BCKBusinessType_Business");
           
        }
    }
}
