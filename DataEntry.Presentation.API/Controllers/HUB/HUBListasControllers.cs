using DataEntry.HUB.Features.Listas;
using DataEntry.Presentation.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.Controllers.HUB;

[Route("api/v1/hub/opportunity/choiceOptions")]
#if DEBUG
[AllowAnonymous]
#else
[Authorize]
#endif
public class HUBOpportunityChoiceOptionsController(ISender sender) : BaseController
{
    [HttpGet("get/byId")]
    public async Task<IActionResult> ObterAsync([FromQuery] long id, CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetChoiceOptionByIdQuery(id), cancellationToken));

    [HttpGet("get/byField")]
    public async Task<IActionResult> ListarPorCampoAsync([FromQuery] string nomeInterno, CancellationToken cancellationToken)
        => string.IsNullOrWhiteSpace(nomeInterno)
            ? BadRequest("Informe o nomeInterno.")
            : Ok(await sender.Send(new GetChoiceOptionsByFieldQuery(nomeInterno), cancellationToken));

    [HttpGet("list")]
    public async Task<IActionResult> ListarAsync([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var pagina = await sender.Send(new ListChoiceOptionsQuery(pageNumber, pageSize), cancellationToken);
        return OkPaginated(pagina.Itens, pagina.Pagina, pagina.TotalPaginas, pagina.Total);
    }
}

[Route("api/v1/hub/opportunity/serviceLine3")]
#if DEBUG
[AllowAnonymous]
#else
[Authorize]
#endif
public class HUBOpportunitySL3Controller(ISender sender) : BaseController
{
    [HttpGet("get/byId")]
    public async Task<IActionResult> ObterAsync([FromQuery] long id, CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetServiceLineL3ByIdQuery(id), cancellationToken));

    [HttpGet("get/byField")]
    public async Task<IActionResult> ListarPorNomeAsync([FromQuery] string serviceLineL3, CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetServiceLinesL3ByNameQuery(serviceLineL3 ?? string.Empty), cancellationToken));

    [HttpGet("list")]
    public async Task<IActionResult> ListarAsync([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var pagina = await sender.Send(new ListServiceLinesL3Query(pageNumber, pageSize), cancellationToken);
        return OkPaginated(pagina.Itens, pagina.Pagina, pagina.TotalPaginas, pagina.Total);
    }
}

[Route("api/v1/hub/opportunity/serviceLine4")]
#if DEBUG
[AllowAnonymous]
#else
[Authorize]
#endif
public class HUBOpportunitySL4Controller(ISender sender) : BaseController
{
    [HttpGet("get/byId")]
    public async Task<IActionResult> ObterAsync([FromQuery] long id, CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetServiceLineL4ByIdQuery(id), cancellationToken));

    [HttpGet("get/byField")]
    public async Task<IActionResult> ListarPorL3Async([FromQuery] string serviceLineL3, CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetServiceLinesL4ByL3Query(serviceLineL3 ?? string.Empty), cancellationToken));

    [HttpGet("list")]
    public async Task<IActionResult> ListarAsync([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var pagina = await sender.Send(new ListServiceLinesL4Query(pageNumber, pageSize), cancellationToken);
        return OkPaginated(pagina.Itens, pagina.Pagina, pagina.TotalPaginas, pagina.Total);
    }
}

[Route("api/v1/hub/opportunity/serviceLine5")]
#if DEBUG
[AllowAnonymous]
#else
[Authorize]
#endif
public class HUBOpportunitySL5Controller(ISender sender) : BaseController
{
    [HttpGet("get/byField")]
    public async Task<IActionResult> ListarPorL4Async([FromQuery] string serviceLineL4, CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetServiceLinesL5ByL4Query(serviceLineL4 ?? string.Empty), cancellationToken));

    [HttpGet("list")]
    public async Task<IActionResult> ListarAsync([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var pagina = await sender.Send(new ListServiceLinesL5Query(pageNumber, pageSize), cancellationToken);
        return OkPaginated(pagina.Itens, pagina.Pagina, pagina.TotalPaginas, pagina.Total);
    }
}
