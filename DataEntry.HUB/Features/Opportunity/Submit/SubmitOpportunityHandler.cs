using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DataEntry.HUB.Features.Opportunity.Submit;

public class SubmitOpportunityHandler(
    IHUBOpportunityRepository repositorio,
    ICurrentUser usuario,
    IPerfilUsuario perfil,
    TimeProvider relogio,
    ILogger<SubmitOpportunityHandler> logger)
    : IRequestHandler<SubmitOpportunityCommand, OpportunityResponse>
{
    public async Task<OpportunityResponse> Handle(SubmitOpportunityCommand command, CancellationToken cancellationToken)
    {
        var oportunidade = await repositorio.ObterComAcessoAsync(command.Id, usuario.Email, cancellationToken)
                           ?? throw new NotFoundException("Solicitação não encontrada.");

        await AcessoSomenteLeitura.ConferirAsync(repositorio, command.Id, usuario.Email, cancellationToken);
        oportunidade.Submeter(usuario.Email, relogio.GetUtcNow().UtcDateTime, await perfil.EhHubAsync(cancellationToken));
        await repositorio.SalvarAsync(cancellationToken);

        logger.LogInformation("Solicitação HUB {Id} submetida", oportunidade.Id);
        return OpportunityResponse.From(oportunidade);
    }
}
