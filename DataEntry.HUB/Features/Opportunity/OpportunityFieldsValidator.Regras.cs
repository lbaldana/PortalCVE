using DataEntry.Opportunity.Domain.Entities.HUB;
using FluentValidation;

namespace DataEntry.HUB.Features.Opportunity;

// Regras de formato dos campos de Dados Gerais (400 por campo)
public partial class OpportunityFieldsValidator
{
    private void RegrasDeNegocio()
    {
        RuleFor(x => x.PercentualSalesManager).Must(DuasCasas).WithMessage("Use no máximo 2 casas decimais.");
        RuleFor(x => x.PercentualSalesPartner).Must(DuasCasas).WithMessage("Use no máximo 2 casas decimais.");

        // Ordem de Expected Close, Project Start e End e das datas do BCK: GravacaoOportunidade (dado antigo inalterado não bloqueia o rascunho)
        RuleFor(x => x.FrameworkEndDate).GreaterThanOrEqualTo(x => x.FrameworkStartDate!.Value)
            .WithMessage("Framework Duration End Date não pode ser antes da Start Date.")
            .When(x => x.FrameworkEndDate.HasValue && x.FrameworkStartDate.HasValue);
        RuleFor(x => x.OportunidadePredecessora).MaximumLength(255);
        // Confirmação do KYC-BCK (25/11): caixa de marcar, Yes ou No
        RuleFor(x => x.ConfirmacaoEnvolvidosBck).Must(v => v is null || v == "Yes" || v == "No")
            .WithMessage("A confirmação das pessoas envolvidas aceita só Yes ou No.");
        RuleFor(x => x.RecurringValores).Must(l => l is null || l.Count <= HUBBasicInformation.RecurringAnosMaximo)
            .WithMessage("Informe no máximo 10 valores anuais.");
        RuleForEach(x => x.RecurringValores).Must(v => v is null or >= 0m).WithMessage("O valor do ano não pode ser negativo.");
        RuleFor(x => x.BillingArrangements).Must(l => l is null || l.Count <= 20).WithMessage("Escolha no máximo 20 opções de Billing Arrangement.");
        RuleForEach(x => x.BillingArrangements).MaximumLength(255);

        RuleFor(x => x.NumeroOportunidade).MaximumLength(50)
            .Must(v => v is null || !v.Trim().Any(char.IsWhiteSpace)).WithMessage("O Número da Oportunidade não pode ter espaço.");
        RuleFor(x => x.TeamMembers).Must(l => l is null || l.Count <= 50).WithMessage("Informe no máximo 50 membros.");
        RuleForEach(x => x.TeamMembers).ChildRules(item =>
        {
            item.RuleFor(m => m.UsuarioEmail).MaximumLength(256);
            item.RuleFor(m => m.UsuarioNome).MaximumLength(256);
            item.RuleFor(m => m.PapelOportunidade).MaximumLength(100);
            item.RuleFor(m => m.PapelSalesCredit).MaximumLength(100);
            item.RuleFor(m => m.AcessoOportunidade).MaximumLength(20);
            item.RuleFor(m => m.ParticipacaoPercentual).InclusiveBetween(0m, 100m).When(m => m.ParticipacaoPercentual.HasValue);
            item.RuleFor(m => m.SalesCreditPercentual).InclusiveBetween(0m, 100m).When(m => m.SalesCreditPercentual.HasValue);
        });
        RuleFor(x => x.ValorAnualRecorrente).LessThanOrEqualTo(999_999_999_999_999m).When(x => x.ValorAnualRecorrente.HasValue)
            .WithMessage("Estimated Global Annual Fees acima do limite.");
        RuleFor(x => x.NumEnvioPAF).GreaterThanOrEqualTo(0).When(x => x.NumEnvioPAF.HasValue);
        RuleFor(x => x.DccsExistente).Must(v => string.IsNullOrWhiteSpace(v) || HUBIndependencia.DccsSim(v) || HUBIndependencia.DccsNao(v))
            .WithMessage("DCCS existente? aceita Sim ou Não.");
        // Analista DCCS: mesmo limite da coluna (NVARCHAR(255)), conferido antes de gravar (400 no campo)
        RuleFor(x => x.AnalistaDCCs).MaximumLength(255);
        RuleFor(x => x.RiscoCliente).MaximumLength(255);
        RuleFor(x => x.RiscoTrabalho).MaximumLength(255);
        RuleFor(x => x.CondicoesIndependencia).Must(HUBIndependencia.NenhumaExclusiva)
            .WithMessage("\"Nenhuma das condições acima se aplica\" não pode ser marcada junto com as demais opções.");

        // Pessoas e status das abas: conferidos ao gravar, só no valor que mudou (GravacaoOportunidade); o valor antigo salvo não bloqueia
    }

    private static bool DuasCasas(decimal? valor) => valor is null || decimal.Round(valor.Value, 2) == valor.Value;
}
