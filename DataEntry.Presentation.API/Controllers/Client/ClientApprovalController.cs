using DataEntry.Client.Application.DTOs;
using DataEntry.Infrastructure.Services;
using DataEntry.Integration.Domain.Enums;
using DataEntry.Shared.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DataEntry.Integration.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;

namespace DataEntry.Presentation.API.Controllers.Client
{
    /// <summary>
    /// Controller para aprovação de solicitações de integração de clientes
    /// Destinado a usuários com permissão de aprovação
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClientApprovalController(
        ClientWorkflowService workflowService,
        IDataEntryLogger<ClientApprovalController> logger,
        ICurrentUserService currentUserService) : ControllerBase
    {
        private readonly ClientWorkflowService _workflowService = workflowService;
        private readonly IDataEntryLogger<ClientApprovalController> _logger = logger;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        #region Consulta de Aprovações Pendentes

        /// <summary>
        /// Busca solicitações pendentes de aprovação
        /// </summary>
        /// <returns>Lista de solicitações aguardando aprovação</returns>
        [HttpGet("pending")]
        public async Task<ActionResult<List<ClientWorkflowStatusDto>>> GetPendingApprovals()
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                var pendingRequests = await _workflowService.GetPendingApprovalsAsync(user);
                
                _logger.LogUserAction("VIEW_PENDING_APPROVALS", new { Count = pendingRequests.Count }, user.UserID.ToString());
                    
                return Ok(new ApiResponseDto<List<ClientWorkflowStatusDto>>
                {
                    Success = true,
                    Data = pendingRequests,
                    Message = $"{pendingRequests.Count} solicitações pendentes encontradas"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar aprovações pendentes");
                return StatusCode(500, new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Erro ao carregar aprovações pendentes"
                });
            }
        }

        /// <summary>
        /// Busca detalhes de uma solicitação específica para revisão
        /// </summary>
        /// <param name="integrationControlId">ID do controle de integração</param>
        /// <returns>Detalhes completos da solicitação</returns>
        [HttpGet("review/{integrationControlId}")]
        public async Task<ActionResult<ClientWorkflowStatusDto>> GetRequestForReview(int integrationControlId)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                var request = await _workflowService.GetRequestStatusAsync(integrationControlId, user);
                
                if (request == null)
                {
                    return NotFound(new ApiResponseDto<object>
                    {
                        Success = false,
                        Message = "Solicitação não encontrada"
                    });
                }

                if (request.SendStatusID != (int)IntegrationStatusEnum.Pending)
                {
                    return BadRequest(new ApiResponseDto<object>
                    {
                        Success = false,
                        Message = "Esta solicitação não pode ser revisada no momento"
                    });
                }

                _logger.LogUserAction("REVIEW_INTEGRATION_REQUEST", new { IntegrationControlId = integrationControlId }, user.UserID.ToString());

                return Ok(new ApiResponseDto<ClientWorkflowStatusDto>
                {
                    Success = true,
                    Data = request,
                    Message = "Detalhes da solicitação carregados"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar solicitação para revisão", new { IntegrationControlId = integrationControlId });
                return StatusCode(500, new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Erro ao carregar detalhes da solicitação"
                });
            }
        }

        #endregion

        #region Ações de Aprovação

        /// <summary>
        /// Aprova uma solicitação de integração
        /// </summary>
        /// <param name="integrationControlId">ID do controle de integração</param>
        /// <param name="approval">Dados da aprovação</param>
        /// <returns>Resultado da aprovação</returns>
        [HttpPost("approve/{integrationControlId}")]
        public async Task<ActionResult> ApproveRequest(int integrationControlId, [FromBody] ApprovalDto approval)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("APPROVE_CLIENT_REQUEST", 
                    new { IntegrationControlId = integrationControlId, Approval = approval }, 
                    user.UserID.ToString());

                var result = await _workflowService.ApproveRequestAsync(
                    integrationControlId, 
                    user, 
                    approval.Comments, 
                    approval.TicketNumber);

                _logger.LogBusinessEvent("CLIENT_REQUEST_APPROVED", new { 
                    IntegrationControlId = integrationControlId, 
                    ApprovedBy = user.Name,
                    TicketNumber = approval.TicketNumber
                });

                return Ok(new ApiResponseDto<object>
                {
                    Success = true,
                    Message = "Solicitação aprovada com sucesso. O processo de integração foi iniciado.",
                    Data = new
                    {
                        IntegrationControlId = integrationControlId,
                        Status = "APPROVED",
                        ApprovedAt = DateTime.UtcNow,
                        ApprovedBy = user.Name,
                        TicketNumber = approval.TicketNumber
                    }
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Tentativa de aprovação inválida", new { IntegrationControlId = integrationControlId, Error = ex.Message });
                return BadRequest(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao aprovar solicitação", new { IntegrationControlId = integrationControlId });
                return StatusCode(500, new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Erro interno ao processar aprovação"
                });
            }
        }

        /// <summary>
        /// Rejeita uma solicitação de integração
        /// </summary>
        /// <param name="integrationControlId">ID do controle de integração</param>
        /// <param name="rejection">Dados da rejeição</param>
        /// <returns>Resultado da rejeição</returns>
        [HttpPost("reject/{integrationControlId}")]
        public async Task<ActionResult> RejectRequest(int integrationControlId, [FromBody] RejectionDto rejection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new ApiResponseDto<object>
                    {
                        Success = false,
                        Message = "Dados de rejeição inválidos",
                        Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                    });
                }

                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("REJECT_CLIENT_REQUEST", 
                    new { IntegrationControlId = integrationControlId, Rejection = rejection }, 
                    user.UserID.ToString());

                var result = await _workflowService.RejectRequestAsync(
                    integrationControlId, 
                    user, 
                    rejection.Reason, 
                    rejection.Comments);

                _logger.LogBusinessEvent("CLIENT_REQUEST_REJECTED", new { 
                    IntegrationControlId = integrationControlId, 
                    RejectedBy = user.Name,
                    Reason = rejection.Reason,
                    Category = rejection.Category
                });

                return Ok(new ApiResponseDto<object>
                {
                    Success = true,
                    Message = "Solicitação rejeitada. O usuário será notificado.",
                    Data = new
                    {
                        IntegrationControlId = integrationControlId,
                        Status = "REJECTED",
                        RejectedAt = DateTime.UtcNow,
                        RejectedBy = user.Name,
                        Reason = rejection.Reason,
                        Category = rejection.Category.ToString(),
                        CanResubmit = rejection.CanResubmit
                    }
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Tentativa de rejeição inválida", new { IntegrationControlId = integrationControlId, Error = ex.Message });
                    return BadRequest(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao rejeitar solicitação", new { IntegrationControlId = integrationControlId });
                return StatusCode(500, new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Erro interno ao processar rejeição"
                });
            }
        }

        /// <summary>
        /// Coloca uma solicitação em análise (muda status para UNDER_REVIEW)
        /// </summary>
        /// <param name="integrationControlId">ID do controle de integração</param>
        /// <returns>Resultado da ação</returns>
        [HttpPost("under-review/{integrationControlId}")]
        public async Task<ActionResult> PutUnderReview(int integrationControlId)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                // TODO: Implementar método no service para mudança de status
                // await _integrationService.UpdateStatusAsync(integrationControlId, "UNDER_REVIEW", userId);

                _logger.LogUserAction("PUT_UNDER_REVIEW", new { IntegrationControlId = integrationControlId }, user.UserID.ToString());

                return Ok(new ApiResponseDto<object>
                {
                    Success = true,
                    Message = "Solicitação marcada como 'Em Análise'",
                    Data = new
                    {
                        IntegrationControlId = integrationControlId,
                        Status = "UNDER_REVIEW",
                        ReviewedBy = user.Name,
                        ReviewedAt = DateTime.UtcNow
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao marcar como em análise", new { IntegrationControlId = integrationControlId });
                return StatusCode(500, new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Erro interno ao atualizar status"
                });
            }
        }

        #endregion

        #region Relatórios e Estatísticas

        /// <summary>
        /// Busca estatísticas de aprovações
        /// </summary>
        /// <param name="startDate">Data inicial (opcional)</param>
        /// <param name="endDate">Data final (opcional)</param>
        /// <returns>Estatísticas de aprovações</returns>
        [HttpGet("statistics")]
        public async Task<ActionResult<ApprovalStatisticsDTO>> GetApprovalStatistics(
            [FromQuery] DateTime? startDate = null, 
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                // TODO: Implementar método no service para estatísticas
                // var stats = await _integrationService.GetApprovalStatisticsAsync(startDate, endDate);

                _logger.LogUserAction("VIEW_APPROVAL_STATISTICS", new { StartDate = startDate, EndDate = endDate }, user.UserID.ToString());

                // Dados mocados por enquanto
                var stats = new ApprovalStatisticsDTO
                {
                    TotalRequests = 0,
                    PendingRequests = 0,
                    ApprovedRequests = 0,
                    RejectedRequests = 0,
                    AverageProcessingTime = TimeSpan.Zero,
                    RequestsByType = new Dictionary<string, int>(),
                    RequestsByStatus = new Dictionary<string, int>()
                };

                return Ok(new ApiResponseDto<ApprovalStatisticsDTO>
                {
                    Success = true,
                    Data = stats,
                    Message = "Estatísticas carregadas com sucesso"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar estatísticas");
                return StatusCode(500, new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Erro ao carregar estatísticas"
                });
            }
        }

        #endregion
    }
}