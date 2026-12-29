using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.List;

public record ListOpportunitiesQuery(int Pagina, int TamanhoPagina, int? Status = null, string? Termo = null, int? Etapa = null, string? Tipo = null, string? StatusCriacao = null, string? Atendimento = null, string? Analista = null)
    : IRequest<PagedResult<OpportunityListItem>>;

public record AnalistasQuery : IRequest<IReadOnlyList<AnalistaResumo>>;

public class AnalistasHandler(IHUBOpportunityRepository repositorio, ICurrentUser usuario) : IRequestHandler<AnalistasQuery, IReadOnlyList<AnalistaResumo>>
{
    public Task<IReadOnlyList<AnalistaResumo>> Handle(AnalistasQuery query, CancellationToken cancellationToken)
        => repositorio.AnalistasComAcessoAsync(usuario.Email, cancellationToken);
}
