using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;

namespace DataEntry.HUB.Features.Listas;

public record ServiceLineL3Response(long Id, int SharePointId, string ServiceLineL3)
{
    public static ServiceLineL3Response From(HUBServiceLineL3 e) => new(e.Id, e.SharePointId, e.ServiceLineL3 ?? string.Empty);
}

public record ServiceLineL4Response(long Id, int SharePointId, string ServiceLineL3, string ServiceLineL4)
{
    public static ServiceLineL4Response From(HUBServiceLineL4 e) => new(e.Id, e.SharePointId, e.ServiceLineL3 ?? string.Empty, e.ServiceLineL4 ?? string.Empty);
}

public record ServiceLineL5Response(long Id, int SharePointId, string ServiceLineL4, string ServiceLineL5)
{
    public static ServiceLineL5Response From(HUBServiceLineL5 e) => new(e.Id, e.SharePointId, e.ServiceLineL4 ?? string.Empty, e.ServiceLineL5 ?? string.Empty);
}

#region L3

public record GetServiceLineL3ByIdQuery(long Id) : IRequest<ServiceLineL3Response>;

public class GetServiceLineL3ByIdHandler(IHUBListasRepository repositorio) : IRequestHandler<GetServiceLineL3ByIdQuery, ServiceLineL3Response>
{
    public async Task<ServiceLineL3Response> Handle(GetServiceLineL3ByIdQuery query, CancellationToken cancellationToken)
        => ServiceLineL3Response.From(await repositorio.ObterServiceLineL3Async(query.Id, cancellationToken)
                                      ?? throw new NotFoundException("Service Line L3 não encontrada."));
}

public record GetServiceLinesL3ByNameQuery(string ServiceLineL3) : IRequest<IReadOnlyList<ServiceLineL3Response>>;

public class GetServiceLinesL3ByNameHandler(IHUBListasRepository repositorio) : IRequestHandler<GetServiceLinesL3ByNameQuery, IReadOnlyList<ServiceLineL3Response>>
{
    public async Task<IReadOnlyList<ServiceLineL3Response>> Handle(GetServiceLinesL3ByNameQuery query, CancellationToken cancellationToken)
        => (await repositorio.ListarServiceLineL3PorNomeAsync(query.ServiceLineL3, cancellationToken)).Select(ServiceLineL3Response.From).ToList();
}

public record ListServiceLinesL3Query(int Pagina, int TamanhoPagina) : IRequest<PagedResult<ServiceLineL3Response>>;

public class ListServiceLinesL3Handler(IHUBListasRepository repositorio) : IRequestHandler<ListServiceLinesL3Query, PagedResult<ServiceLineL3Response>>
{
    public async Task<PagedResult<ServiceLineL3Response>> Handle(ListServiceLinesL3Query query, CancellationToken cancellationToken)
    {
        var (pagina, tamanho) = Paginacao.Normalizar(query.Pagina, query.TamanhoPagina);
        return PagedResult<ServiceLineL3Response>.From(await repositorio.ListarServiceLineL3Async(pagina, tamanho, cancellationToken), pagina, tamanho, ServiceLineL3Response.From);
    }
}

#endregion

#region L4

public record GetServiceLineL4ByIdQuery(long Id) : IRequest<ServiceLineL4Response>;

public class GetServiceLineL4ByIdHandler(IHUBListasRepository repositorio) : IRequestHandler<GetServiceLineL4ByIdQuery, ServiceLineL4Response>
{
    public async Task<ServiceLineL4Response> Handle(GetServiceLineL4ByIdQuery query, CancellationToken cancellationToken)
        => ServiceLineL4Response.From(await repositorio.ObterServiceLineL4Async(query.Id, cancellationToken)
                                      ?? throw new NotFoundException("Service Line L4 não encontrada."));
}

public record GetServiceLinesL4ByL3Query(string ServiceLineL3) : IRequest<IReadOnlyList<ServiceLineL4Response>>;

public class GetServiceLinesL4ByL3Handler(IHUBListasRepository repositorio) : IRequestHandler<GetServiceLinesL4ByL3Query, IReadOnlyList<ServiceLineL4Response>>
{
    public async Task<IReadOnlyList<ServiceLineL4Response>> Handle(GetServiceLinesL4ByL3Query query, CancellationToken cancellationToken)
        => (await repositorio.ListarServiceLineL4PorL3Async(query.ServiceLineL3, cancellationToken)).Select(ServiceLineL4Response.From).ToList();
}

public record ListServiceLinesL4Query(int Pagina, int TamanhoPagina) : IRequest<PagedResult<ServiceLineL4Response>>;

public class ListServiceLinesL4Handler(IHUBListasRepository repositorio) : IRequestHandler<ListServiceLinesL4Query, PagedResult<ServiceLineL4Response>>
{
    public async Task<PagedResult<ServiceLineL4Response>> Handle(ListServiceLinesL4Query query, CancellationToken cancellationToken)
    {
        var (pagina, tamanho) = Paginacao.Normalizar(query.Pagina, query.TamanhoPagina);
        return PagedResult<ServiceLineL4Response>.From(await repositorio.ListarServiceLineL4Async(pagina, tamanho, cancellationToken), pagina, tamanho, ServiceLineL4Response.From);
    }
}

#endregion

#region L5

public record GetServiceLinesL5ByL4Query(string ServiceLineL4) : IRequest<IReadOnlyList<ServiceLineL5Response>>;

public class GetServiceLinesL5ByL4Handler(IHUBListasRepository repositorio) : IRequestHandler<GetServiceLinesL5ByL4Query, IReadOnlyList<ServiceLineL5Response>>
{
    public async Task<IReadOnlyList<ServiceLineL5Response>> Handle(GetServiceLinesL5ByL4Query query, CancellationToken cancellationToken)
        => (await repositorio.ListarServiceLineL5PorL4Async(query.ServiceLineL4, cancellationToken)).Select(ServiceLineL5Response.From).ToList();
}

public record ListServiceLinesL5Query(int Pagina, int TamanhoPagina) : IRequest<PagedResult<ServiceLineL5Response>>;

public class ListServiceLinesL5Handler(IHUBListasRepository repositorio) : IRequestHandler<ListServiceLinesL5Query, PagedResult<ServiceLineL5Response>>
{
    public async Task<PagedResult<ServiceLineL5Response>> Handle(ListServiceLinesL5Query query, CancellationToken cancellationToken)
    {
        var (pagina, tamanho) = Paginacao.Normalizar(query.Pagina, query.TamanhoPagina);
        return PagedResult<ServiceLineL5Response>.From(await repositorio.ListarServiceLineL5Async(pagina, tamanho, cancellationToken), pagina, tamanho, ServiceLineL5Response.From);
    }
}

#endregion
