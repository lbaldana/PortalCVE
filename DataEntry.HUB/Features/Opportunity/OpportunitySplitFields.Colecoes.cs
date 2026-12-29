using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.HUB.Features.Opportunity;

// Coleções da split (MUD-55): vão e voltam no JSON da split
public partial record OpportunitySplitFields
{
    public IReadOnlyList<HUBSplitCrossBusinessOffering>? CrossBusinessOffering { get; init; }
    public IReadOnlyList<HUBSplitExternalSubcontractor>? ExternalSubcontractor { get; init; }
    public IReadOnlyList<HUBSplitGrowthPlatform>? GrowthPlatforms { get; init; }
    public IReadOnlyList<HUBSplitAsset>? Asset { get; init; }

    partial void CompletarEntidade(HUBOpportunitySplit s)
    {
        s.CrossBusinessOfferingJson = HUBSplitColecoesJson.Gravar(CrossBusinessOffering, i => i.Vazio);
        s.ExternalSubcontractorJson = HUBSplitColecoesJson.Gravar(ExternalSubcontractor, i => i.Vazio);
        s.GrowthPlatformsJson = HUBSplitColecoesJson.Gravar(GrowthPlatforms, i => i.Vazio);
        s.AssetJson = HUBSplitColecoesJson.Gravar(Asset, i => i.Vazio);
    }
}
