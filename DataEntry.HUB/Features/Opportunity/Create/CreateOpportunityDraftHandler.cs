using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DataEntry.HUB.Features.Opportunity.Create;

public class CreateOpportunityDraftHandler(
    IHUBOpportunityRepository repositorio,
    ICurrentUser usuario,
    GravacaoOportunidade gravacao,
    TimeProvider relogio,
    ILogger<CreateOpportunityDraftHandler> logger)
    : IRequestHandler<CreateOpportunityDraftCommand, OpportunityResponse>
{
    public async Task<OpportunityResponse> Handle(CreateOpportunityDraftCommand command, CancellationToken cancellationToken)
    {
        GravacaoOportunidade.ConferirStageNaCriacao(command);
        var agora = relogio.GetUtcNow().UtcDateTime;

        var oportunidade = HUBOpportunity.CriarRascunho(usuario.Email, agora);
        await gravacao.AlterarAsync(oportunidade, command, agora, cancellationToken);

        repositorio.Adicionar(oportunidade);
        await repositorio.SalvarAsync(cancellationToken);

        logger.LogInformation("Solicitação HUB {Id} criada em rascunho", oportunidade.Id);
        return OpportunityResponse.From(oportunidade);
    }
}
