using DataEntry.HUB.Features.Opportunity.Comentarios;
using DataEntry.Presentation.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.Controllers.HUB;

public sealed record IncluirComentarioRequest(string? Comentario);

[Route("api/v1/hub/opportunity/comentarios")]
#if DEBUG
[AllowAnonymous]
#else
[Authorize]
#endif
public class HUBOpportunityComentariosController(ISender sender) : BaseController
{
    [HttpGet("list")]
    public async Task<IActionResult> ListarAsync([FromQuery] long id, CancellationToken cancellationToken)
        => Ok(await sender.Send(new ListarComentariosQuery(id), cancellationToken));

    [HttpPost("add")]
    public async Task<IActionResult> IncluirAsync([FromQuery] long id, [FromBody] IncluirComentarioRequest? corpo, CancellationToken cancellationToken)
        => Ok(await sender.Send(new IncluirComentarioCommand(id, corpo?.Comentario), cancellationToken), "Comentário registrado.");
}
