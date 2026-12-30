using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.GupHistory.Create;

public sealed class CreateGupHistoryHandler(
    IHUBGupHistoryRepository historicos,
    IHUBOpportunityRepository oportunidades,
    IClienteCadastro cadastro,
    IPerfilUsuario perfil,
    ICurrentUser usuario,
    TimeProvider relogio)
    : IRequestHandler<CreateGupHistoryCommand, GupHistoryResponse?>
{
    // O cliente não foi achado no cadastro (ou o cadastro não respondeu): não é nenhum ClientStatusEnum
    private const int SemStatus = 0;

    public async Task<GupHistoryResponse?> Handle(CreateGupHistoryCommand command, CancellationToken cancellationToken)
    {
        if (!await perfil.EhHubAsync(cancellationToken))
            throw new AcessoNegadoException("Somente Central de Cadastro ou Administrador registra alteração de GUP.");
        var oportunidade = await oportunidades.ObterComAcessoAsync(command.OportunidadeId, usuario.Email, cancellationToken)
            ?? throw new NotFoundException("Solicitação não encontrada.");

        var gupNovo = Ajustar(command.GupNovo);
        if (gupNovo is null)
            return null;
        var ultimo = await historicos.UltimoAsync(command.OportunidadeId, cancellationToken);
        if (ultimo?.GupNovo == gupNovo)
            return null;

        var cliente = await cadastro.GupAsync(oportunidade.ClienteId, oportunidade.Documento, cancellationToken);
        // Primeira alteração: o anterior é o GUP do cadastro do cliente
        var gupAnterior = ultimo?.GupNovo ?? Ajustar(cliente?.Gup) ?? Ajustar(oportunidade.GUP);

        var historico = HUBOpportunityGupHistory.Criar(command.OportunidadeId, gupAnterior, gupNovo, usuario.Email,
            cliente?.Status ?? SemStatus, relogio.GetUtcNow().UtcDateTime);
        await historicos.AdicionarAsync(historico, cancellationToken);
        return GupHistoryResponse.De(historico);
    }

    private static string? Ajustar(string? gup)
    {
        var texto = gup?.Trim();
        if (string.IsNullOrEmpty(texto))
            return null;
        return texto.Length > HUBOpportunityGupHistory.TamanhoMaximoGup ? texto[..HUBOpportunityGupHistory.TamanhoMaximoGup] : texto;
    }
}
