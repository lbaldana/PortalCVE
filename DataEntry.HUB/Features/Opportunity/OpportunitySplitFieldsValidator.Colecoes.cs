using DataEntry.Opportunity.Domain.Entities.HUB;
using FluentValidation;

namespace DataEntry.HUB.Features.Opportunity;

// Formato dos itens das coleções da split (todo salvar): tamanhos, faixas, Yes/No e no máximo 50 itens por coleção
public partial class OpportunitySplitFieldsValidator
{
    private const int MaxItens = 50;

    partial void RegrasExtras()
    {
        RuleFor(x => x.CrossBusinessOffering).Must(l => l is null || l.Count <= MaxItens).WithMessage($"Informe no máximo {MaxItens} itens.");
        RuleFor(x => x.ExternalSubcontractor).Must(l => l is null || l.Count <= MaxItens).WithMessage($"Informe no máximo {MaxItens} itens.");
        RuleFor(x => x.GrowthPlatforms).Must(l => l is null || l.Count <= MaxItens).WithMessage($"Informe no máximo {MaxItens} itens.");
        RuleFor(x => x.Asset).Must(l => l is null || l.Count <= MaxItens).WithMessage($"Informe no máximo {MaxItens} itens.");
        RuleForEach(x => x.CrossBusinessOffering).SetValidator(new CrossBusinessOfferingValidator());
        RuleForEach(x => x.ExternalSubcontractor).SetValidator(new ExternalSubcontractorValidator());
        RuleForEach(x => x.GrowthPlatforms).SetValidator(new GrowthPlatformValidator());
        RuleForEach(x => x.Asset).SetValidator(new AssetValidator());
    }

    private static bool YesNo(string? v) => string.IsNullOrWhiteSpace(v) || v.Trim() is "Yes" or "No";

    private sealed class CrossBusinessOfferingValidator : AbstractValidator<HUBSplitCrossBusinessOffering>
    {
        public CrossBusinessOfferingValidator()
        {
            RuleFor(x => x.CrossBusinessOfferingLevel1).MaximumLength(255);
            RuleFor(x => x.CrossBusinessOfferingLevel2).MaximumLength(255);
            RuleFor(x => x.CboLevel2Percentage).InclusiveBetween(0m, 100m).When(x => x.CboLevel2Percentage.HasValue);
        }
    }

    private sealed class ExternalSubcontractorValidator : AbstractValidator<HUBSplitExternalSubcontractor>
    {
        public ExternalSubcontractorValidator()
        {
            RuleFor(x => x.ExternalSubcontractor).MaximumLength(255);
            RuleFor(x => x.FeesPaidToExternalSubcontractor).GreaterThanOrEqualTo(0m).When(x => x.FeesPaidToExternalSubcontractor.HasValue);
        }
    }

    private sealed class GrowthPlatformValidator : AbstractValidator<HUBSplitGrowthPlatform>
    {
        public GrowthPlatformValidator()
        {
            RuleFor(x => x.GrowthPlatformsProduct).MaximumLength(255);
            RuleFor(x => x.Percentage).InclusiveBetween(0m, 100m).When(x => x.Percentage.HasValue);
            RuleFor(x => x.ResellDeal).Must(v => string.IsNullOrWhiteSpace(v) || HUBGrowthPlatforms.NormalizarResell(v) is HUBGrowthPlatforms.Resell or HUBGrowthPlatforms.NotResell)
                .WithMessage("Use Resell ou Not Resell.");
            RuleFor(x => x.ReferralDeal).Must(YesNo).WithMessage("Use Yes ou No.");
            RuleFor(x => x.ReferralFee).GreaterThanOrEqualTo(0m).When(x => x.ReferralFee.HasValue);
            RuleFor(x => x.TotalResellContractDuration).MaximumLength(50);
            RuleFor(x => x.TotalResellPurchasePrice).GreaterThanOrEqualTo(0m).When(x => x.TotalResellPurchasePrice.HasValue);
        }
    }

    private sealed class AssetValidator : AbstractValidator<HUBSplitAsset>
    {
        public AssetValidator()
        {
            RuleFor(x => x.AssetName).MaximumLength(255);
            RuleFor(x => x.IndirectAssetServicesAmount).GreaterThanOrEqualTo(0m).When(x => x.IndirectAssetServicesAmount.HasValue);
            RuleFor(x => x.DirectAssetServicesAmount).GreaterThanOrEqualTo(0m).When(x => x.DirectAssetServicesAmount.HasValue);
            RuleFor(x => x.DirectAssetOperateAmount).GreaterThanOrEqualTo(0m).When(x => x.DirectAssetOperateAmount.HasValue);
            RuleFor(x => x.DirectAssetLicenseAmount).GreaterThanOrEqualTo(0m).When(x => x.DirectAssetLicenseAmount.HasValue);
            RuleFor(x => x.AssetLicenseEndDate).GreaterThanOrEqualTo(x => x.AssetLicenseStartDate!.Value)
                .WithMessage("Asset License End Date não pode ser antes da Start Date.")
                .When(x => x.AssetLicenseEndDate.HasValue && x.AssetLicenseStartDate.HasValue);
        }
    }
}
