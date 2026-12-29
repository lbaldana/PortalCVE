using FluentValidation;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.Submit;

public record SubmitOpportunityCommand(long Id) : IRequest<OpportunityResponse>;

public class SubmitOpportunityValidator : AbstractValidator<SubmitOpportunityCommand>
{
    public SubmitOpportunityValidator() => RuleFor(x => x.Id).GreaterThan(0);
}
