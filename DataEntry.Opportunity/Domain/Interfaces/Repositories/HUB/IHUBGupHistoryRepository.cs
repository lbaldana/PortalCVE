using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;

public interface IHUBGupHistoryRepository
{
    Task<(IReadOnlyList<HUBOpportunityGupHistory> Itens, int Total)> ListarAsync(long oportunidadeId, int pagina, int tamanhoPagina, CancellationToken cancellationToken);
    Task<HUBOpportunityGupHistory?> ObterAsync(long id, CancellationToken cancellationToken);
    Task<HUBOpportunityGupHistory?> UltimoAsync(long oportunidadeId, CancellationToken cancellationToken);
    Task AdicionarAsync(HUBOpportunityGupHistory historico, CancellationToken cancellationToken);
    Task SalvarAsync(CancellationToken cancellationToken);
}
