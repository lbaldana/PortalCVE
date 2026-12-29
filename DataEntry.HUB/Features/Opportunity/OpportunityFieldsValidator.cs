using FluentValidation;

namespace DataEntry.HUB.Features.Opportunity;

public partial class OpportunityFieldsValidator : AbstractValidator<OpportunityFields>
{
    public OpportunityFieldsValidator()
    {
        RuleFor(x => x.Documento).MaximumLength(50);
        RuleFor(x => x.TituloOportunidade).MaximumLength(255);
        RuleFor(x => x.DescricaoOportunidade).MaximumLength(2000);

        RuleFor(x => x.OpportunityLeaderEmail).MaximumLength(255);

        RuleFor(x => x.PercentualSalesManager).InclusiveBetween(0m, 100m).When(x => x.PercentualSalesManager.HasValue);
        RuleFor(x => x.PercentualSalesPartner).InclusiveBetween(0m, 100m).When(x => x.PercentualSalesPartner.HasValue);

        RuleFor(x => x.ExpectedAmountBRL).GreaterThanOrEqualTo(0m).When(x => x.ExpectedAmountBRL.HasValue);
        RuleFor(x => x.Stage).MaximumLength(50);
        RuleFor(x => x.Probability).InclusiveBetween(0, 100).When(x => x.Probability.HasValue);
        RuleFor(x => x.PrimaryGeography).MaximumLength(100);
        RuleFor(x => x.EnglishAccountName).MaximumLength(255);
        RuleFor(x => x.ContractingCurrency).MaximumLength(50);
        RuleFor(x => x.ImoSgo).MaximumLength(255);
        RuleFor(x => x.Recurring).MaximumLength(10);
        RuleFor(x => x.EligibleForRenewal).MaximumLength(10);
        RuleFor(x => x.GrossMargin).InclusiveBetween(0m, 100m).When(x => x.GrossMargin.HasValue);
        RuleFor(x => x.AlternativeDeliveryModels).MaximumLength(500);
        RuleFor(x => x.IsParentFrameworkAgreement).MaximumLength(50);
        RuleFor(x => x.IsChildFrameworkAgreement).MaximumLength(50);
        RuleFor(x => x.OfficeLocation).MaximumLength(255);
        RuleFor(x => x.OpportunityGroupName).MaximumLength(255);
        RuleFor(x => x.DeloitteLegalEntity).MaximumLength(255);
        RuleFor(x => x.OralsAnticipated).MaximumLength(50);
        RuleFor(x => x.RfpProcess).MaximumLength(50);
        RuleFor(x => x.EngagementIndustry).MaximumLength(255);
        RuleFor(x => x.EngagementSector).MaximumLength(255);
        RuleFor(x => x.TagAssignments).MaximumLength(500);
        RuleFor(x => x.G2GOverallRating).MaximumLength(50);
        RuleFor(x => x.RelationshipsQ1).MaximumLength(50);
        RuleFor(x => x.RelationshipsQ2).MaximumLength(10);
        RuleFor(x => x.RelationshipsQ3).MaximumLength(10);
        RuleFor(x => x.RelationshipsQ4).MaximumLength(10);
        RuleFor(x => x.RelationshipsQ5).MaximumLength(1000);
        RuleFor(x => x.RelationshipsQ6).MaximumLength(1000);
        RuleFor(x => x.BrandQ1).MaximumLength(50);
        RuleFor(x => x.BrandQ2).MaximumLength(10);
        RuleFor(x => x.BrandQ3).MaximumLength(10);
        RuleFor(x => x.BrandQ4).MaximumLength(10);
        RuleFor(x => x.BrandQ5).MaximumLength(100);
        RuleFor(x => x.BrandQ6).MaximumLength(1000);
        RuleFor(x => x.BrandQ7).MaximumLength(1000);
        RuleFor(x => x.TeamQ1).MaximumLength(50);
        RuleFor(x => x.TeamQ2).MaximumLength(10);
        RuleFor(x => x.TeamQ3).MaximumLength(10);
        RuleFor(x => x.TeamQ4).MaximumLength(10);
        RuleFor(x => x.TeamQ5).MaximumLength(1000);
        RuleFor(x => x.TeamQ6).MaximumLength(1000);
        RuleFor(x => x.SolutionQ1).MaximumLength(50);
        RuleFor(x => x.SolutionQ2).MaximumLength(10);
        RuleFor(x => x.SolutionQ3).MaximumLength(10);
        RuleFor(x => x.SolutionQ4).MaximumLength(50);
        RuleFor(x => x.SolutionQ5).MaximumLength(1000);
        RuleFor(x => x.SolutionQ6).MaximumLength(1000);

        RuleFor(x => x.Splits).Must(s => s is null || s.Count <= 20).WithMessage("Informe no máximo 20 splits.");
        RuleForEach(x => x.Splits).SetValidator(new OpportunitySplitFieldsValidator());
        RuleFor(x => x.UtilizarDrmsExistente).MaximumLength(255);
        RuleFor(x => x.NumeroCaseDrms).MaximumLength(50);
        RuleFor(x => x.StatusBck).MaximumLength(255);
        RuleFor(x => x.StatusDesc).MaximumLength(50);
        RuleFor(x => x.StatusSrm).MaximumLength(50);
        RuleFor(x => x.StatusDccs).MaximumLength(50);
        RuleFor(x => x.StatusPmr).MaximumLength(50);
        RuleFor(x => x.StatusDrms).MaximumLength(50);
        RuleFor(x => x.StatusProposta).MaximumLength(50);
        RuleFor(x => x.StatusPaf).MaximumLength(50);
        RuleFor(x => x.StatusEngagement).MaximumLength(50);
        RuleFor(x => x.MotivoEncerramento).MaximumLength(255);
        RuleFor(x => x.ComentarioEncerramento).MaximumLength(2000);
        RuleFor(x => x.ExpectedFrameworkAmount).GreaterThanOrEqualTo(0m).When(x => x.ExpectedFrameworkAmount.HasValue);
        RuleFor(x => x.FrameworkParentOpportunity).MaximumLength(255);
        RuleFor(x => x.RecurringAnos).InclusiveBetween(1, 10).When(x => x.RecurringAnos.HasValue);
        RuleFor(x => x.Competidor).MaximumLength(255);
        RuleFor(x => x.CondicoesIndependencia).MaximumLength(1500);
        RuleFor(x => x.NomeLcsp).MaximumLength(255);
        RuleFor(x => x.LinkSrm).MaximumLength(1000);
        RuleFor(x => x.AnalistaDrms).MaximumLength(255);
        RuleFor(x => x.NumeroEngagementCriado).MaximumLength(100);
        RuleFor(x => x.ReembolsoDespesas).MaximumLength(100);
        RuleFor(x => x.StatusCriacaoOportunidade).MaximumLength(50);
        RuleFor(x => x.NumeroEngagementPai).MaximumLength(50);
        RuleFor(x => x.NumeroEngagementAditivo).MaximumLength(50);
        RuleFor(x => x.OportunidadeJaCriada).MaximumLength(10);
        RuleFor(x => x.ValorAnualRecorrente).GreaterThanOrEqualTo(0m).When(x => x.ValorAnualRecorrente.HasValue);
        RuleFor(x => x.ValidacaoDrmsHub).MaximumLength(20);
        RuleFor(x => x.StatusAtendimento).MaximumLength(50);
        RuleFor(x => x.AnalistaAtendimentoNome).MaximumLength(255);
        RuleFor(x => x.AnalistaAtendimentoEmail).MaximumLength(255);
        RuleFor(x => x.StatusTextoBck).MaximumLength(500);
        RuleFor(x => x.AberturaNovoEngagement).MaximumLength(10);
        RuleFor(x => x.NumeroEngagementOrigem).MaximumLength(50);
        RuleFor(x => x.StatusTextoIndependencia).MaximumLength(500);
        RuleFor(x => x.StatusTextoRisco).MaximumLength(500);
        RuleFor(x => x.StatusTextoOrcamento).MaximumLength(500);
        RuleFor(x => x.IdSrm).MaximumLength(100);
        RuleFor(x => x.AcaoASerTomada).MaximumLength(500);
        RuleFor(x => x.DescricaoOportunidadePt).MaximumLength(2000);
        RuleFor(x => x.DescricaoOportunidadeIngles).MaximumLength(2000);
        RuleFor(x => x.LinkDccs).MaximumLength(1000);
        RuleFor(x => x.ComentarioValidacaoDrms).MaximumLength(500);
        RuleFor(x => x.AlliancePartner).MaximumLength(255);
        RuleFor(x => x.ReferralSourceCategory).MaximumLength(255);
        RuleFor(x => x.PrimaryReferralSource).MaximumLength(255);
        RuleFor(x => x.PrimaryReferralSourceContact).MaximumLength(255);
        RuleFor(x => x.DccsExistente).MaximumLength(3);
        RuleFor(x => x.PricingQ1).MaximumLength(50);
        RuleFor(x => x.PricingQ2).MaximumLength(10);
        RuleFor(x => x.PricingQ3).MaximumLength(50);
        RuleFor(x => x.PricingQ4).MaximumLength(10);
        RuleFor(x => x.PricingQ5).MaximumLength(50);
        RuleFor(x => x.PricingQ6).MaximumLength(1000);
        RuleFor(x => x.PricingQ7).MaximumLength(1000);
        RuleFor(x => x.OralsQ1).MaximumLength(50);
        RuleFor(x => x.OralsQ2).MaximumLength(10);
        RuleFor(x => x.OralsQ3).MaximumLength(10);
        RuleFor(x => x.OralsQ4).MaximumLength(10);
        RuleFor(x => x.OralsQ5).MaximumLength(1000);
        RuleFor(x => x.OralsQ6).MaximumLength(1000);
        RuleFor(x => x.GupInformada).MaximumLength(255);
        RuleFor(x => x.ConfirmacaoEnvolvidosBck).MaximumLength(10);
        RuleFor(x => x.NumeroDrmsAnterior).MaximumLength(50);
        RegrasExtras();
    }

    partial void RegrasExtras();
}
