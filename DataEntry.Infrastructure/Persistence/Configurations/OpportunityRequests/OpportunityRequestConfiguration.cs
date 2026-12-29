using DataEntry.Opportunity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.OpportunityRequests
{
    /// <summary>Agregado da solicitação de oportunidade (fluxo HUB). Script: Scripts/Opportunity/001_OpportunityRequest.sql</summary>
    public class OpportunityRequestConfiguration : IEntityTypeConfiguration<OpportunityRequest>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequest> builder)
        {
            builder.ToTable("OpportunityRequest", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestId);

            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.CurrentStep).IsRequired();
            builder.Property(x => x.ClientLookupResult).IsRequired();
            builder.Property(x => x.ClientConfirmation).IsRequired();
            builder.Property(x => x.CreatedAt).IsRequired();

            builder.HasOne(x => x.BasicInfo).WithOne(x => x.OpportunityRequest)
                .HasForeignKey<OpportunityRequestBasicInfo>(x => x.OpportunityRequestId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.SplitSettings).WithOne(x => x.OpportunityRequest)
                .HasForeignKey<OpportunityRequestSplitSettings>(x => x.OpportunityRequestId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Kyc).WithOne(x => x.OpportunityRequest)
                .HasForeignKey<OpportunityRequestKyc>(x => x.OpportunityRequestId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Independence).WithOne(x => x.OpportunityRequest)
                .HasForeignKey<OpportunityRequestIndependence>(x => x.OpportunityRequestId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Risk).WithOne(x => x.OpportunityRequest)
                .HasForeignKey<OpportunityRequestRisk>(x => x.OpportunityRequestId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Budget).WithOne(x => x.OpportunityRequest)
                .HasForeignKey<OpportunityRequestBudget>(x => x.OpportunityRequestId).OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Splits).WithOne(x => x.OpportunityRequest)
                .HasForeignKey(x => x.OpportunityRequestId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.RecurringYears).WithOne(x => x.OpportunityRequest)
                .HasForeignKey(x => x.OpportunityRequestId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Selections).WithOne(x => x.OpportunityRequest)
                .HasForeignKey(x => x.OpportunityRequestId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.KycAdditionalClients).WithOne(x => x.OpportunityRequest)
                .HasForeignKey(x => x.OpportunityRequestId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.KycAdditionalSearches).WithOne(x => x.OpportunityRequest)
                .HasForeignKey(x => x.OpportunityRequestId).OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.CreatedByUserId);
            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => x.DocumentNumber);
        }
    }

    public class OpportunityRequestBasicInfoConfiguration : IEntityTypeConfiguration<OpportunityRequestBasicInfo>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequestBasicInfo> builder)
        {
            builder.ToTable("OpportunityRequestBasicInfo", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestId);
            builder.Property(x => x.OpportunityRequestId).ValueGeneratedNever();
        }
    }

    public class OpportunityRequestSplitSettingsConfiguration : IEntityTypeConfiguration<OpportunityRequestSplitSettings>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequestSplitSettings> builder)
        {
            builder.ToTable("OpportunityRequestSplitSettings", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestId);
            builder.Property(x => x.OpportunityRequestId).ValueGeneratedNever();
            builder.Property(x => x.AccessType).IsRequired().HasDefaultValue("Default");
        }
    }

    public class OpportunityRequestKycConfiguration : IEntityTypeConfiguration<OpportunityRequestKyc>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequestKyc> builder)
        {
            builder.ToTable("OpportunityRequestKyc", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestId);
            builder.Property(x => x.OpportunityRequestId).ValueGeneratedNever();
        }
    }

    public class OpportunityRequestIndependenceConfiguration : IEntityTypeConfiguration<OpportunityRequestIndependence>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequestIndependence> builder)
        {
            builder.ToTable("OpportunityRequestIndependence", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestId);
            builder.Property(x => x.OpportunityRequestId).ValueGeneratedNever();
        }
    }

    public class OpportunityRequestRiskConfiguration : IEntityTypeConfiguration<OpportunityRequestRisk>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequestRisk> builder)
        {
            builder.ToTable("OpportunityRequestRisk", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestId);
            builder.Property(x => x.OpportunityRequestId).ValueGeneratedNever();
        }
    }

    public class OpportunityRequestBudgetConfiguration : IEntityTypeConfiguration<OpportunityRequestBudget>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequestBudget> builder)
        {
            builder.ToTable("OpportunityRequestBudget", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestId);
            builder.Property(x => x.OpportunityRequestId).ValueGeneratedNever();
        }
    }

    public class OpportunityRequestSplitConfiguration : IEntityTypeConfiguration<OpportunityRequestSplit>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequestSplit> builder)
        {
            builder.ToTable("OpportunityRequestSplit", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestSplitId);
            builder.HasIndex(x => x.OpportunityRequestId);
        }
    }

    public class OpportunityRequestRecurringYearConfiguration : IEntityTypeConfiguration<OpportunityRequestRecurringYear>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequestRecurringYear> builder)
        {
            builder.ToTable("OpportunityRequestRecurringYear", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestRecurringYearId);
            builder.HasIndex(x => new { x.OpportunityRequestId, x.YearNumber }).IsUnique();
        }
    }

    public class OpportunityRequestSelectionConfiguration : IEntityTypeConfiguration<OpportunityRequestSelection>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequestSelection> builder)
        {
            builder.ToTable("OpportunityRequestSelection", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestSelectionId);
            builder.Property(x => x.Category).IsRequired();
            builder.Property(x => x.Code).IsRequired();
            builder.HasIndex(x => new { x.OpportunityRequestId, x.Category, x.Code }).IsUnique();
        }
    }

    public class OpportunityRequestKycClientConfiguration : IEntityTypeConfiguration<OpportunityRequestKycClient>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequestKycClient> builder)
        {
            builder.ToTable("OpportunityRequestKycClient", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestKycClientId);
            builder.HasIndex(x => x.OpportunityRequestId);
        }
    }

    public class OpportunityRequestKycSearchConfiguration : IEntityTypeConfiguration<OpportunityRequestKycSearch>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequestKycSearch> builder)
        {
            builder.ToTable("OpportunityRequestKycSearch", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestKycSearchId);
            builder.HasIndex(x => x.OpportunityRequestId);
        }
    }

    public class OpportunityRequestAttachmentConfiguration : IEntityTypeConfiguration<OpportunityRequestAttachment>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequestAttachment> builder)
        {
            builder.ToTable("OpportunityRequestAttachment", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestAttachmentId);
            builder.Property(x => x.FileName).IsRequired();
            builder.Property(x => x.ContentType).IsRequired();
            builder.Property(x => x.Content).IsRequired().HasColumnType("varbinary(max)");
            builder.HasIndex(x => new { x.OpportunityRequestId, x.AttachmentType }).IsUnique();
            builder.HasOne<OpportunityRequest>().WithMany()
                .HasForeignKey(x => x.OpportunityRequestId).OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class OpportunityRequestClientLookupLogConfiguration : IEntityTypeConfiguration<OpportunityRequestClientLookupLog>
    {
        public void Configure(EntityTypeBuilder<OpportunityRequestClientLookupLog> builder)
        {
            builder.ToTable("OpportunityRequestClientLookupLog", "Opportunity");
            builder.HasKey(x => x.OpportunityRequestClientLookupLogId);
            builder.Property(x => x.ResponsePayload).HasColumnType("nvarchar(max)");
            builder.HasIndex(x => x.OpportunityRequestId);
            builder.HasIndex(x => x.CreatedAt);
        }
    }

    public class OpportunityLookupConfiguration : IEntityTypeConfiguration<OpportunityLookup>
    {
        public void Configure(EntityTypeBuilder<OpportunityLookup> builder)
        {
            builder.ToTable("OpportunityLookup", "Opportunity");
            builder.HasKey(x => x.OpportunityLookupId);
            builder.Property(x => x.Category).IsRequired();
            builder.Property(x => x.Code).IsRequired();
            builder.Property(x => x.Description).IsRequired();
            builder.Property(x => x.IsActive).HasDefaultValue(true);
            builder.HasIndex(x => new { x.Category, x.ParentCode, x.Code }).IsUnique();
        }
    }
}
