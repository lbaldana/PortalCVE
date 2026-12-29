using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.HUB.Features.Opportunity;

public partial record OpportunitySplitFields
{
    public string? AreAssetsInvolved { get; init; }
    public string? IncludesGrowthPlatforms { get; init; }
    public string? SplitLeaderNome { get; init; }
    public string? SplitLeaderEmail { get; init; }
    public string? SplitManagerNome { get; init; }
    public string? SplitManagerEmail { get; init; }
    public decimal? SplitAmount { get; init; }
    public string? SplitGeography { get; init; }
    public string? ClientServiceLevel1 { get; init; }
    public decimal? SplitPercentage { get; init; }
    public string? ClientServiceLevel2 { get; init; }
    public string? GlobalRegionalDeliveryCenter { get; init; }
    public string? ClientServiceLevel3 { get; init; }
    public string? ClientServiceLevel4 { get; init; }
    public string? LocalClientServiceLevel5 { get; init; }
    public string? LocalClientServiceLevel6 { get; init; }
    public string? LocalClientServiceLevel { get; init; }
    public string? LocalBusiness { get; init; }
    public string? ContractingEntity { get; init; }
    public string? OfficeLocation { get; init; }
    public string? AccessType { get; init; }
    public decimal? AdvisePercent { get; init; }
    public decimal? AdviseAmount { get; init; }
    public decimal? ImplementPercent { get; init; }
    public decimal? ImplementAmount { get; init; }
    public decimal? OperatePercent { get; init; }
    public decimal? OperateAmount { get; init; }
    public decimal? NonRecurringAmount { get; init; }
    public decimal? RecurringAmountPerYear { get; init; }
    public decimal? RecurringAmount { get; init; }
    public decimal? ContingentAmount { get; init; }

    public HUBOpportunitySplit ParaEntidade()
    {
        var s = new HUBOpportunitySplit();
        s.AreAssetsInvolved = AreAssetsInvolved;
        s.IncludesGrowthPlatforms = IncludesGrowthPlatforms;
        s.SplitLeaderNome = SplitLeaderNome;
        s.SplitLeaderEmail = SplitLeaderEmail;
        s.SplitManagerNome = SplitManagerNome;
        s.SplitManagerEmail = SplitManagerEmail;
        s.SplitAmount = SplitAmount;
        s.SplitGeography = SplitGeography;
        s.ClientServiceLevel1 = ClientServiceLevel1;
        s.SplitPercentage = SplitPercentage;
        s.ClientServiceLevel2 = ClientServiceLevel2;
        s.GlobalRegionalDeliveryCenter = GlobalRegionalDeliveryCenter;
        s.ClientServiceLevel3 = ClientServiceLevel3;
        s.ClientServiceLevel4 = ClientServiceLevel4;
        s.LocalClientServiceLevel5 = LocalClientServiceLevel5;
        s.LocalClientServiceLevel6 = LocalClientServiceLevel6;
        s.LocalClientServiceLevel = LocalClientServiceLevel;
        s.LocalBusiness = LocalBusiness;
        s.ContractingEntity = ContractingEntity;
        s.OfficeLocation = OfficeLocation;
        s.AccessType = AccessType;
        s.AdvisePercent = AdvisePercent;
        s.AdviseAmount = AdviseAmount;
        s.ImplementPercent = ImplementPercent;
        s.ImplementAmount = ImplementAmount;
        s.OperatePercent = OperatePercent;
        s.OperateAmount = OperateAmount;
        s.NonRecurringAmount = NonRecurringAmount;
        s.RecurringAmountPerYear = RecurringAmountPerYear;
        s.RecurringAmount = RecurringAmount;
        s.ContingentAmount = ContingentAmount;
        CompletarEntidade(s);
        return s;
    }

    partial void CompletarEntidade(HUBOpportunitySplit s);
}
