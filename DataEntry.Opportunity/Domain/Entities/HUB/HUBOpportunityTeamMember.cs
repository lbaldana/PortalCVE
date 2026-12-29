namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Team Member da solicitação: membro ativo vê a solicitação; Read/Write edita como quem já tem acesso
public class HUBOpportunityTeamMember
{
    // Read/Write segue a regra de quem vê; qualquer outro acesso só visualiza
    public const string AcessoLeituraEscrita = "Read/Write";

    public long Id { get; private set; }
    public long HUBOpportunityId { get; private set; }
    public string UsuarioEmail { get; set; } = string.Empty;
    public string? UsuarioNome { get; set; }
    public string? PapelOportunidade { get; set; }
    public decimal? ParticipacaoPercentual { get; set; }
    public string? PapelSalesCredit { get; set; }
    public decimal? SalesCreditPercentual { get; set; }
    public string? AcessoOportunidade { get; set; }
    public bool TeamAdmin { get; set; }
    public bool Ativo { get; set; } = true;
    public string CriadoPorEmail { get; private set; } = string.Empty;
    public DateTime DataCriacao { get; private set; }

    public void ManterCriacao(HUBOpportunityTeamMember anterior)
    {
        CriadoPorEmail = anterior.CriadoPorEmail;
        DataCriacao = anterior.DataCriacao;
    }

    public void RegistrarCriacao(string email, DateTime agoraUtc)
    {
        CriadoPorEmail = email;
        DataCriacao = agoraUtc;
    }
}
