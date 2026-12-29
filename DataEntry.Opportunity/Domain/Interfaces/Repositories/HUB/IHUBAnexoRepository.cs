using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;

public interface IHUBAnexoRepository
{
    Task<IReadOnlyList<HUBOpportunityAnexoCategoria>> CategoriasAtivasAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<HUBOpportunityAnexo>> ListarAsync(long oportunidadeId, CancellationToken cancellationToken);
    Task<HUBOpportunityAnexo?> ObterAsync(long anexoId, CancellationToken cancellationToken);
    Task<byte[]?> ConteudoAsync(long anexoId, CancellationToken cancellationToken);
    Task AdicionarAsync(HUBOpportunityAnexo anexo, byte[] conteudo, CancellationToken cancellationToken);
    Task SalvarAsync(CancellationToken cancellationToken);
}
