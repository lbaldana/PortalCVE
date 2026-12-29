using DataEntry.HUB.Features.Opportunity;
using DataEntry.HUB.Features.Opportunity.Create;
using DataEntry.HUB.Features.Opportunity.Delete;
using DataEntry.HUB.Features.Opportunity.Get;
using DataEntry.HUB.Features.Opportunity.IdIntegracao;
using DataEntry.HUB.Features.Opportunity.List;
using DataEntry.HUB.Features.Opportunity.Submit;
using DataEntry.HUB.Features.Opportunity.Update;
using DataEntry.Presentation.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.Controllers.HUB;

[Route("api/v1/hub/opportunity")]
#if DEBUG
[AllowAnonymous]
#else
[Authorize]
#endif
public class HUBOpportunityController(ISender sender, DataEntry.HUB.Application.IPerfilUsuario perfil) : BaseController
{
    // CPF das pesquisas do KYC-BCK: completo só para o HUB
    private async Task<OpportunityResponse> Visivel(OpportunityResponse resposta, CancellationToken cancellationToken)
        => await perfil.EhHubAsync(cancellationToken) ? resposta : resposta.ComCpfMascarado();

    [HttpPost("create/draft")]
    [ProducesResponseType(typeof(ApiResponseWithData<OpportunityResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CriarRascunhoAsync([FromBody] CreateOpportunityDraftCommand? command, CancellationToken cancellationToken)
    {
        if (command is null || !ModelState.IsValid)
            return CorpoInvalido();

        var resposta = await Visivel(await sender.Send(command, cancellationToken), cancellationToken);
        return Created(string.Empty, Envelope(resposta, "Rascunho criado com sucesso."));
    }

    [HttpPost("create/submit")]
    [ProducesResponseType(typeof(ApiResponseWithData<OpportunityResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GravarESubmeterAsync([FromBody] SaveAndSubmitOpportunityCommand? command, CancellationToken cancellationToken)
    {
        if (command is null || !ModelState.IsValid)
            return CorpoInvalido();

        return Ok(await Visivel(await sender.Send(command, cancellationToken), cancellationToken), "Solicitação submetida com sucesso.");
    }

    [HttpPost("submit")]
    [ProducesResponseType(typeof(ApiResponseWithData<OpportunityResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmeterAsync([FromQuery] long id, CancellationToken cancellationToken)
        => Ok(await Visivel(await sender.Send(new SubmitOpportunityCommand(id), cancellationToken), cancellationToken), "Solicitação submetida com sucesso.");

    // POST também: o IIS com WebDAV rejeita PUT e DELETE
    [HttpPut("update"), HttpPost("update")]
    [ProducesResponseType(typeof(ApiResponseWithData<OpportunityResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AlterarAsync([FromBody] UpdateOpportunityCommand? command, CancellationToken cancellationToken)
    {
        if (command is null || !ModelState.IsValid)
            return CorpoInvalido();

        return Ok(await Visivel(await sender.Send(command, cancellationToken), cancellationToken), "Rascunho atualizado com sucesso.");
    }

    [HttpDelete("delete"), HttpPost("delete")]
    [ProducesResponseType(typeof(ApiResponseWithData<OpportunityResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ExcluirAsync([FromQuery] long id, CancellationToken cancellationToken)
        => Ok(await Visivel(await sender.Send(new DeleteOpportunityCommand(id), cancellationToken), cancellationToken), "Rascunho excluído com sucesso.");

    // ID Oportunidade: criador ou HUB, em qualquer status (exceto excluída)
    [HttpPost("idIntegracao")]
    [ProducesResponseType(typeof(ApiResponseWithData<OpportunityResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SalvarIdIntegracaoAsync([FromBody] SalvarIdIntegracaoCommand? command, CancellationToken cancellationToken)
    {
        if (command is null || !ModelState.IsValid)
            return CorpoInvalido();

        return Ok(await Visivel(await sender.Send(command, cancellationToken), cancellationToken), "Número da Oportunidade gravado.");
    }

    [HttpGet("get")]
    [ProducesResponseType(typeof(ApiResponseWithData<OpportunityResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterAsync([FromQuery] long id, CancellationToken cancellationToken)
        => Ok(await Visivel(await sender.Send(new GetOpportunityQuery(id), cancellationToken), cancellationToken));

    [HttpGet("list/byUserAccess")]
    public async Task<IActionResult> ListarAsync(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10,
        [FromQuery] int? status = null, [FromQuery] string? termo = null, [FromQuery] int? etapa = null,
        [FromQuery] string? tipo = null, [FromQuery] string? statusCriacao = null, [FromQuery] string? atendimento = null, [FromQuery] string? analista = null,
        CancellationToken cancellationToken = default)
    {
        var pagina = await sender.Send(new ListOpportunitiesQuery(pageNumber, pageSize, status, termo, etapa, tipo, statusCriacao, atendimento, analista), cancellationToken);
        return OkPaginated(pagina.Itens, pagina.Pagina, pagina.TotalPaginas, pagina.Total);
    }

    [HttpGet("list/byUserAccess/exportar")]
    public async Task<IActionResult> ExportarAsync(
        [FromQuery] int? status = null, [FromQuery] string? termo = null, [FromQuery] int? etapa = null, [FromQuery] string? tipo = null,
        [FromQuery] string? statusCriacao = null, [FromQuery] string? atendimento = null, [FromQuery] string? analista = null,
        CancellationToken cancellationToken = default)
        => Ok(await sender.Send(new ExportarOpportunitiesQuery(status, termo, etapa, tipo, statusCriacao, atendimento, analista), cancellationToken));

    [HttpGet("list/byUserAccess/analistas")]
    public async Task<IActionResult> AnalistasAsync(CancellationToken cancellationToken)
        => Ok(await sender.Send(new AnalistasQuery(), cancellationToken));

    [HttpGet("list/byUserAccess/resumo")]
    public async Task<IActionResult> ResumirAsync([FromQuery] string? termo = null, CancellationToken cancellationToken = default)
        => Ok(await sender.Send(new ResumoOpportunitiesQuery(termo), cancellationToken));

    private static ApiResponseWithData<OpportunityResponse> Envelope(OpportunityResponse dados, string mensagem)
        => new() { Success = true, Message = mensagem, Data = dados };

    private IActionResult CorpoInvalido()
        => base.BadRequest(new ApiResponse
        {
            Success = false,
            Message = "Corpo da requisição inválido.",
            Errors = ModelState
                .Where(m => m.Value?.Errors.Count > 0)
                .SelectMany(m => m.Value!.Errors.Select(e => new ValidationError(m.Key, string.IsNullOrEmpty(e.ErrorMessage) ? "Valor inválido." : e.ErrorMessage)))
                .ToList()
        });
}
