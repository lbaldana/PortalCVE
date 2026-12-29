using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.Update;

public class UpdateOpportunityHandler(IHUBOpportunityRepository repositorio, ICurrentUser usuario, TimeProvider relogio, GravacaoOportunidade gravacao, IPerfilUsuario perfil)
    : IRequestHandler<UpdateOpportunityCommand, OpportunityResponse>
{
    public async Task<OpportunityResponse> Handle(UpdateOpportunityCommand command, CancellationToken cancellationToken)
    {
        var oportunidade = await repositorio.ObterComAcessoAsync(command.Id, usuario.Email, cancellationToken)
                           ?? throw new NotFoundException("Solicitação não encontrada.");

        await AcessoSomenteLeitura.ConferirAsync(repositorio, command.Id, usuario.Email, cancellationToken);
        oportunidade.ConferirVersaoLida(command.VersaoLida, await perfil.EhHubAsync(cancellationToken));
        await gravacao.AlterarAsync(oportunidade, command, relogio.GetUtcNow().UtcDateTime, cancellationToken);
        await repositorio.SalvarAsync(cancellationToken);

        return OpportunityResponse.From(oportunidade);
    }
}
