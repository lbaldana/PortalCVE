using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories.HUB;

public class HUBGupHistoryRepository(DataEntryDbContext context) : IHUBGupHistoryRepository
{
    public async Task<(IReadOnlyList<HUBOpportunityGupHistory> Itens, int Total)> ListarAsync(long oportunidadeId, int pagina, int tamanhoPagina, CancellationToken cancellationToken)
    {
        var consulta = DaSolicitacao(oportunidadeId).AsNoTracking();
        var total = await consulta.CountAsync(cancellationToken);
        var itens = await MaisRecentesPrimeiro(consulta)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancellationToken);
        return (itens, total);
    }

    // Com rastreamento: o PUT altera o registro e chama SalvarAsync
    public async Task<HUBOpportunityGupHistory?> ObterAsync(long id, CancellationToken cancellationToken)
        => await context.HUBOpportunityGupHistories.FirstOrDefaultAsync(h => h.Id == id, cancellationToken);

    public async Task<HUBOpportunityGupHistory?> UltimoAsync(long oportunidadeId, CancellationToken cancellationToken)
        => await MaisRecentesPrimeiro(DaSolicitacao(oportunidadeId).AsNoTracking()).FirstOrDefaultAsync(cancellationToken);

    public async Task AdicionarAsync(HUBOpportunityGupHistory historico, CancellationToken cancellationToken)
    {
        context.HUBOpportunityGupHistories.Add(historico);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task SalvarAsync(CancellationToken cancellationToken)
        => await context.SaveChangesAsync(cancellationToken);

    private IQueryable<HUBOpportunityGupHistory> DaSolicitacao(long oportunidadeId)
        => context.HUBOpportunityGupHistories.Where(h => h.HUBOpportunityId == oportunidadeId);

    private static IQueryable<HUBOpportunityGupHistory> MaisRecentesPrimeiro(IQueryable<HUBOpportunityGupHistory> consulta)
        => consulta.OrderByDescending(h => h.DataHoraAlteracao).ThenByDescending(h => h.Id);
}
