using DataEntry.Audit.Domain.Entities;
using DataEntry.Client.Domain.Entities;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Integration.Domain.Entities;
using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Opportunity.Domain.Entities.HUB;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Persistence.Contexts
{
    public class DataEntryDbContext(DbContextOptions<DataEntryDbContext> options) : DbContext(options)
    {

        // Identity
        public DbSet<User> Users { get; set; }
        public DbSet<Area> Areas { get; set; }
        public DbSet<DocumentsType> DocumentTypes { get; set; }
        public DbSet<ContactsType> ContactsTypes { get; set; }

        // Integration
        public DbSet<IntegrationControl> IntegrationControls { get; set; }
        public DbSet<IntegrationEntityType> IntegrationEntityTypes { get; set; }
        public DbSet<IntegrationEvent> IntegrationEvents { get; set; }
        public DbSet<IntegrationStatus> IntegrationStatuses { get; set; }
        public DbSet<IntegrationType> IntegrationTypes { get; set; }

        // Opportunity
        public DbSet<Category> Categories { get; set; }
        public DbSet<PrivacyPolicy> PrivacyPolicies { get; set; }
        public DbSet<UserPrivacyPolicyAccept> UserPrivacyPoliciesAccept { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<SystemProfile> SystemProfiles { get; set; }
        public DbSet<SystemProfilePermission> SystemProfilePermissions { get; set; }
        public DbSet<UserSystemProfile> UserSystemProfiles { get; set; }

        // HUB
        public DbSet<ERSOpcoesEscolha> ERSOpcoesEscolha { get; set; }
        public DbSet<HUBServiceLineL3> ServiceLineL3 { get; set; }
        public DbSet<HUBServiceLineL4> ServiceLineL4 { get; set; }
        public DbSet<HUBServiceLineL5> ServiceLineL5 { get; set; }
        public DbSet<HUBOpportunity> HUBOpportunities { get; set; }

        // Client Domain
        public DbSet<ClientManagement> ClientManagements { get; set; }
        public DbSet<ClientInfo> Clients { get; set; }
        public DbSet<BCK> BCK { get; set; }
        public DbSet<BCKPerson> BCKPeople { get; set; }
        public DbSet<BCKTypes> BCKTypes { get; set; }
        public DbSet<BCKPersonnelTypes> BCKPersonnelTypes { get; set; }
        public DbSet<ClientResponsiblePersonnel> ClientResponsiblePersonnel { get; set; }
        public DbSet<ClientResponsiblePersonnelContacts> ClientResponsiblePersonnelContacts { get; set; }
        public DbSet<Person> People { get; set; }
        public DbSet<PersonContacts> PersonContacts { get; set; }
        public DbSet<OrganizationType> OrganizationTypes { get; set; }
        public DbSet<Localization> Localizations { get; set; }
        public DbSet<ClientProgram> ClientPrograms { get; set; }
        public DbSet<PrivateClientCategory> PrivateClientCategories { get; set; }
        public DbSet<ResponsibilityType> ResponsibilityTypes { get; set; }
        public DbSet<TaxonomyCNAE> TaxonomyCNAEs { get; set; }
        public DbSet<EconomicGroup> EconomicGroups { get; set; }
        public DbSet<BusinessGroupSAP> BusinessGroupSAPs { get; set; }
        public DbSet<CountrySAP> CountrySAPs { get; set; }
        public DbSet<CountryStatesSAP> CountryStatesSAPs { get; set; }
        public DbSet<BCKApprovalHistory> BCKApprovalHistories { get; set; }
        public DbSet<BCKBusinessTypes> BCKBusinessTypes { get; set; }
        public DbSet<BCKMigrados> BCKMigrados { get; set; }
        public DbSet<FaixasCEP> FaixasCEPs { get; set; }
        public DbSet<LogFaixaCEP> LogFaixaCEPs { get; set; }

        // Audit Domain
        public DbSet<AuditEntry> AuditEntries { get; set; }
        public DbSet<DataEntry.Opportunity.Domain.Entities.Opportunity> Opportunities { get; set; }
        public DbSet<DataEntry.Opportunity.Domain.Entities.OpportunityDashboard> OpportunitiesDashboard { get; set; }
        public DbSet<DataEntry.Opportunity.Domain.Entities.OpportunitySecurityAccess> OpportunitiesSecurityAccess { get; set; }
        public DbSet<HUBOpportunityGupHistory> HUBOpportunityGupHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OpportunitySearchResultDto>().HasNoKey();
            // Aplica todas as configurações do assembly - isso já inclui todas as configurações
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataEntryDbContext).Assembly);

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Adiciona o interceptor de auditoria
            // O interceptor será injetado via DI no Program.cs
            base.OnConfiguring(optionsBuilder);
        }
    }
}
