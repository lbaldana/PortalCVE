using DataEntry.Opportunity.Domain.Exceptions;

namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Submit: com Are Assets Involved? = Yes, pelo menos um Asset, cada um com Asset Name e Indirect Asset Services Amount; com Includes Growth
// Platforms = Yes, pelo menos um Growth Platforms, cada um com Growth Platforms Product, Percentage e Is this a Resell Deal? (RN-SPLIT-01 a 07;
// obrigatórios do Júpiter conforme a resposta da área de 17/11). Com Resell (23/11): Total Resell Contract Duration; com Commission/Referral
// Deal = Yes, o Fee; com No, o Total Resell Purchase Price (0 vale). Com Resell, o Commission/Referral Deal também é obrigatório (24/11).
public static partial class HUBOpportunityRules
{
    static partial void ValidarSplitExtra(HUBOpportunitySplit split, int indice, List<CampoErro> erros)
    {
        var prefixo = $"{nameof(HUBOpportunity.Splits)}[{indice}].";
        if (HUBBasicInformation.EhYes(split.AreAssetsInvolved))
        {
            var itens = HUBSplitColecoesJson.Ler<HUBSplitAsset>(split.AssetJson);
            if (itens.Count == 0)
                erros.Add(new CampoErro(prefixo + "Asset", $"Informe pelo menos um Asset na split {indice + 1} (Are Assets Involved? = Yes)."));
            for (var i = 0; i < itens.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(itens[i].AssetName))
                    erros.Add(new CampoErro($"{prefixo}Asset[{i}].AssetName", $"Informe o Asset Name (split {indice + 1})."));
                if (itens[i].IndirectAssetServicesAmount is null)
                    erros.Add(new CampoErro($"{prefixo}Asset[{i}].IndirectAssetServicesAmount", $"Informe o Indirect Asset Services Amount (split {indice + 1})."));
            }
        }
        if (HUBBasicInformation.EhYes(split.IncludesGrowthPlatforms))
        {
            var itens = HUBGrowthPlatforms.Ler(split.GrowthPlatformsJson);
            if (itens.Count == 0)
                erros.Add(new CampoErro(prefixo + "GrowthPlatforms", $"Informe pelo menos um Growth Platforms na split {indice + 1} (Includes Growth Platforms = Yes)."));
            for (var i = 0; i < itens.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(itens[i].GrowthPlatformsProduct))
                    erros.Add(new CampoErro($"{prefixo}GrowthPlatforms[{i}].GrowthPlatformsProduct", $"Informe o Growth Platforms Product (split {indice + 1})."));
                if (itens[i].Percentage is null)
                    erros.Add(new CampoErro($"{prefixo}GrowthPlatforms[{i}].Percentage", $"Informe o Percentage do Growth Platforms (split {indice + 1})."));
                if (string.IsNullOrWhiteSpace(itens[i].ResellDeal))
                    erros.Add(new CampoErro($"{prefixo}GrowthPlatforms[{i}].ResellDeal", $"Informe se é um Resell Deal (split {indice + 1})."));
                if (!HUBGrowthPlatforms.EhResell(itens[i].ResellDeal))
                    continue;
                if (string.IsNullOrWhiteSpace(itens[i].TotalResellContractDuration))
                    erros.Add(new CampoErro($"{prefixo}GrowthPlatforms[{i}].TotalResellContractDuration", $"Informe o Total Resell Contract Duration (split {indice + 1})."));
                if (string.IsNullOrWhiteSpace(itens[i].ReferralDeal))
                    erros.Add(new CampoErro($"{prefixo}GrowthPlatforms[{i}].ReferralDeal", $"Informe se é um Commission/Referral Deal (split {indice + 1})."));
                if (HUBBasicInformation.EhYes(itens[i].ReferralDeal) && itens[i].ReferralFee is null)
                    erros.Add(new CampoErro($"{prefixo}GrowthPlatforms[{i}].ReferralFee", $"Informe o Commission/Referral Fee/Margin (split {indice + 1})."));
                if (string.Equals(itens[i].ReferralDeal?.Trim(), "No", StringComparison.OrdinalIgnoreCase) && itens[i].TotalResellPurchasePrice is null)
                    erros.Add(new CampoErro($"{prefixo}GrowthPlatforms[{i}].TotalResellPurchasePrice", $"Informe o Total Resell Purchase Price (split {indice + 1})."));
            }
        }
    }
}
