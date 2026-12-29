using FluentValidation;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.Submit;

public record SaveAndSubmitOpportunityCommand : OpportunityFields, IRequest<OpportunityResponse>
{
    public long? Id { get; init; }
    public DateTime? VersaoLida { get; init; }
}

public class SaveAndSubmitOpportunityValidator : AbstractValidator<SaveAndSubmitOpportunityCommand>
{
    public SaveAndSubmitOpportunityValidator()
    {
        RuleFor(x => x.Id).GreaterThanOrEqualTo(0).When(x => x.Id.HasValue);
        Include(new OpportunityFieldsValidator());
    }
}
