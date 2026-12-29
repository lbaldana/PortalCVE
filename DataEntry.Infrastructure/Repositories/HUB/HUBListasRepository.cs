using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories.HUB;

public class HUBListasRepository(DataEntryDbContext context) : IHUBListasRepository
{
    #region opções (HUB.ERSOpcoesEscolha)

    public Task<ERSOpcoesEscolha?> ObterOpcaoAsync(long id, CancellationToken cancellationToken)
        => context.ERSOpcoesEscolha.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<ERSOpcoesEscolha>> ListarOpcoesPorCampoAsync(string nomeInterno, CancellationToken cancellationToken)
        => await context.ERSOpcoesEscolha.AsNoTracking()
            .Where(x => x.NomeInterno == nomeInterno)
            .OrderBy(x => x.Ordem).ThenBy(x => x.Opcao)
            .ToListAsync(cancellationToken);

    public Task<(IReadOnlyList<ERSOpcoesEscolha> Itens, int Total)> ListarOpcoesAsync(int pagina, int tamanhoPagina, CancellationToken cancellationToken)
        => Paginar(context.ERSOpcoesEscolha.AsNoTracking().OrderBy(x => x.NomeInterno).ThenBy(x => x.Ordem).ThenBy(x => x.Id), pagina, tamanhoPagina, cancellationToken);

    #endregion

    #region Service Lines

    public Task<HUBServiceLineL3?> ObterServiceLineL3Async(long id, CancellationToken cancellationToken)
        => context.ServiceLineL3.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<HUBServiceLineL3>> ListarServiceLineL3PorNomeAsync(string serviceLineL3, CancellationToken cancellationToken)
        => await context.ServiceLineL3.AsNoTracking().Where(x => x.ServiceLineL3 == serviceLineL3).OrderBy(x => x.Id).ToListAsync(cancellationToken);

    public Task<(IReadOnlyList<HUBServiceLineL3> Itens, int Total)> ListarServiceLineL3Async(int pagina, int tamanhoPagina, CancellationToken cancellationToken)
        => Paginar(context.ServiceLineL3.AsNoTracking().OrderBy(x => x.ServiceLineL3).ThenBy(x => x.Id), pagina, tamanhoPagina, cancellationToken);

    public Task<HUBServiceLineL4?> ObterServiceLineL4Async(long id, CancellationToken cancellationToken)
        => context.ServiceLineL4.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<HUBServiceLineL4>> ListarServiceLineL4PorL3Async(string serviceLineL3, CancellationToken cancellationToken)
        => await context.ServiceLineL4.AsNoTracking().Where(x => x.ServiceLineL3 == serviceLineL3).OrderBy(x => x.ServiceLineL4).ToListAsync(cancellationToken);

    public Task<(IReadOnlyList<HUBServiceLineL4> Itens, int Total)> ListarServiceLineL4Async(int pagina, int tamanhoPagina, CancellationToken cancellationToken)
        => Paginar(context.ServiceLineL4.AsNoTracking().OrderBy(x => x.ServiceLineL3).ThenBy(x => x.ServiceLineL4).ThenBy(x => x.Id), pagina, tamanhoPagina, cancellationToken);

    public async Task<IReadOnlyList<HUBServiceLineL5>> ListarServiceLineL5PorL4Async(string serviceLineL4, CancellationToken cancellationToken)
        => await context.ServiceLineL5.AsNoTracking().Where(x => x.ServiceLineL4 == serviceLineL4).OrderBy(x => x.ServiceLineL5).ToListAsync(cancellationToken);

    public Task<(IReadOnlyList<HUBServiceLineL5> Itens, int Total)> ListarServiceLineL5Async(int pagina, int tamanhoPagina, CancellationToken cancellationToken)
        => Paginar(context.ServiceLineL5.AsNoTracking().OrderBy(x => x.ServiceLineL4).ThenBy(x => x.ServiceLineL5).ThenBy(x => x.Id), pagina, tamanhoPagina, cancellationToken);

    #endregion

    private static async Task<(IReadOnlyList<T> Itens, int Total)> Paginar<T>(IQueryable<T> consulta, int pagina, int tamanhoPagina, CancellationToken cancellationToken)
    {
        var total = await consulta.CountAsync(cancellationToken);
        var itens = await consulta.Skip((pagina - 1) * tamanhoPagina).Take(tamanhoPagina).ToListAsync(cancellationToken);
        return (itens, total);
    }
}
