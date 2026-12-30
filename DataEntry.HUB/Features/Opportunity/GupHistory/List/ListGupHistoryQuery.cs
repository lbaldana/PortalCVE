using DataEntry.HUB.Application;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.GupHistory.List;

public sealed record ListGupHistoryQuery(long OportunidadeId, int Pagina, int TamanhoPagina) : IRequest<PagedResult<GupHistoryResponse>>;
