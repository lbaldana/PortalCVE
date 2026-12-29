using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DataEntry.HUB.Features.Opportunity.IdIntegracao;

public class SalvarIdIntegracaoHandler(
    IHUBOpportunityRepository repositorio,
    ICurrentUser usuario,
    IPerfilUsuario perfil,
    TimeProvider relogio,
    ILogger<SalvarIdIntegracaoHandler> logger)
    : IRequestHandler<SalvarIdIntegracaoCommand, OpportunityResponse>
{
    public async Task<OpportunityResponse> Handle(SalvarIdIntegracaoCommand command, CancellationToken cancellationToken)
    {
        var oportunidade = await repositorio.ObterComAcessoAsync(command.Id, usuario.Email, cancellationToken)
                           ?? throw new NotFoundException("Solicitação não encontrada.");
        await AcessoSomenteLeitura.ConferirAsync(repositorio, command.Id, usuario.Email, cancellationToken);
        var hub = await perfil.EhHubAsync(cancellationToken);
        if (!hub)
            throw new AcessoNegadoException("Somente a Central de Cadastro e o Administrador alteram o Número da Oportunidade.");

        var valor = string.IsNullOrWhiteSpace(command.JupiterOpportunityId) ? null : command.JupiterOpportunityId.Trim();
        if (valor is not null && await repositorio.ObterIdComIdIntegracaoAsync(valor, command.Id, cancellationToken) is { } outra)
            throw new RequestValidationException([new CampoErro("JupiterOpportunityId", $"Este Número da Oportunidade já está em outra solicitação (nº {outra}).")]);

        oportunidade.DefinirIdIntegracao(valor, usuario.Email, hub, relogio.GetUtcNow().UtcDateTime);
        await repositorio.SalvarAsync(cancellationToken);

        logger.LogInformation("Solicitação HUB {Id}: Número da Oportunidade alterado", oportunidade.Id);
        return OpportunityResponse.From(oportunidade) with { PodeEditarIdIntegracao = oportunidade.PodeSalvarIdIntegracao(hub) };
    }
}
