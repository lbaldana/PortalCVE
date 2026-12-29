using FluentValidation;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.Delete;

public record DeleteOpportunityCommand(long Id) : IRequest<OpportunityResponse>;

public class DeleteOpportunityValidator : AbstractValidator<DeleteOpportunityCommand>
{
    public DeleteOpportunityValidator() => RuleFor(x => x.Id).GreaterThan(0);
}
