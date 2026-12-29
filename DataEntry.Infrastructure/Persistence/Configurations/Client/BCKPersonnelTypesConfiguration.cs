using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade BCKPersonnelTypes - Tipos de pessoal do BCK
    /// </summary>
    public class BCKPersonnelTypesConfiguration : IEntityTypeConfiguration<BCKPersonnelTypes>
    {
        public void Configure(EntityTypeBuilder<BCKPersonnelTypes> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("BCKPersonnelTypes", "Client");
            
            // Chave primária
            builder.HasKey(x => x.BCKPersonnelTypeId);
            builder.Property(x => x.BCKPersonnelTypeId)
                .HasColumnName("BCKPersonnelTypeId")
                .ValueGeneratedOnAdd();

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES BÁSICAS =====
            builder.Property(x => x.Name)
                .HasColumnName("Name")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Code)
                .HasColumnName("Code")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasColumnName("Description")
                .HasMaxLength(500)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DO STATUS E AUDITORIA =====
            builder.Property(x => x.IsActive)
                .HasColumnName("IsActive")
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(x => x.CreatedDate)
                .HasColumnName("CreatedDate")
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.ModifiedDate)
                .HasColumnName("ModifiedDate")
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== RELACIONAMENTOS =====
            // Relacionamento com BCKPerson (1:N)
            builder.HasMany(x => x.BCKPeople)
                .WithOne(x => x.BCKPersonnelType)
                .HasForeignKey(x => x.BCKPersonnelTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== INDEXES PARA PERFORMANCE =====
            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("IX_BCKPersonnelTypes_Code");
                
            builder.HasIndex(x => x.IsActive)
                .HasDatabaseName("IX_BCKPersonnelTypes_IsActive");

            // ===== DADOS INICIAIS =====
            // Baseado no diagrama ER - Executivos que precisam de Background Check
            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 1,
                    Name = "Chief Executive Officer",
                    Code = "CEO",
                    Description = "Diretor Executivo - Responsável pela gestão geral da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 2,
                    Name = "Chief Financial Officer",
                    Code = "CFO",
                    Description = "Diretor Financeiro - Responsável pela gestão financeira da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 3,
                    Name = "Chief Information Officer",
                    Code = "CIO",
                    Description = "Diretor de Tecnologia da Informação - Responsável pela TI da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 4,
                    Name = "Chief Operating Officer",
                    Code = "COO",
                    Description = "Diretor de Operações - Responsável pelas operações da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 5,
                    Name = "Presidente do Conselho de Administração",
                    Code = "PRES_CONS_ADM",
                    Description = "Presidente do Conselho de Administração da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 6,
                    Name = "Conselheiro do Conselho de Administração",
                    Code = "CONS_CONS_ADM",
                    Description = "Conselheiro do Conselho de Administração da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 7,
                    Name = "Presidente do Conselho Fiscal",
                    Code = "PRES_CONS_FISCAL",
                    Description = "Presidente do Conselho Fiscal da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 8,
                    Name = "Administrador do Conselho Fiscal",
                    Code = "ADM_CONS_FISCAL",
                    Description = "Administrador do Conselho Fiscal da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 9,
                    Name = "Presidente do Comitê de Auditoria",
                    Code = "PRES_COM_AUD",
                    Description = "Presidente do Comitê de Auditoria da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 10,
                    Name = "Conselheiro do Comitê de Auditoria",
                    Code = "CONS_COM_AUD",
                    Description = "Conselheiro do Comitê de Auditoria da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 11,
                    Name = "Administrador",
                    Code = "ADMIN",
                    Description = "Administrador da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 12,
                    Name = "Sócio",
                    Code = "SOCIO",
                    Description = "Sócio da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 13,
                    Name = "Contador",
                    Code = "CONTADOR",
                    Description = "Contador da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                },
                new BCKPersonnelTypes
                {
                    BCKPersonnelTypeId = 14,
                    Name = "Outros",
                    Code = "OUTROS",
                    Description = "Outros da empresa",
                    IsActive = true,
                    CreatedDate = seedDate,
                    ModifiedDate = seedDate
                }
            );
        }
    }
} 