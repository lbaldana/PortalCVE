using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.HUB.Features.Opportunity;

// Número de envio da PAF: coluna antiga que voltou à tela na aba Orçamento
public partial record OpportunityFields
{
    public long? NumEnvioPAF { get; init; }

    private void CompletarOrcamento(HUBOpportunity o) => o.NumEnvioPAF = NumEnvioPAF;
}
