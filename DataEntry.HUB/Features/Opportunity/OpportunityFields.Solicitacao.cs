namespace DataEntry.HUB.Features.Opportunity;

public partial record OpportunityFields
{
    // Mesmo dado do ID Oportunidade (coluna JupiterOpportunityId); gravado em GravacaoOportunidade enquanto a solicitação é rascunho
    public string? NumeroOportunidade { get; init; }
}
