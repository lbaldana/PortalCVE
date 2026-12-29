using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.List;

public record ResumoOpportunitiesQuery(string? Termo = null) : IRequest<OpportunityResumo>;

public class ResumoOpportunitiesHandler(IHUBOpportunityRepository repositorio, ICurrentUser usuario)
    : IRequestHandler<ResumoOpportunitiesQuery, OpportunityResumo>
{
    public Task<OpportunityResumo> Handle(ResumoOpportunitiesQuery query, CancellationToken cancellationToken)
        => repositorio.ResumirComAcessoAsync(usuario.Email, new HUBOpportunityFiltro(null, query.Termo), cancellationToken);
}
