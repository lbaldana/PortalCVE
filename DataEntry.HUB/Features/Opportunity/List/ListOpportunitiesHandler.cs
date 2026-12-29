using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.List;

public class ListOpportunitiesHandler(IHUBOpportunityRepository repositorio, ICurrentUser usuario)
    : IRequestHandler<ListOpportunitiesQuery, PagedResult<OpportunityListItem>>
{
    private const int TamanhoMaximo = 50;

    public async Task<PagedResult<OpportunityListItem>> Handle(ListOpportunitiesQuery query, CancellationToken cancellationToken)
    {
        var (pagina, tamanho) = Paginacao.Normalizar(query.Pagina, query.TamanhoPagina);
        tamanho = Math.Min(tamanho, TamanhoMaximo);

        var filtro = new HUBOpportunityFiltro(query.Status, query.Termo, query.Etapa, query.Tipo, query.StatusCriacao, query.Atendimento, query.Analista);
        var resultado = await repositorio.ListarComAcessoAsync(usuario.Email, filtro, pagina, tamanho, cancellationToken);
        return PagedResult<OpportunityListItem>.From(resultado, pagina, tamanho, item => item);
    }
}

// Exportação: todo o resultado do filtro, com a mesma regra de acesso da listagem
public record ExportarOpportunitiesQuery(int? Status = null, string? Termo = null, int? Etapa = null, string? Tipo = null, string? StatusCriacao = null,
    string? Atendimento = null, string? Analista = null) : IRequest<IReadOnlyList<OpportunityListItem>>;

public class ExportarOpportunitiesHandler(IHUBOpportunityRepository repositorio, ICurrentUser usuario)
    : IRequestHandler<ExportarOpportunitiesQuery, IReadOnlyList<OpportunityListItem>>
{
    public const int Limite = 20000;

    public async Task<IReadOnlyList<OpportunityListItem>> Handle(ExportarOpportunitiesQuery q, CancellationToken cancellationToken)
    {
        var filtro = new HUBOpportunityFiltro(q.Status, q.Termo, q.Etapa, q.Tipo, q.StatusCriacao, q.Atendimento, q.Analista);
        var (itens, _) = await repositorio.ListarComAcessoAsync(usuario.Email, filtro, 1, Limite, cancellationToken);
        return itens;
    }
}
