using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.Get;

public class GetOpportunityHandler(IHUBOpportunityRepository repositorio, ICurrentUser usuario, IPerfilUsuario perfil)
    : IRequestHandler<GetOpportunityQuery, OpportunityResponse>
{
    public async Task<OpportunityResponse> Handle(GetOpportunityQuery query, CancellationToken cancellationToken)
    {
        var oportunidade = await repositorio.ObterComAcessoAsync(query.Id, usuario.Email, cancellationToken)
                           ?? throw new NotFoundException("Solicitação não encontrada.");

        if (await repositorio.SomenteLeituraAsync(query.Id, usuario.Email, cancellationToken))
            return OpportunityResponse.From(oportunidade) with { PodeEditar = false, PodeEditarAbas = false, PodeEditarIdIntegracao = false };
        return OpportunityResponse.From(oportunidade) with
        {
            PodeEditarIdIntegracao = oportunidade.PodeSalvarIdIntegracao(await perfil.EhHubAsync(cancellationToken))
        };
    }
}
