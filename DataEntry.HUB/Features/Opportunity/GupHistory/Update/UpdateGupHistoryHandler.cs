using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.GupHistory.Update;

public sealed class UpdateGupHistoryHandler(
    IHUBGupHistoryRepository historicos,
    IHUBOpportunityRepository oportunidades,
    IPerfilUsuario perfil,
    ICurrentUser usuario)
    : IRequestHandler<UpdateGupHistoryCommand, GupHistoryResponse>
{
    public async Task<GupHistoryResponse> Handle(UpdateGupHistoryCommand command, CancellationToken cancellationToken)
    {
        if (!await perfil.EhHubAsync(cancellationToken))
            throw new AcessoNegadoException("Somente Central de Cadastro ou Administrador valida o GUP.");
        var historico = await historicos.ObterAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException("Registro de GUP não encontrado.");
        _ = await oportunidades.ObterComAcessoAsync(historico.HUBOpportunityId, usuario.Email, cancellationToken)
            ?? throw new NotFoundException("Registro de GUP não encontrado.");

        // Por enquanto quem alterou também pode validar (regra definitiva depois do teste)
        historico.Validar(usuario.Email);
        await historicos.SalvarAsync(cancellationToken);
        return GupHistoryResponse.De(historico);
    }
}
