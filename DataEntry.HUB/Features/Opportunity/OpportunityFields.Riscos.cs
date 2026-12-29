using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.HUB.Features.Opportunity;

// Risco do cliente e do trabalho: colunas antigas que voltaram à tela na aba Riscos. Risco Final é calculado na entidade.
public partial record OpportunityFields
{
    public string? RiscoCliente { get; init; }
    public string? RiscoTrabalho { get; init; }

    private void CompletarRiscos(HUBOpportunity o)
    {
        o.RiscoCliente = RiscoCliente;
        o.RiscoTrabalho = RiscoTrabalho;
    }
}
