using DataEntry.HUB.Features.Opportunity.Anexos;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Presentation.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.Controllers.HUB;

// Anexos da aba KYC-BCK. Só GET e POST (o IIS com WebDAV rejeita PUT e DELETE).
[Route("api/v1/hub/opportunity/anexos")]
#if DEBUG
[AllowAnonymous]
#else
[Authorize]
#endif
public class HUBOpportunityAnexosController(ISender sender) : BaseController
{
    [HttpGet("configuracao")]
    public async Task<IActionResult> ConfiguracaoAsync(CancellationToken cancellationToken)
        => Ok(await sender.Send(new AnexosConfiguracaoQuery(), cancellationToken));

    [HttpGet("list")]
    public async Task<IActionResult> ListarAsync([FromQuery] long id, CancellationToken cancellationToken)
        => Ok(await sender.Send(new ListarAnexosQuery(id), cancellationToken));

    [HttpPost("upload")]
    [RequestSizeLimit(HUBAnexoRegras.LimiteRequisicao)]
    [RequestFormLimits(MultipartBodyLengthLimit = HUBAnexoRegras.LimiteRequisicao)]
    public async Task<IActionResult> EnviarAsync([FromQuery] long id, [FromQuery] int categoriaId, IFormFile? arquivo, CancellationToken cancellationToken)
    {
        if (arquivo is null)
            return BadRequest(new ApiResponse { Success = false, Message = "Envie o arquivo.", Errors = [new ValidationError("arquivo", "Envie o arquivo.")] });
        if (arquivo.Length > HUBAnexoRegras.TamanhoMaximo)
            return BadRequest(new ApiResponse { Success = false, Message = HUBAnexoRegras.MensagemTamanho, Errors = [new ValidationError("arquivo", HUBAnexoRegras.MensagemTamanho)] });

        using var memoria = new MemoryStream();
        await arquivo.CopyToAsync(memoria, cancellationToken);
        return Ok(await sender.Send(new EnviarAnexoCommand(id, categoriaId, arquivo.FileName, memoria.ToArray()), cancellationToken), "Anexo enviado.");
    }

    [HttpGet("download")]
    public async Task<IActionResult> BaixarAsync([FromQuery] long anexoId, CancellationToken cancellationToken)
    {
        var arquivo = await sender.Send(new BaixarAnexoQuery(anexoId), cancellationToken);
        return File(arquivo.Conteudo, arquivo.ContentType, arquivo.NomeArquivo);
    }

    [HttpPost("remove")]
    public async Task<IActionResult> RemoverAsync([FromQuery] long anexoId, CancellationToken cancellationToken)
        => Ok(await sender.Send(new RemoverAnexoCommand(anexoId), cancellationToken), "Anexo removido.");
}
