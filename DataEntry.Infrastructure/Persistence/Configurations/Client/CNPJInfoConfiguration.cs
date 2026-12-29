using DataEntry.Client.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Drawing;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade ClientStatus - Status dos clientes
    /// </summary>
    public class CNPJInfoConfiguration : IEntityTypeConfiguration<CNPJInfo>
    {
        public void Configure(EntityTypeBuilder<CNPJInfo> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("CNPJInfo", "Client");

            // Chave primária
            builder.HasKey(p => p.Id);


        }
    }
}
