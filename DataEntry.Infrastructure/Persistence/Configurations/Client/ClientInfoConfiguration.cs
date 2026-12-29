using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração da entidade ClientInfo - Tabela principal do sistema
    /// </summary>
    public class ClientInfoConfiguration : IEntityTypeConfiguration<ClientInfo>
    {
        public void Configure(EntityTypeBuilder<ClientInfo> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("Client", "Client");
            
            // Chave primária
            builder.HasKey(p => p.ClientID);

            // ===== CONFIGURAÇÃO DAS PROPRIEDADES BÁSICAS =====
            
            // Configuração do ClientID como auto-increment
            builder.Property(p => p.ClientID)
                .ValueGeneratedOnAdd();

            // Configuração do OrgID como coluna normal (pode ser inserido manualmente)
            builder.Property(p => p.OrgID)
                .IsRequired(false);
            
            // Dados básicos do cliente
            builder.Property(p => p.OrgName)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(p => p.EntityName)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(p => p.TaxID)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(p => p.DocumentNumber)
                .HasMaxLength(20)
                .IsRequired(false);

            builder.Property(p => p.DocumentTypeID)
                .IsRequired(false);

            builder.Property(p => p.OrgRegNumber)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(p => p.MemberFirmClientId)
                .IsRequired(false);

            builder.Property(p => p.PrimaryIndustry)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(p => p.CountryPrefix)
                .HasMaxLength(2)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DOS IDENTIFICADORES =====
            builder.Property(p => p.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(p => p.IsOriginal)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(p => p.DGMFId)
                .HasMaxLength(50)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DA AUDITORIA =====
            builder.Property(p => p.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(p => p.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // ===== RELACIONAMENTOS - CATEGORIZAÇÃO =====

            // Relacionamento com ClientProgram (N:1)
            builder.HasOne(p => p.ClientProgram)
                .WithMany()
                .HasForeignKey(p => p.ClientProgramID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // Relacionamento com PrivateClientCategory (N:1)
            builder.HasOne(p => p.PrivateClientCategory)
                .WithMany()
                .HasForeignKey(p => p.PrivateClientCategoryID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            //// Relacionamento com CountrySAP (N:1)
            //builder.HasOne(c => c.Country) 
            //    .WithMany(c => c.Clients)    
            //    .HasForeignKey(c => c.CountryPrefix)
            //    .HasPrincipalKey(c => c.CountryPrefix)
            //    .OnDelete(DeleteBehavior.Restrict)
            //    .IsRequired(false);

            // Apenas referência lógica, sem constraint
            builder.HasOne(c => c.Country)
                   .WithMany() // sem coleção inversa
                   .OnDelete(DeleteBehavior.NoAction); // não cria FK real


            // Relacionamento com OrganizationType (N:1)
            builder.HasOne(p => p.OrganizationType)
                .WithMany()
                .HasForeignKey(p => p.OrganizationTypeID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // Relacionamento com Category (N:1)
            builder.HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryID)
                .HasPrincipalKey(c => c.CategoryID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // Relacionamento com ClientStatus (N:1)
            builder.HasOne(p => p.Status)
                .WithMany(s => s.Clients)
                .HasForeignKey(p => p.StatusID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // Relacionamento com DocumentsType (N:1) - Cross-context
            builder.HasOne<DataEntry.Identity.Domain.Entities.DocumentsType>()
                .WithMany()
                .HasForeignKey(p => p.DocumentTypeID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // ===== RELACIONAMENTOS - DADOS ESPECÍFICOS =====

            // Relacionamento com BCK (1:1)
            builder.HasMany(p => p.BCKs)
                .WithOne()
                .HasForeignKey(b => b.ClientId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            builder.HasMany(c => c.ClientManagements)
            .WithOne() // ou .WithOne(cm => cm.ClientInfo) se houver referência reversa
            .HasForeignKey(cm => cm.ClientId);


            // ===== RELACIONAMENTOS - 1:N =====

            // TODO: Implementar quando a entidade Opportunity for criada
            // Relacionamento com Opportunities (1:N)
            // builder.HasMany(p => p.Opportunities)
            //     .WithOne(o => o.Client)
            //     .HasForeignKey(o => o.ClientID)
            //     .OnDelete(DeleteBehavior.Restrict);

            // ===== INDEXES PARA PERFORMANCE =====
            // ===== TODO: Indexar por valores reais de consulta =====

            // Indexes para campos de busca
            builder.HasIndex(p => p.TaxID)
                .HasDatabaseName("IX_Client_TaxID");

            builder.HasIndex(p => p.DocumentNumber)
                .HasDatabaseName("IX_Client_DocumentNumber");

            builder.HasIndex(p => p.OrgRegNumber)
                .HasDatabaseName("IX_Client_OrgRegNumber");

            builder.HasIndex(p => p.IsActive)
                .HasDatabaseName("IX_Client_IsActive");

            builder.HasIndex(p => p.IsOriginal)
                .HasDatabaseName("IX_Client_IsOriginal");

            builder.HasIndex(p => new { p.TaxID, p.IsActive })
                .HasDatabaseName("IX_Client_TaxID_IsActive");

            // ===== ÍNDICES PARA VERSIONAMENTO =====
            
            // Índice para consultas de versionamento por OrgID
            builder.HasIndex(p => new { p.OrgID, p.IsOriginal })
                .HasDatabaseName("IX_Client_OrgID_IsOriginal");

            // Índice para consultas de versão mais recente por OrgID
            builder.HasIndex(p => new { p.OrgID, p.CreatedDate })
                .HasDatabaseName("IX_Client_OrgID_CreatedDate");

            // Índice para consultas de versão mais recente por OrgID (modificada)
            builder.HasIndex(p => new { p.OrgID, p.ModifiedDate })
                .HasDatabaseName("IX_Client_OrgID_ModifiedDate");

            // Índice composto para consultas de versionamento completo
            builder.HasIndex(p => new { p.OrgID, p.IsOriginal, p.CreatedDate })
                .HasDatabaseName("IX_Client_OrgID_IsOriginal_CreatedDate");

            // Indexes para chaves estrangeiras
            builder.HasIndex(p => p.ClientProgramID)
                .HasDatabaseName("IX_Client_ClientProgramID");

            builder.HasIndex(p => p.PrivateClientCategoryID)
                .HasDatabaseName("IX_Client_PrivateClientCategoryID");

            builder.HasIndex(p => p.CountryID)
                .HasDatabaseName("IX_Client_CountryID");

            builder.HasIndex(p => p.OrganizationTypeID)
                .HasDatabaseName("IX_Client_OrganizationTypeID");

            builder.HasIndex(p => p.CategoryID)
                .HasDatabaseName("IX_Client_CategoryID");

            builder.HasIndex(p => p.DocumentTypeID)
                .HasDatabaseName("IX_Client_DocumentTypeID");

            builder.HasIndex(p => p.StatusID)
                .HasDatabaseName("IX_Client_StatusID");


            // ===== ÍNDICES PARA CAMPOS MOVIDOS DO PORTALDATA =====
            
            // Índices para informações básicas
            builder.HasIndex(p => p.AbbreviatedNames)
                .HasDatabaseName("IX_Client_AbbreviatedNames");

            builder.HasIndex(p => p.EntityRole)
                .HasDatabaseName("IX_Client_EntityRole");

            builder.HasIndex(p => p.NumberOfEmployees)
                .HasDatabaseName("IX_Client_NumberOfEmployees");

            // Índices para informações de controle
            builder.HasIndex(p => p.IsGlobalController)
                .HasDatabaseName("IX_Client_IsGlobalController");

            builder.HasIndex(p => p.SwiftClientId)
                .HasDatabaseName("IX_Client_SwiftClientId");

            builder.HasIndex(p => p.ParentEntityID)
                .HasDatabaseName("IX_Client_ParentEntityID");

            // Índices para classificação e setor
            builder.HasIndex(p => p.Sector)
                .HasDatabaseName("IX_Client_Sector");

            builder.HasIndex(p => p.SubSector)
                .HasDatabaseName("IX_Client_SubSector");

            builder.HasIndex(p => p.GupClientGroup)
                .HasDatabaseName("IX_Client_GupClientGroup");

            builder.HasIndex(p => p.AccessType)
                .HasDatabaseName("IX_Client_AccessType");

            builder.HasIndex(p => p.AccountType)
                .HasDatabaseName("IX_Client_AccountType");

            // Índices para comercial
            builder.HasIndex(p => p.SellTo)
                .HasDatabaseName("IX_Client_SellTo");

            // Índices compostos para consultas específicas
            builder.HasIndex(p => new { p.Sector, p.SubSector })
                .HasDatabaseName("IX_Client_Sector_SubSector");

            builder.HasIndex(p => new { p.Sector, p.AccessType })
                .HasDatabaseName("IX_Client_Sector_AccessType");

            builder.HasIndex(p => new { p.IsGlobalController, p.Sector })
                .HasDatabaseName("IX_Client_IsGlobalController_Sector");

            // ===== ÍNDICES PARA DADOS ESPECÍFICOS DO PORTAL =====
            
            builder.HasIndex(p => p.HasHadOtherNamesInLastThreeYears)
                .HasDatabaseName("IX_Client_HasHadOtherNamesInLastThreeYears");

            builder.HasIndex(p => p.IsPubliclyListedOrTraded)
                .HasDatabaseName("IX_Client_IsPubliclyListedOrTraded");

            builder.HasIndex(p => p.EntityDesignation)
                .HasDatabaseName("IX_Client_EntityDesignation");

            builder.HasIndex(p => p.OwnershipPercentage)
                .HasDatabaseName("IX_Client_OwnershipPercentage");
        }
    }
} 