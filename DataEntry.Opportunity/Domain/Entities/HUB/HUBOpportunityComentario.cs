namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Histórico de comentários da solicitação: sem edição e sem exclusão
public class HUBOpportunityComentario
{
    public const int TamanhoMaximo = 4000;

    public long Id { get; private set; }
    public long HUBOpportunityId { get; private set; }
    public string Comentario { get; private set; } = string.Empty;
    public string CriadoPorEmail { get; private set; } = string.Empty;
    public string? CriadoPorNome { get; private set; }
    public DateTime DataCriacao { get; private set; }

    public static HUBOpportunityComentario Criar(long oportunidadeId, string comentario, string email, string? nome, DateTime agoraUtc)
        => new() { HUBOpportunityId = oportunidadeId, Comentario = comentario, CriadoPorEmail = email, CriadoPorNome = nome, DataCriacao = agoraUtc };
}
