using DataEntry.Identity.Application.Interfaces;
using DataEntry.Opportunity.Application.DTOs.OpportunityRequests;
using DataEntry.Opportunity.Application.Interfaces;
using DataEntry.Opportunity.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Opportunity.API.Controllers
{
    /// <summary>
    /// Solicitação de criação de oportunidade (fluxo HUB):
    /// Dados para Oportunidade → KYC-BCK → Independência → Risco-DRMS → Orçamento-PAF.
    /// Erros de regra de negócio retornam 200 com Success = false e a lista de campos.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class OpportunityRequestController(
        IOpportunityRequestService service,
        ICurrentUserService currentUserService,
        IUserSystemProfileService userSystemProfileService,
        ILogger<OpportunityRequestController> logger) : ControllerBase
    {
        private readonly IOpportunityRequestService _service = service;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly IUserSystemProfileService _userSystemProfileService = userSystemProfileService;
        private readonly ILogger<OpportunityRequestController> _logger = logger;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OpportunityRequestSummaryDto>>> List()
        {
            return await Execute(async user => Ok(await _service.ListAsync(user)));
        }

        [HttpPost]
        public async Task<ActionResult<OpportunityRequestViewDto>> Create()
        {
            return await Execute(async user => Ok(await _service.CreateAsync(user)));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OpportunityRequestViewDto>> Get(int id)
        {
            return await Execute(async user =>
            {
                var view = await _service.GetAsync(id, user);
                return view == null ? NotFound(new { message = "Solicitação não encontrada." }) : Ok(view);
            });
        }

        /// <summary>advance=false → Salvar Rascunho; advance=true → Continuar.</summary>
        [HttpPut("{id:int}/steps/{step:int}")]
        public async Task<ActionResult<SaveStepResultDto>> SaveStep(int id, int step, [FromQuery] bool advance, [FromBody] OpportunityRequestDto payload)
        {
            if (!Enum.IsDefined(typeof(OpportunityRequestStepEnum), step))
                return BadRequest(new { message = "Etapa inválida." });

            return await Execute(async user =>
                Ok(await _service.SaveStepAsync(id, (OpportunityRequestStepEnum)step, payload, advance, user)));
        }

        [HttpPost("client-lookup")]
        public async Task<ActionResult<ClientLookupResultDto>> LookupClient([FromBody] ClientLookupRequestDto request)
        {
            return await Execute(async user => Ok(await _service.LookupClientAsync(request, user)));
        }

        [HttpPost("{id:int}/client-confirmation")]
        public async Task<ActionResult<ClientConfirmationResultDto>> ClientConfirmation(int id, [FromBody] ClientConfirmationRequestDto request)
        {
            return await Execute(async user => Ok(await _service.SetClientConfirmationAsync(id, request.Action, user)));
        }

        [HttpGet("people")]
        public async Task<ActionResult<IEnumerable<PersonDto>>> People([FromQuery] string? term)
        {
            return await Execute(async _ => Ok(await _service.SearchPeopleAsync(term ?? string.Empty)));
        }

        [HttpGet("lookups/{category}")]
        public async Task<ActionResult<IEnumerable<LookupItemDto>>> Lookups(string category, [FromQuery] string? parentCode)
        {
            return await Execute(async _ => Ok(await _service.GetLookupsAsync(category, parentCode)));
        }

        [HttpPost("{id:int}/attachments/{type:int}")]
        [RequestSizeLimit(20 * 1024 * 1024)]
        public async Task<ActionResult<AttachmentResultDto>> UploadAttachment(int id, int type, [FromBody] AttachmentUploadDto upload)
        {
            if (!Enum.IsDefined(typeof(OpportunityAttachmentTypeEnum), type))
                return BadRequest(new { message = "Tipo de anexo inválido." });

            return await Execute(async user =>
                Ok(await _service.UploadAttachmentAsync(id, (OpportunityAttachmentTypeEnum)type, upload, user)));
        }

        [HttpGet("{id:int}/attachments/{type:int}")]
        public async Task<ActionResult<AttachmentContentDto>> GetAttachment(int id, int type)
        {
            if (!Enum.IsDefined(typeof(OpportunityAttachmentTypeEnum), type))
                return BadRequest(new { message = "Tipo de anexo inválido." });

            return await Execute(async user =>
            {
                var content = await _service.GetAttachmentAsync(id, (OpportunityAttachmentTypeEnum)type, user);
                return content == null ? NotFound(new { message = "Anexo não encontrado." }) : Ok(content);
            });
        }

        [HttpDelete("{id:int}/attachments/{type:int}")]
        public async Task<ActionResult<AttachmentResultDto>> DeleteAttachment(int id, int type)
        {
            if (!Enum.IsDefined(typeof(OpportunityAttachmentTypeEnum), type))
                return BadRequest(new { message = "Tipo de anexo inválido." });

            return await Execute(async user =>
                Ok(await _service.DeleteAttachmentAsync(id, (OpportunityAttachmentTypeEnum)type, user)));
        }

        #region Usuário da requisição

        private async Task<ActionResult> Execute(Func<OpportunityUserContext, Task<ActionResult>> action)
        {
            try
            {
                var user = await ResolveUserAsync();
                if (user == null)
                    return Unauthorized(new { message = "Usuário não identificado." });

                return await action(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro na solicitação de oportunidade ({Path})", HttpContext.Request.Path);
                return StatusCode(500, new { message = "Erro interno do servidor" });
            }
        }

        /// <summary>
        /// Usuário: e-mail do token (fallback: cabeçalho X-User-Id enviado pelo MVC).
        /// Perfil: cabeçalho X-User-ProfileId, aceito somente se o perfil pertencer ao usuário.
        /// </summary>
        private async Task<OpportunityUserContext?> ResolveUserAsync()
        {
            int userId = 0;
            try
            {
                var current = await _currentUserService.GetCurrentUserAsync(User);
                userId = current.UserID;
            }
            catch (UnauthorizedAccessException)
            {
                int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out userId);
            }

            if (userId <= 0) return null;

            var profileId = 0;
            if (int.TryParse(Request.Headers["X-User-ProfileId"].FirstOrDefault(), out var claimedProfile))
            {
                var profiles = await _userSystemProfileService.GetAllByUserWithInfoAsync(userId);
                if (profiles.Any(p => p.SystemProfileId == claimedProfile))
                    profileId = claimedProfile;
            }

            return new OpportunityUserContext(userId, profileId);
        }

        #endregion
    }
}
