using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.HUB.Features.Opportunity;

public partial record OpportunityResponse
{
    public IReadOnlyList<string> BillingArrangements { get; init; } = [];
    public string? OportunidadePredecessora { get; init; }
    public IReadOnlyList<decimal?> RecurringValores { get; init; } = [];

    // Sem a coluna nova preenchida, vale o valor único da coluna antiga (BillingArrangement)
    private static IReadOnlyList<string> LerBillingArrangements(HUBOpportunity o)
        => o.BillingArrangementJson is not null ? ListasKycJson.Ler<string>(o.BillingArrangementJson)
            : string.IsNullOrWhiteSpace(o.BillingArrangement) ? [] : [o.BillingArrangement.Trim()];
}
