using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DataEntry.HUB.Features.Opportunity.Submit;

public class SaveAndSubmitOpportunityHandler(
    IHUBOpportunityRepository repositorio,
    ICurrentUser usuario,
    GravacaoOportunidade gravacao,
    TimeProvider relogio,
    ILogger<SaveAndSubmitOpportunityHandler> logger)
    : IRequestHandler<SaveAndSubmitOpportunityCommand, OpportunityResponse>
{
    public async Task<OpportunityResponse> Handle(SaveAndSubmitOpportunityCommand command, CancellationToken cancellationToken)
    {
        var agora = relogio.GetUtcNow().UtcDateTime;
        HUBOpportunity oportunidade;

        if (command.Id is > 0)
        {
            oportunidade = await repositorio.ObterComAcessoAsync(command.Id.Value, usuario.Email, cancellationToken)
                           ?? throw new NotFoundException("Solicitação não encontrada.");
            if (!oportunidade.PodeEditar)
                throw new BusinessRuleException("Esta solicitação já foi submetida.");
            await AcessoSomenteLeitura.ConferirAsync(repositorio, command.Id.Value, usuario.Email, cancellationToken);
            // Rascunho salvo e enviado pela Central ou pelo Administrador com a tela desatualizada: recusado, como no salvar (25/11)
            oportunidade.ConferirVersaoLida(command.VersaoLida, await gravacao.EhHubAsync(cancellationToken));
        }
        else
        {
            GravacaoOportunidade.ConferirStageNaCriacao(command);
            oportunidade = HUBOpportunity.CriarRascunho(usuario.Email, agora);
            repositorio.Adicionar(oportunidade);
        }

        await gravacao.AlterarAsync(oportunidade, command, agora, cancellationToken);
        await gravacao.ConferirListasAsync(command, cancellationToken);
        oportunidade.Submeter(usuario.Email, agora, await gravacao.EhHubAsync(cancellationToken));
        await repositorio.SalvarAsync(cancellationToken);

        logger.LogInformation("Solicitação HUB {Id} submetida", oportunidade.Id);
        return OpportunityResponse.From(oportunidade);
    }
}
