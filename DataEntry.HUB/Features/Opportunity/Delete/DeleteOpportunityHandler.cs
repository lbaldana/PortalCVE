using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DataEntry.HUB.Features.Opportunity.Delete;

public class DeleteOpportunityHandler(
    IHUBOpportunityRepository repositorio,
    ICurrentUser usuario,
    TimeProvider relogio,
    ILogger<DeleteOpportunityHandler> logger)
    : IRequestHandler<DeleteOpportunityCommand, OpportunityResponse>
{
    public async Task<OpportunityResponse> Handle(DeleteOpportunityCommand command, CancellationToken cancellationToken)
    {
        var oportunidade = await repositorio.ObterComAcessoAsync(command.Id, usuario.Email, cancellationToken)
                           ?? throw new NotFoundException("Solicitação não encontrada.");

        await AcessoSomenteLeitura.ConferirAsync(repositorio, command.Id, usuario.Email, cancellationToken);
        oportunidade.Excluir(usuario.Email, relogio.GetUtcNow().UtcDateTime);
        await repositorio.SalvarAsync(cancellationToken);

        logger.LogInformation("Solicitação HUB {Id} excluída (lógica)", oportunidade.Id);
        return OpportunityResponse.From(oportunidade);
    }
}
