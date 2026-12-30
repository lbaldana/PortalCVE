using MediatR;

namespace DataEntry.HUB.Features.Opportunity.GupHistory.Update;

// Validação do GUP: só preenche UsuarioValidacaoGup
public sealed record UpdateGupHistoryCommand(long Id) : IRequest<GupHistoryResponse>;
