using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    public class FaixaCepConfiguration : IEntityTypeConfiguration<FaixasCEP>
    {
        public void Configure(EntityTypeBuilder<FaixasCEP> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("faixas_cep_carga", "Client");

            builder.HasKey(x => x.IdFaixa);

            builder.Property(x => x.IdFaixa)
                .HasColumnName("idFaixas")
                .ValueGeneratedNever();

            builder.Property(x => x.UF)
                .HasColumnName("UF")
                .HasMaxLength(250)
                .IsUnicode(true)
                .IsRequired();

            builder.Property(x => x.Localidade)
                .HasColumnName("Localidade")
                .HasMaxLength(250)
                .IsUnicode(true)
                .IsRequired();

            builder.Property(x => x.CEP_Inicial)
                .HasColumnName("CEP_Inicial")
                .HasMaxLength(250)
                .IsUnicode(true)
                .IsRequired();

            builder.Property(x => x.CEP_Final)
                .HasColumnName("CEP_Final")
                .HasMaxLength(250)
                .IsUnicode(true)
                .IsRequired();

        }
    }
}
