using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;

namespace DataEntry.HUB.Features.Opportunity;

// Membro Read-Only do Team Member: vê a solicitação, mas não altera, não submete e não exclui
public static class AcessoSomenteLeitura
{
    public const string Mensagem = "Seu acesso a esta solicitação é somente leitura (Team Member Read-Only).";

    public static async Task ConferirAsync(IHUBOpportunityRepository repositorio, long id, string usuarioEmail, CancellationToken cancellationToken)
    {
        if (await repositorio.SomenteLeituraAsync(id, usuarioEmail, cancellationToken))
            throw new BusinessRuleException(Mensagem);
    }
}
