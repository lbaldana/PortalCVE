using MediatR;

namespace DataEntry.HUB.Features.Opportunity.GupHistory.Create;

// Resposta null: nada a gravar (GUP vazio ou igual ao do último registro)
public sealed record CreateGupHistoryCommand(long OportunidadeId, string? GupNovo) : IRequest<GupHistoryResponse?>;
