using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.HUB.Features.Opportunity;

public partial record OpportunitySplitResponse
{
    public long Id { get; init; }
    public int Ordem { get; init; }
    public string? AreAssetsInvolved { get; init; }
    public string? IncludesGrowthPlatforms { get; init; }
    public string? SplitLeaderNome { get; init; }
    public string? SplitLeaderEmail { get; init; }
    public string? SplitManagerNome { get; init; }
    public string? SplitManagerEmail { get; init; }
    public string? MemberFirm { get; init; }
    public decimal? SplitAmount { get; init; }
    public string? SplitGeography { get; init; }
    public decimal? SplitAmountUsd { get; init; }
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

    public static OpportunitySplitResponse From(HUBOpportunitySplit s)
    {
        var r = new OpportunitySplitResponse
        {
            Id = s.Id,
            Ordem = s.Ordem,
            AreAssetsInvolved = s.AreAssetsInvolved,
            IncludesGrowthPlatforms = s.IncludesGrowthPlatforms,
            SplitLeaderNome = s.SplitLeaderNome,
            SplitLeaderEmail = s.SplitLeaderEmail,
            SplitManagerNome = s.SplitManagerNome,
            SplitManagerEmail = s.SplitManagerEmail,
            MemberFirm = s.MemberFirm,
            SplitAmount = s.SplitAmount,
            SplitGeography = s.SplitGeography,
            SplitAmountUsd = s.SplitAmountUsd,
            ClientServiceLevel1 = s.ClientServiceLevel1,
            SplitPercentage = s.SplitPercentage,
            ClientServiceLevel2 = s.ClientServiceLevel2,
            GlobalRegionalDeliveryCenter = s.GlobalRegionalDeliveryCenter,
            ClientServiceLevel3 = s.ClientServiceLevel3,
            ClientServiceLevel4 = s.ClientServiceLevel4,
            LocalClientServiceLevel5 = s.LocalClientServiceLevel5,
            LocalClientServiceLevel6 = s.LocalClientServiceLevel6,
            LocalClientServiceLevel = s.LocalClientServiceLevel,
            LocalBusiness = s.LocalBusiness,
            ContractingEntity = s.ContractingEntity,
            OfficeLocation = s.OfficeLocation,
            AccessType = s.AccessType,
            AdvisePercent = s.AdvisePercent,
            AdviseAmount = s.AdviseAmount,
            ImplementPercent = s.ImplementPercent,
            ImplementAmount = s.ImplementAmount,
            OperatePercent = s.OperatePercent,
            OperateAmount = s.OperateAmount,
            NonRecurringAmount = s.NonRecurringAmount,
            RecurringAmountPerYear = s.RecurringAmountPerYear,
            RecurringAmount = s.RecurringAmount,
            ContingentAmount = s.ContingentAmount
        };
        CompletarResposta(s, ref r);
        return r;
    }

    static partial void CompletarResposta(HUBOpportunitySplit s, ref OpportunitySplitResponse r);
}
