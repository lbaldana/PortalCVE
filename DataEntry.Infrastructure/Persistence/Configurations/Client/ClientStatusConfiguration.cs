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
    public class ClientStatusConfiguration : IEntityTypeConfiguration<ClientStatus>
    {
        public void Configure(EntityTypeBuilder<ClientStatus> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("ClientStatus", "Client");
            
            // Chave primária
            builder.HasKey(p => p.ClientStatusID);

            // ===== CONFIGURAÇÃO DAS PROPRIEDADES BÁSICAS =====
            
            // Configuração do ClientStatusID como auto-increment
            builder.Property(p => p.ClientStatusID)
                .ValueGeneratedOnAdd();

            // Informações do status
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(p => p.Color)
                .HasMaxLength(7)
                .IsRequired(false);

            builder.Property(p => p.Icon)
                .HasMaxLength(50)
                .IsRequired(false);

            // Configurações do status
            builder.Property(p => p.AllowEdit)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(p => p.AllowDelete)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(p => p.IsFinal)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(p => p.SortOrder)
                .IsRequired()
                .HasDefaultValue(0);

            // Status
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

            // Relacionamento com ClientInfo (1:N)
            builder.HasMany(p => p.Clients)
                .WithOne(c => c.Status)
                .HasForeignKey(c => c.StatusID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // ===== INDEXES PARA PERFORMANCE =====

            // Indexes para campos de busca
            builder.HasIndex(p => p.Code)
                .HasDatabaseName("IX_ClientStatus_Code")
                .IsUnique();

            builder.HasIndex(p => p.Name)
                .HasDatabaseName("IX_ClientStatus_Name");

            builder.HasIndex(p => p.IsActive)
                .HasDatabaseName("IX_ClientStatus_IsActive");

            builder.HasIndex(p => p.SortOrder)
                .HasDatabaseName("IX_ClientStatus_SortOrder");

            // Índices compostos
            builder.HasIndex(p => new { p.IsActive, p.SortOrder })
                .HasDatabaseName("IX_ClientStatus_IsActive_SortOrder");

            builder.HasIndex(p => new { p.Code, p.IsActive })
                .HasDatabaseName("IX_ClientStatus_Code_IsActive");

            // ===== DADOS PADRÃO =====
            
            // Inserir status padrão se não existirem
            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new ClientStatus
                {
                    ClientStatusID = 1,
                    Name = "Rascunho",
                    Code = "DRAFT",
                    Description = "Cliente em Rascunho - Dados Incompletos",
                    Color = "#6C757D",
                    Icon = "edit",
                    AllowEdit = true,
                    AllowDelete = true,
                    IsFinal = false,
                    SortOrder = 1,
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new ClientStatus
                {
                    ClientStatusID = 2,
                    Name = "Pendente (Central de Cadastro)",
                    Code = "PENDENTE_CENTRAL_CADASTRO",
                    Description = "Aguardando aprovação da central de cadastro",
                    Color = "#FFC107",
                    Icon = "pending",
                    AllowEdit = false,
                    AllowDelete = false,
                    IsFinal = false,
                    SortOrder = 2,
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new ClientStatus
                {
                    ClientStatusID = 3,
                    Name = "Em Análise",
                    Code = "EM_ANALISE",
                    Description = "Cliente em processo de Análise",
                    Color = "#17A2B8",
                    Icon = "review",
                    AllowEdit = false,
                    AllowDelete = false,
                    IsFinal = false,
                    SortOrder = 3,
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new ClientStatus
                {
                    ClientStatusID = 4,
                    Name = "Validado (Central de Cadastro)",
                    Code = "VALIDADO",
                    Description = "Cliente Validado",
                    Color = "#28A745",
                    Icon = "check",
                    AllowEdit = true,
                    AllowDelete = true,
                    IsFinal = false,
                    SortOrder = 4,
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new ClientStatus
                {
                    ClientStatusID = 5,
                    Name = "Cadastrado",
                    Code = "CADASTRADO",
                    Description = "Cliente Cadastrado",
                    Color = "#28A745",
                    Icon = "check",
                    AllowEdit = true,
                    AllowDelete = true,
                    IsFinal = false,
                    SortOrder = 5,
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new ClientStatus
                {
                    ClientStatusID = 6,
                    Name = "Análise de Risco",
                    Code = "ANALISE_RISCO",
                    Description = "Cliente em Análise de Risco",
                    Color = "#17A2B8",
                    Icon = "review",
                    AllowEdit = false,
                    AllowDelete = false,
                    IsFinal = false,
                    SortOrder = 6,
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                 new ClientStatus
                 {
                     ClientStatusID = 7,
                     Name = "Finalizado",
                     Code = "FINALIZADO",
                     Description = "Cliente Finalizado",
                     Color = "#f44336",
                     Icon = "check",
                     AllowEdit = true,
                     AllowDelete = true,
                     IsFinal = false,
                     SortOrder = 7,
                     IsActive = true,
                     CreatedDate = seedDate,
                     ModifiedDate = seedDate
                 },
                 new ClientStatus
                 {
                     ClientStatusID = 8,
                     Name = "Descartado",
                     Code = "DESCARTADO",
                     Description = "Cadastro do Cliente foi descartado",
                     Color = "#DC3545",
                     Icon = "cancel",
                     AllowEdit = false,
                     AllowDelete = false,
                     IsFinal = true,
                     SortOrder = 8,
                     IsActive = false,
                     CreatedDate = seedDate,
                     ModifiedDate = seedDate
                 }
            );
        }
    }
}
