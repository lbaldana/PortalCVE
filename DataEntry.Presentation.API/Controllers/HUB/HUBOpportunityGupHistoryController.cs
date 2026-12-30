using DataEntry.HUB.Features.Opportunity.GupHistory;
using DataEntry.HUB.Features.Opportunity.GupHistory.Create;
using DataEntry.HUB.Features.Opportunity.GupHistory.Get;
using DataEntry.HUB.Features.Opportunity.GupHistory.List;
using DataEntry.HUB.Features.Opportunity.GupHistory.Update;
using DataEntry.Presentation.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.Controllers.HUB;

[Route("api/v1/hub/opportunity/gup-history")]
#if DEBUG
[AllowAnonymous]
#else
[Authorize]
#endif
public class HUBOpportunityGupHistoryController(ISender sender) : BaseController
{
    [HttpPost("add")]
    [ProducesResponseType(typeof(ApiResponseWithData<GupHistoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> IncluirAsync([FromBody] CreateGupHistoryCommand? command, CancellationToken cancellationToken)
    {
        if (command is null || !ModelState.IsValid)
            return BadRequest("Corpo da requisição inválido.");

        var resposta = await sender.Send(command, cancellationToken);
        return Ok(resposta, resposta is null ? "Nenhuma alteração de GUP a registrar." : "Alteração de GUP registrada.");
    }

    // POST também: o IIS com WebDAV rejeita PUT
    [HttpPut("update"), HttpPost("update")]
    [ProducesResponseType(typeof(ApiResponseWithData<GupHistoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ValidarAsync([FromQuery] long id, CancellationToken cancellationToken)
        => Ok(await sender.Send(new UpdateGupHistoryCommand(id), cancellationToken), "GUP validado.");

    [HttpGet("list")]
    public async Task<IActionResult> ListarAsync(
        [FromQuery] long opportunityId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var pagina = await sender.Send(new ListGupHistoryQuery(opportunityId, pageNumber, pageSize), cancellationToken);
        return OkPaginated(pagina.Itens, pagina.Pagina, pagina.TotalPaginas, pagina.Total);
    }

    [HttpGet("get")]
    [ProducesResponseType(typeof(ApiResponseWithData<GupHistoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterAsync([FromQuery] long id, CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetGupHistoryQuery(id), cancellationToken));
}