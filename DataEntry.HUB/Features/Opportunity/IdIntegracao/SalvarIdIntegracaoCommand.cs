using FluentValidation;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.IdIntegracao;

// Número da Oportunidade (Retorno da integração): gravado à parte do formulário, em qualquer status (exceto excluída). Vazio apaga o ID.
public record SalvarIdIntegracaoCommand(long Id, string? JupiterOpportunityId) : IRequest<OpportunityResponse>;

public class SalvarIdIntegracaoValidator : AbstractValidator<SalvarIdIntegracaoCommand>
{
    public SalvarIdIntegracaoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.JupiterOpportunityId)
            .Must(v => v!.Trim().Length <= 50).WithMessage("O Número da Oportunidade tem no máximo 50 caracteres.")
            .Must(v => !v!.Trim().Any(char.IsWhiteSpace)).WithMessage("O Número da Oportunidade não pode ter espaço.")
            .When(x => !string.IsNullOrWhiteSpace(x.JupiterOpportunityId));
    }
}
