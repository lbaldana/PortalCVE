using DataEntry.Auditing.Common;

namespace DataEntry.Opportunity.Domain.Entities.HUB;

public partial class HUBOpportunitySplit : BaseEntity
{
    #region properties

    public long HUBOpportunityId { get; private set; }
    public int Ordem { get; set; }
    public string? AreAssetsInvolved { get; set; }
    public string? IncludesGrowthPlatforms { get; set; }
    public string? SplitLeaderNome { get; set; }
    public string? SplitLeaderEmail { get; set; }
    public string? SplitManagerNome { get; set; }
    public string? SplitManagerEmail { get; set; }
    public string? MemberFirm { get; private set; }
    public decimal? SplitAmount { get; set; }
    public string? SplitGeography { get; set; }
    public decimal? SplitAmountUsd { get; private set; }
    public string? ClientServiceLevel1 { get; set; }
    public decimal? SplitPercentage { get; set; }
    public string? ClientServiceLevel2 { get; set; }
    public string? GlobalRegionalDeliveryCenter { get; set; }
    public string? ClientServiceLevel3 { get; set; }
    public string? ClientServiceLevel4 { get; set; }
    public string? LocalClientServiceLevel5 { get; set; }
    public string? LocalClientServiceLevel6 { get; set; }
    public string? LocalClientServiceLevel { get; set; }
    public string? LocalBusiness { get; set; }
    public string? ContractingEntity { get; set; }
    public string? OfficeLocation { get; set; }
    public string? AccessType { get; set; }
    public decimal? AdvisePercent { get; set; }
    public decimal? AdviseAmount { get; set; }
    public decimal? ImplementPercent { get; set; }
    public decimal? ImplementAmount { get; set; }
    public decimal? OperatePercent { get; set; }
    public decimal? OperateAmount { get; set; }
    public decimal? NonRecurringAmount { get; set; }
    public decimal? RecurringAmountPerYear { get; set; }
    public decimal? RecurringAmount { get; set; }
    public decimal? ContingentAmount { get; set; }
    public string? CrossBusinessOfferingJson { get; set; }
    public string? ExternalSubcontractorJson { get; set; }
    public string? GrowthPlatformsJson { get; set; }
    public string? AssetJson { get; set; }

    #endregion
}
