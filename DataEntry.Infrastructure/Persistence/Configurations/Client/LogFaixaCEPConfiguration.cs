using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da LogFaixaCEP
    /// </summary>
    public class LogFaixaCEPConfiguration : IEntityTypeConfiguration<LogFaixaCEP>
    {
        public void Configure(EntityTypeBuilder<LogFaixaCEP> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("LogFaixaCEP", "Client");

            // Chave primária
            builder.HasKey(b => b.Id);

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES DO NEGÓCIO =====
            builder.Property(b => b.DataHora)
                .IsRequired(false)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(b => b.Origem)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(b => b.CEPInformado)
               .HasMaxLength(20)
               .IsRequired(false);

            builder.Property(b => b.CEPAjustado)
               .HasMaxLength(20)
               .IsRequired(false);

            builder.Property(b => b.DocumentNumber)
                .IsRequired(false);
        }
    }
}
