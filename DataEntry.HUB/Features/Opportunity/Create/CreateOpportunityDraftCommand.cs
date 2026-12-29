using FluentValidation;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.Create;

public record CreateOpportunityDraftCommand : OpportunityFields, IRequest<OpportunityResponse>;

public class CreateOpportunityDraftValidator : AbstractValidator<CreateOpportunityDraftCommand>
{
    public CreateOpportunityDraftValidator() => Include(new OpportunityFieldsValidator());
}
