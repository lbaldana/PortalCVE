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
    public class BusinessGroupSAPConfiguration : IEntityTypeConfiguration<BusinessGroupSAP>
    {
        public void Configure(EntityTypeBuilder<BusinessGroupSAP> builder)
        {
            // Tabela e Schema
            builder.ToTable("BusinessGroupSAP", "Client");

            // Chave primária
            builder.HasKey(t => t.Id);

            // Colunas
            builder.Property(t => t.Id)
                .HasColumnName("Id")
                .IsRequired();

            builder.Property(t => t.YcsGrupoEmprCod)
                    .HasColumnName("YcsGrupoEmprCod")
                    .IsRequired();

            builder.Property(t => t.Grupo)
                    .HasColumnName("Grupo")
                    .HasMaxLength(600); // ajustar conforme banco
        }
    }
}
