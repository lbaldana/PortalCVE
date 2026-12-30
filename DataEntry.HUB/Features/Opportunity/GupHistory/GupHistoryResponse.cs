using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.HUB.Features.Opportunity.GupHistory;

public sealed record GupHistoryResponse(long Id, long HUBOpportunityId, string? GupAnterior, string GupNovo, string UsuarioAlteracaoGup,
    DateTime DataHoraAlteracao, int StatusCadastroAlteracao, string? UsuarioValidacaoGup)
{
    public static GupHistoryResponse De(HUBOpportunityGupHistory h)
        => new(h.Id, h.HUBOpportunityId, h.GupAnterior, h.GupNovo, h.UsuarioAlteracaoGup, h.DataHoraAlteracao, h.StatusCadastroAlteracao, h.UsuarioValidacaoGup);
}
