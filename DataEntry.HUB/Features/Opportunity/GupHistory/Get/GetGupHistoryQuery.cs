using MediatR;

namespace DataEntry.HUB.Features.Opportunity.GupHistory.Get;

public sealed record GetGupHistoryQuery(long Id) : IRequest<GupHistoryResponse>;
