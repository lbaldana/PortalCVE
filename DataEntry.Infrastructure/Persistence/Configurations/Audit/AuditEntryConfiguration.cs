using DataEntry.Audit.Domain.Entities;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Integration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Audit
{
    /// <summary>
    /// Configuração do Entity Framework para a entidade AuditEntry
    /// </summary>
    public class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
    {
        public void Configure(EntityTypeBuilder<AuditEntry> builder)
        {
            // Configuração da tabela
            builder.ToTable("AuditEntry", "Audit");

            // Chave primária
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            // Configuração das propriedades
            builder.Property(e => e.Action)
                .IsRequired()
                .HasConversion<string>(); // Converte o enum para string

            builder.Property(e => e.EntityName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.EntityId)
                .HasMaxLength(50);

            builder.Property(e => e.IntegrationControlID)
                .IsRequired(false);

            builder.Property(e => e.TableName)
                .IsRequired()
                .HasMaxLength(100);

            // Configuração dos campos JSON
            builder.Property(e => e.OldValues)
                .HasColumnType("nvarchar(max)");

            builder.Property(e => e.NewValues)
                .HasColumnType("nvarchar(max)");

            builder.Property(e => e.ChangedProperties)
                .HasColumnType("nvarchar(max)");

            // Configuração dos campos de usuário
            builder.Property(e => e.UserId)
                .HasMaxLength(50);

            builder.Property(e => e.UserName)
                .HasMaxLength(200);

            // Configuração do timestamp
            builder.Property(e => e.Timestamp)
                .IsRequired();

            // Configuração de informações adicionais
            builder.Property(e => e.AdditionalInfo)
                .HasMaxLength(1000);

            // Índices para melhor performance
            builder.HasIndex(e => e.EntityName);
            builder.HasIndex(e => e.Action);
            builder.HasIndex(e => e.Timestamp);
            builder.HasIndex(e => e.UserId);

            // Relacionamento com User (Identity bounded context)
            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .HasPrincipalKey(u => u.UserID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // Relacionamento com IntegrationControl (Integration bounded context)
            builder.HasOne<IntegrationControl>()
                .WithOne()
                .HasForeignKey<AuditEntry>(e => e.IntegrationControlID)
                .HasPrincipalKey<IntegrationControl>(ic => ic.IntegrationControlID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // EntityId é genérico e pode referenciar diferentes entidades
            // (Client, BCKPerson, etc.), então não configuramos FK específica
        }
    }
}