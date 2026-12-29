using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.HUB.Features.Opportunity;

public partial record OpportunitySplitResponse
{
    public IReadOnlyList<HUBSplitCrossBusinessOffering> CrossBusinessOffering { get; init; } = [];
    public IReadOnlyList<HUBSplitExternalSubcontractor> ExternalSubcontractor { get; init; } = [];
    public IReadOnlyList<HUBSplitGrowthPlatform> GrowthPlatforms { get; init; } = [];
    public IReadOnlyList<HUBSplitAsset> Asset { get; init; } = [];

    static partial void CompletarResposta(HUBOpportunitySplit s, ref OpportunitySplitResponse r)
    {
        r = r with
        {
            CrossBusinessOffering = HUBSplitColecoesJson.Ler<HUBSplitCrossBusinessOffering>(s.CrossBusinessOfferingJson),
            ExternalSubcontractor = HUBSplitColecoesJson.Ler<HUBSplitExternalSubcontractor>(s.ExternalSubcontractorJson),
            GrowthPlatforms = HUBGrowthPlatforms.Ler(s.GrowthPlatformsJson),
            Asset = HUBSplitColecoesJson.Ler<HUBSplitAsset>(s.AssetJson)
        };
    }
}
