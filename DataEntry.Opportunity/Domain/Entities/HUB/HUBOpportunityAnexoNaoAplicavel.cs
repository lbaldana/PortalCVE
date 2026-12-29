namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Tipo de anexo do KYC-BCK marcado pelo HUB como não aplicável à solicitação (sem arquivo). Desmarcar apaga a linha.
public class HUBOpportunityAnexoNaoAplicavel
{
    public long HUBOpportunityId { get; private set; }
    public int CategoriaId { get; set; }
    public string MarcadoPorEmail { get; set; } = string.Empty;
    public DateTime DataMarcacao { get; set; }
}
