using FluentValidation;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.Update;

public record UpdateOpportunityCommand : OpportunityFields, IRequest<OpportunityResponse>
{
    public long Id { get; init; }
    public DateTime? VersaoLida { get; init; }
}

public class UpdateOpportunityValidator : AbstractValidator<UpdateOpportunityCommand>
{
    public UpdateOpportunityValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        Include(new OpportunityFieldsValidator());
    }
}
