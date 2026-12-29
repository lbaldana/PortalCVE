using DataEntry.Opportunity.Domain.Entities.HUB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.HUB;

public class HUBOpportunitySplitConfiguration : IEntityTypeConfiguration<HUBOpportunitySplit>
{
    public void Configure(EntityTypeBuilder<HUBOpportunitySplit> builder)
    {
        builder.ToTable("HUBOpportunitySplit", "HUB");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.HUBOpportunityId).IsRequired();
        builder.Property(x => x.Ordem).IsRequired();
        builder.Property(x => x.CreatedDate).IsRequired();
        builder.Property(x => x.ModifiedDate).IsRequired(false);

        builder.Property(x => x.AreAssetsInvolved).HasMaxLength(50);
        builder.Property(x => x.IncludesGrowthPlatforms).HasMaxLength(50);
        builder.Property(x => x.SplitLeaderNome).HasMaxLength(255);
        builder.Property(x => x.SplitLeaderEmail).HasMaxLength(255);
        builder.Property(x => x.SplitManagerNome).HasMaxLength(255);
        builder.Property(x => x.SplitManagerEmail).HasMaxLength(255);
        builder.Property(x => x.MemberFirm).HasMaxLength(100);
        builder.Property(x => x.SplitAmount).HasPrecision(18, 2);
        builder.Property(x => x.SplitGeography).HasMaxLength(100);
        builder.Property(x => x.SplitAmountUsd).HasPrecision(18, 2);
        builder.Property(x => x.ClientServiceLevel1).HasMaxLength(255);
        builder.Property(x => x.SplitPercentage).HasPrecision(5, 2);
        builder.Property(x => x.ClientServiceLevel2).HasMaxLength(255);
        builder.Property(x => x.GlobalRegionalDeliveryCenter).HasMaxLength(255);
        builder.Property(x => x.ClientServiceLevel3).HasMaxLength(255);
        builder.Property(x => x.ClientServiceLevel4).HasMaxLength(255);
        builder.Property(x => x.LocalClientServiceLevel5).HasMaxLength(255);
        builder.Property(x => x.LocalClientServiceLevel6).HasMaxLength(255);
        builder.Property(x => x.LocalClientServiceLevel).HasMaxLength(255);
        builder.Property(x => x.LocalBusiness).HasMaxLength(255);
        builder.Property(x => x.ContractingEntity).HasMaxLength(255);
        builder.Property(x => x.OfficeLocation).HasMaxLength(255);
        builder.Property(x => x.AccessType).HasMaxLength(50);
        builder.Property(x => x.AdvisePercent).HasPrecision(5, 2);
        builder.Property(x => x.AdviseAmount).HasPrecision(18, 2);
        builder.Property(x => x.ImplementPercent).HasPrecision(5, 2);
        builder.Property(x => x.ImplementAmount).HasPrecision(18, 2);
        builder.Property(x => x.OperatePercent).HasPrecision(5, 2);
        builder.Property(x => x.OperateAmount).HasPrecision(18, 2);
        builder.Property(x => x.NonRecurringAmount).HasPrecision(18, 2);
        builder.Property(x => x.RecurringAmountPerYear).HasPrecision(18, 2);
        builder.Property(x => x.RecurringAmount).HasPrecision(18, 2);
        builder.Property(x => x.ContingentAmount).HasPrecision(18, 2);
        builder.Property(x => x.CrossBusinessOfferingJson).HasColumnType("nvarchar(max)");
        builder.Property(x => x.ExternalSubcontractorJson).HasColumnType("nvarchar(max)");
        builder.Property(x => x.GrowthPlatformsJson).HasColumnType("nvarchar(max)");
        builder.Property(x => x.AssetJson).HasColumnType("nvarchar(max)");
    }
}
