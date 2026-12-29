namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Pesquisa QSA do KYC-BCK: só o HUB inclui e remove. CPF gravado só com os dígitos.
public class HUBOpportunityPesquisaQsa
{
    public long Id { get; private set; }
    public long HUBOpportunityId { get; private set; }
    public string NomeCompleto { get; set; } = string.Empty;
    public string Funcao { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public int Ordem { get; set; }
    public string CriadoPorEmail { get; private set; } = string.Empty;
    public DateTime DataCriacao { get; private set; }

    public void RegistrarCriacao(string email, DateTime agoraUtc)
    {
        CriadoPorEmail = email;
        DataCriacao = agoraUtc;
    }

    public void ManterCriacao(HUBOpportunityPesquisaQsa anterior)
    {
        CriadoPorEmail = anterior.CriadoPorEmail;
        DataCriacao = anterior.DataCriacao;
    }
}
