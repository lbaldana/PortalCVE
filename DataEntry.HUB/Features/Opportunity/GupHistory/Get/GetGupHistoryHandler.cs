using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.GupHistory.Get;

public sealed class GetGupHistoryHandler(IHUBGupHistoryRepository historicos, IHUBOpportunityRepository oportunidades, ICurrentUser usuario)
    : IRequestHandler<GetGupHistoryQuery, GupHistoryResponse>
{
    public async Task<GupHistoryResponse> Handle(GetGupHistoryQuery query, CancellationToken cancellationToken)
    {
        var historico = await historicos.ObterAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException("Registro de GUP não encontrado.");
        _ = await oportunidades.ObterComAcessoAsync(historico.HUBOpportunityId, usuario.Email, cancellationToken)
            ?? throw new NotFoundException("Registro de GUP não encontrado.");
        return GupHistoryResponse.De(historico);
    }
}
