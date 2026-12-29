namespace DataEntry.HUB.Features.Opportunity;

public partial record OpportunityResponse
{
    // Criador ou HUB, solicitação não excluída (preenchido na leitura da solicitação)
    public bool PodeEditarIdIntegracao { get; init; }
}
