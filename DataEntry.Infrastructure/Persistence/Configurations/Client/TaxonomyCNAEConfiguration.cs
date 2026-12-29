using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
        public class TaxonomyCNAEConfiguration : IEntityTypeConfiguration<TaxonomyCNAE>
        {
            public void Configure(EntityTypeBuilder<TaxonomyCNAE> builder)
            {
                // Tabela e Schema
                builder.ToTable("TaxonomyCNAE", "Client");

                // Chave primária
                builder.HasKey(t => t.Id);

                // Colunas
                builder.Property(t => t.Id)
                    .HasColumnName("Id")
                    .IsRequired();

                builder.Property(t => t.CodigoCNAE)
                    .HasColumnName("CodigoCNAE")
                    .IsRequired();

                builder.Property(t => t.DescricaoCNAE)
                    .HasColumnName("DescricaoCNAE")
                    .HasMaxLength(500); // ajustar conforme banco

                builder.Property(t => t.TaxonomiaRevisada)
                    .HasColumnName("TaxonomiaRevisada")
                    .HasMaxLength(500);

                builder.Property(t => t.AjustesEfetuados)
                    .HasColumnName("AjustesEfetuados")
                    .HasMaxLength(500);

                builder.Property(t => t.Industria)
                    .HasColumnName("Industria")
                    .HasMaxLength(200);

                builder.Property(t => t.Setor)
                    .HasColumnName("Setor")
                    .HasMaxLength(200);

                builder.Property(t => t.Segmento)
                    .HasColumnName("Segmento")
                    .HasMaxLength(200);

                builder.Property(t => t.Subsegmento)
                    .HasColumnName("Subsegmento")
                    .HasMaxLength(200);

                builder.Property(t => t.Nome)
                    .HasColumnName("Nome")
                    .HasMaxLength(200);

                builder.Property(x => x.FundoInvestimento)
                    .HasColumnName("FundoInvestimento")
                    .IsRequired();
        }
        }
    }
