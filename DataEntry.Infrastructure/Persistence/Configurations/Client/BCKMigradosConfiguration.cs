using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade BCK Migrados
    /// </summary>
    public class BCKMigradosConfiguration : IEntityTypeConfiguration<BCKMigrados>
    {
        public void Configure(EntityTypeBuilder<BCKMigrados> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("BCKMigrados", "Client");

            // Chave primária
            builder.HasKey(b => b.Id);

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES DO NEGÓCIO =====
            builder.Property(b => b.DocumentNumber)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(b => b.PersonName)
               .HasMaxLength(50)
               .IsRequired(false);

            builder.Property(b => b.DocumentNumberFomatted)
               .HasMaxLength(200)
               .IsRequired(false);

            builder.Property(b => b.GroupName)
            .HasMaxLength(50)
            .IsRequired(false);

            builder.Property(b => b.BCKFinalization_SN)
                .IsRequired(false);

            builder.Property(b => b.LastUpdate)
             .IsRequired(false);

          
        }
    }
}
