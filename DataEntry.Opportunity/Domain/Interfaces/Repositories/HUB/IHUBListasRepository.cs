using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;

public interface IHUBListasRepository
{
    Task<ERSOpcoesEscolha?> ObterOpcaoAsync(long id, CancellationToken cancellationToken);
    Task<IReadOnlyList<ERSOpcoesEscolha>> ListarOpcoesPorCampoAsync(string nomeInterno, CancellationToken cancellationToken);
    Task<(IReadOnlyList<ERSOpcoesEscolha> Itens, int Total)> ListarOpcoesAsync(int pagina, int tamanhoPagina, CancellationToken cancellationToken);

    Task<HUBServiceLineL3?> ObterServiceLineL3Async(long id, CancellationToken cancellationToken);
    Task<IReadOnlyList<HUBServiceLineL3>> ListarServiceLineL3PorNomeAsync(string serviceLineL3, CancellationToken cancellationToken);
    Task<(IReadOnlyList<HUBServiceLineL3> Itens, int Total)> ListarServiceLineL3Async(int pagina, int tamanhoPagina, CancellationToken cancellationToken);

    Task<HUBServiceLineL4?> ObterServiceLineL4Async(long id, CancellationToken cancellationToken);
    Task<IReadOnlyList<HUBServiceLineL4>> ListarServiceLineL4PorL3Async(string serviceLineL3, CancellationToken cancellationToken);
    Task<(IReadOnlyList<HUBServiceLineL4> Itens, int Total)> ListarServiceLineL4Async(int pagina, int tamanhoPagina, CancellationToken cancellationToken);

    Task<IReadOnlyList<HUBServiceLineL5>> ListarServiceLineL5PorL4Async(string serviceLineL4, CancellationToken cancellationToken);
    Task<(IReadOnlyList<HUBServiceLineL5> Itens, int Total)> ListarServiceLineL5Async(int pagina, int tamanhoPagina, CancellationToken cancellationToken);
}
