namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Histórico de alterações do GUP (MUD-131): sem exclusão; só a validação é preenchida depois
public class HUBOpportunityGupHistory
{
    public const int TamanhoMaximoGup = 255;

    public long Id { get; private set; }
    public long HUBOpportunityId { get; private set; }
    public string? GupAnterior { get; private set; }
    public string GupNovo { get; private set; } = string.Empty;
    public string UsuarioAlteracaoGup { get; private set; } = string.Empty;
    public DateTime DataHoraAlteracao { get; private set; }
    public int StatusCadastroAlteracao { get; private set; }
    public string? UsuarioValidacaoGup { get; private set; }

    public static HUBOpportunityGupHistory Criar(long oportunidadeId, string? gupAnterior, string gupNovo, string email, int statusCadastro, DateTime agoraUtc)
        => new()
        {
            HUBOpportunityId = oportunidadeId,
            GupAnterior = gupAnterior,
            GupNovo = gupNovo,
            UsuarioAlteracaoGup = email,
            StatusCadastroAlteracao = statusCadastro,
            DataHoraAlteracao = agoraUtc
        };

    public void Validar(string email) => UsuarioValidacaoGup = email;
}
