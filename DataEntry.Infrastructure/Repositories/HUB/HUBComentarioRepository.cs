using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories.HUB;

public class HUBComentarioRepository(DataEntryDbContext context) : IHUBComentarioRepository
{
    public async Task<IReadOnlyList<HUBOpportunityComentario>> ListarAsync(long oportunidadeId, CancellationToken cancellationToken)
        => await context.Set<HUBOpportunityComentario>().AsNoTracking()
            .Where(c => c.HUBOpportunityId == oportunidadeId)
            .OrderByDescending(c => c.DataCriacao).ThenByDescending(c => c.Id)
            .ToListAsync(cancellationToken);

    public async Task AdicionarAsync(HUBOpportunityComentario comentario, CancellationToken cancellationToken)
    {
        context.Set<HUBOpportunityComentario>().Add(comentario);
        await context.SaveChangesAsync(cancellationToken);
    }
}
