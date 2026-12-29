using FluentValidation;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.Get;

public record GetOpportunityQuery(long Id) : IRequest<OpportunityResponse>;

public class GetOpportunityValidator : AbstractValidator<GetOpportunityQuery>
{
    public GetOpportunityValidator() => RuleFor(x => x.Id).GreaterThan(0);
}
