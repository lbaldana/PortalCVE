using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;

public interface IHUBOpportunityRepository
{
    void Adicionar(HUBOpportunity oportunidade);

    Task<HUBOpportunity?> ObterComAcessoAsync(long id, string usuarioEmail, CancellationToken cancellationToken);

    Task<(IReadOnlyList<OpportunityListItem> Itens, int Total)> ListarComAcessoAsync(string usuarioEmail, HUBOpportunityFiltro filtro, int pagina, int tamanhoPagina, CancellationToken cancellationToken);

    // Membro Read-Only do Team Member que não tem acesso pela regra do criador e do projeto: só visualiza
    Task<bool> SomenteLeituraAsync(long id, string usuarioEmail, CancellationToken cancellationToken);

    Task<IReadOnlyList<AnalistaResumo>> AnalistasComAcessoAsync(string usuarioEmail, CancellationToken cancellationToken);

    Task<OpportunityResumo> ResumirComAcessoAsync(string usuarioEmail, HUBOpportunityFiltro filtro, CancellationToken cancellationToken);

    // Outra solicitação não excluída com o mesmo ID Oportunidade (qualquer usuário); null = livre
    Task<long?> ObterIdComIdIntegracaoAsync(string idIntegracao, long idAtual, CancellationToken cancellationToken);

    Task SalvarAsync(CancellationToken cancellationToken);
}
