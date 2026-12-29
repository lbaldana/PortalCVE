using FluentValidation;

namespace DataEntry.HUB.Features.Opportunity;

public partial class OpportunitySplitFieldsValidator : AbstractValidator<OpportunitySplitFields>
{
    public OpportunitySplitFieldsValidator()
    {
        RuleFor(x => x.AreAssetsInvolved).MaximumLength(50);
        RuleFor(x => x.IncludesGrowthPlatforms).MaximumLength(50);
        RuleFor(x => x.SplitLeaderNome).MaximumLength(255);
        RuleFor(x => x.SplitLeaderEmail).EmailAddress().MaximumLength(255).When(x => !string.IsNullOrWhiteSpace(x.SplitLeaderEmail));
        RuleFor(x => x.SplitManagerNome).MaximumLength(255);
        RuleFor(x => x.SplitManagerEmail).EmailAddress().MaximumLength(255).When(x => !string.IsNullOrWhiteSpace(x.SplitManagerEmail));
        RuleFor(x => x.SplitAmount).GreaterThanOrEqualTo(0m).When(x => x.SplitAmount.HasValue);
        RuleFor(x => x.SplitGeography).MaximumLength(100);
        RuleFor(x => x.ClientServiceLevel1).MaximumLength(255);
        RuleFor(x => x.ClientServiceLevel2).MaximumLength(255);
        RuleFor(x => x.GlobalRegionalDeliveryCenter).MaximumLength(255);
        RuleFor(x => x.ClientServiceLevel3).MaximumLength(255);
        RuleFor(x => x.ClientServiceLevel4).MaximumLength(255);
        RuleFor(x => x.LocalClientServiceLevel5).MaximumLength(255);
        RuleFor(x => x.LocalClientServiceLevel6).MaximumLength(255);
        RuleFor(x => x.LocalClientServiceLevel).MaximumLength(255);
        RuleFor(x => x.LocalBusiness).MaximumLength(255);
        RuleFor(x => x.ContractingEntity).MaximumLength(255);
        RuleFor(x => x.OfficeLocation).MaximumLength(255);
        RuleFor(x => x.AccessType).MaximumLength(50);
        RuleFor(x => x.AdvisePercent).InclusiveBetween(0m, 100m).When(x => x.AdvisePercent.HasValue);
        RuleFor(x => x.AdviseAmount).GreaterThanOrEqualTo(0m).When(x => x.AdviseAmount.HasValue);
        RuleFor(x => x.ImplementPercent).InclusiveBetween(0m, 100m).When(x => x.ImplementPercent.HasValue);
        RuleFor(x => x.ImplementAmount).GreaterThanOrEqualTo(0m).When(x => x.ImplementAmount.HasValue);
        RuleFor(x => x.OperatePercent).InclusiveBetween(0m, 100m).When(x => x.OperatePercent.HasValue);
        RuleFor(x => x.OperateAmount).GreaterThanOrEqualTo(0m).When(x => x.OperateAmount.HasValue);
        RuleFor(x => x.NonRecurringAmount).GreaterThanOrEqualTo(0m).When(x => x.NonRecurringAmount.HasValue);
        RuleFor(x => x.RecurringAmountPerYear).GreaterThanOrEqualTo(0m).When(x => x.RecurringAmountPerYear.HasValue);
        RuleFor(x => x.RecurringAmount).GreaterThanOrEqualTo(0m).When(x => x.RecurringAmount.HasValue);
        RuleFor(x => x.ContingentAmount).GreaterThanOrEqualTo(0m).When(x => x.ContingentAmount.HasValue);
        RegrasExtras();
    }

    partial void RegrasExtras();
}
