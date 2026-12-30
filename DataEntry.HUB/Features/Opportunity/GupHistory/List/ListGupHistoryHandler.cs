using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.GupHistory.List;

public sealed class ListGupHistoryHandler(IHUBGupHistoryRepository historicos, IHUBOpportunityRepository oportunidades, ICurrentUser usuario)
    : IRequestHandler<ListGupHistoryQuery, PagedResult<GupHistoryResponse>>
{
    public async Task<PagedResult<GupHistoryResponse>> Handle(ListGupHistoryQuery query, CancellationToken cancellationToken)
    {
        _ = await oportunidades.ObterComAcessoAsync(query.OportunidadeId, usuario.Email, cancellationToken)
            ?? throw new NotFoundException("Solicitação não encontrada.");

        var (pagina, tamanho) = Paginacao.Normalizar(query.Pagina, query.TamanhoPagina);
        var resultado = await historicos.ListarAsync(query.OportunidadeId, pagina, tamanho, cancellationToken);
        return PagedResult<GupHistoryResponse>.From(resultado, pagina, tamanho, GupHistoryResponse.De);
    }
}
