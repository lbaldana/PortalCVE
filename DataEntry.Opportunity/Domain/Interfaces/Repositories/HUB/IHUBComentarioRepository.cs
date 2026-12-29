using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;

public interface IHUBComentarioRepository
{
    Task<IReadOnlyList<HUBOpportunityComentario>> ListarAsync(long oportunidadeId, CancellationToken cancellationToken);
    Task AdicionarAsync(HUBOpportunityComentario comentario, CancellationToken cancellationToken);
}
