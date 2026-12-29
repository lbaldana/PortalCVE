using DataEntry.Client.Domain.Entities;
using DataEntry.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade ClientResponsiblePersonnel - Pessoal responsável pelo cliente
    /// </summary>
    public class ClientResponsiblePersonnelConfiguration : IEntityTypeConfiguration<ClientResponsiblePersonnel>
    {
        public void Configure(EntityTypeBuilder<ClientResponsiblePersonnel> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("ClientResponsiblePersonnel", "Client");
            
            // Chave primária
            builder.HasKey(p => p.ClientResponsiblePersonnelID);

            // ===== CONFIGURAÇÃO DAS CHAVES ESTRANGEIRAS =====
            builder.Property(p => p.ClientID)
                .IsRequired();

            builder.Property(p => p.UserID)
                .IsRequired();

            // ===== CONFIGURAÇÃO DO TIPO DE RESPONSABILIDADE =====
            builder.Property(p => p.ResponsibilityTypeID)
                .IsRequired();

            // ===== CONFIGURAÇÃO DO STATUS =====
            builder.Property(p => p.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // ===== CONFIGURAÇÃO DA AUDITORIA =====
            builder.Property(p => p.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(p => p.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== RELACIONAMENTOS =====

            // Relacionamento com Client (N:1)
            builder.HasOne(p => p.Client)
                .WithMany()
                .HasForeignKey(p => p.ClientID)
                .OnDelete(DeleteBehavior.Cascade);

            // Relacionamento com User (N:1) - Cross Context
            // Configuramos a FK mas sem navegação pois User está em outro contexto (Identity)
            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(p => p.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com ResponsibilityType (N:1)
            builder.HasOne(p => p.ResponsibilityType)
                .WithMany(rt => rt.ClientResponsiblePersonnel)
                .HasForeignKey(p => p.ResponsibilityTypeID)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com ClientResponsiblePersonnelContacts (1:N)
            builder.HasMany(p => p.ClientResponsiblePersonnelContacts)
                .WithOne(crpc => crpc.ClientResponsiblePersonnel)
                .HasForeignKey(crpc => crpc.ClientResponsiblePersonnelID)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== INDEXES PARA PERFORMANCE =====

            // Indexes para chaves estrangeiras
            builder.HasIndex(p => p.ClientID)
                .HasDatabaseName("IX_ClientResponsiblePersonnel_ClientID");

            builder.HasIndex(p => p.UserID)
                .HasDatabaseName("IX_ClientResponsiblePersonnel_UserID");

            // Index para tipo de responsabilidade
            builder.HasIndex(p => p.ResponsibilityTypeID)
                .HasDatabaseName("IX_ClientResponsiblePersonnel_ResponsibilityTypeID");

            // Index para status
            builder.HasIndex(p => p.IsActive)
                .HasDatabaseName("IX_ClientResponsiblePersonnel_IsActive");

            // Indexes compostos para consultas específicas
            builder.HasIndex(p => new { p.ClientID, p.UserID })
                .HasDatabaseName("IX_ClientResponsiblePersonnel_ClientID_UserID");

            builder.HasIndex(p => new { p.ClientID, p.ResponsibilityTypeID })
                .HasDatabaseName("IX_ClientResponsiblePersonnel_ClientID_ResponsibilityTypeID");

            builder.HasIndex(p => new { p.ClientID, p.IsActive })
                .HasDatabaseName("IX_ClientResponsiblePersonnel_ClientID_IsActive");

            // Indexes para auditoria
            builder.HasIndex(p => p.CreatedDate)
                .HasDatabaseName("IX_ClientResponsiblePersonnel_CreatedDate");

            builder.HasIndex(p => p.ModifiedDate)
                .HasDatabaseName("IX_ClientResponsiblePersonnel_ModifiedDate");
        }
    }
} 