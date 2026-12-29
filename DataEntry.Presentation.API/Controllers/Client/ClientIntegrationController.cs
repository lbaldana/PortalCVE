using DataEntry.Client.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Infrastructure.Services;
using DataEntry.Integration.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.API.Controllers.Client
{
    /// <summary>
    /// Controller para workflow de integração de clientes
    /// Permite submissão de solicitações de criação/atualização
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClientIntegrationController(
        ClientWorkflowService workflowService,
        IDataEntryLogger<ClientIntegrationController> logger,
        ICurrentUserService currentUserService) : ControllerBase
    {
        private readonly ClientWorkflowService _workflowService = workflowService;
        private readonly IDataEntryLogger<ClientIntegrationController> _logger = logger;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        #region Submissão de Solicitações

        /// <summary>
        /// Submete solicitação de criação de cliente
        /// </summary>
        /// <param name="clientData">Dados do cliente a ser criado</param>
        /// <returns>Resultado da submissão com tracking number</returns>
        [HttpPost("submit-creation")]
        public async Task<ActionResult<ClientWorkflowResultDto>> SubmitClientCreation([FromBody] ClientInfoDto clientData)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("SUBMIT_CLIENT_CREATION_REQUEST", clientData, user.UserID.ToString());

                var result = await _workflowService.SubmitClientCreationAsync(clientData, user);
                
                _logger.LogBusinessEvent("CLIENT_CREATION_REQUEST_SUBMITTED", new { 
                    IntegrationControlId = result.IntegrationControlId,
                    TicketNumber = result.TicketNumber,
                    UserId = user.UserID
                });

                return Ok(new ApiResponseDto<ClientWorkflowResultDto>
                {
                    Success = true,
                    Data = result,
                    Message = "Solicitação de criação enviada para análise. Você será notificado quando for processada."
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Dados inválidos na submissão de criação", new { Error = ex.Message });
                return BadRequest(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao submeter criação de cliente");
                return StatusCode(500, new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Erro interno do servidor. Tente novamente em alguns minutos."
                });
            }
        }



        /// <summary>
        /// Submete solicitação de criação de cliente
        /// </summary>
        /// <param name="clientData">Dados do cliente a ser criado</param>
        /// <returns>Resultado da submissão com tracking number</returns>
        [HttpPost("submit-creation-bck")]
        public async Task<ActionResult<ClientWorkflowResultDto>> SubmitClientCreationBCK([FromBody] ClientInfoDto clientData)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");

                _logger.LogUserAction("SUBMIT_CLIENT_BCK_CREATION_REQUEST", clientData, user.UserID.ToString());

                var result = await _workflowService.SubmitClientBCKCreationAsync(clientData, user);

                _logger.LogBusinessEvent("CLIENT_BCK_CREATION_REQUEST_SUBMITTED", new
                {
                    IntegrationControlId = result.IntegrationControlId,
                    TicketNumber = result.TicketNumber,
                    UserId = user.UserID
                });

                return Ok(new ApiResponseDto<ClientWorkflowResultDto>
                {
                    Success = true,
                    Data = result,
                    Message = "Solicitação de criação do BCK enviada para análise. Você será notificado quando for processada."
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Dados inválidos na submissão de criação do BCK", new { Error = ex.Message });
                return BadRequest(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao submeter criação de cliente BCK");
                return StatusCode(500, new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Erro interno do servidor. Tente novamente em alguns minutos."
                });
            }
        }

        /// <summary>
        /// Submete solicitação de atualização de cliente
        /// </summary>
        /// <param name="clientId">ID do cliente a ser atualizado</param>
        /// <param name="clientData">Dados atualizados do cliente</param>
        /// <returns>Resultado da submissão com tracking number</returns>
        [HttpPost("submit-update/{clientId}")]
        public async Task<ActionResult<ClientWorkflowResultDto>> SubmitClientUpdate(int clientId, [FromBody] ClientInfoDto clientData)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("SUBMIT_CLIENT_UPDATE_REQUEST", new { ClientId = clientId }, user.UserID.ToString());

                var result = await _workflowService.SubmitClientUpdateAsync(clientId, clientData, user);
                
                _logger.LogBusinessEvent("CLIENT_UPDATE_REQUEST_SUBMITTED", new { 
                    IntegrationControlId = result.IntegrationControlId,
                    TicketNumber = result.TicketNumber,
                    ClientId = clientId,
                    UserId = user.UserID
                });

                return Ok(new ApiResponseDto<ClientWorkflowResultDto>
                {
                    Success = true,
                    Data = result,
                    Message = $"Solicitação de atualização enviada para análise. {result.Changes?.Count ?? 0} alterações detectadas."
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Dados inválidos na submissão de atualização", new { ClientId = clientId, Error = ex.Message });
                return BadRequest(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("não encontrado"))
            {
                _logger.LogWarning("Cliente não encontrado para atualização", new { ClientId = clientId });
                return NotFound(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = $"Cliente {clientId} não encontrado"
                });
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Nenhuma alteração"))
            {
                return BadRequest(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Nenhuma alteração detectada nos dados fornecidos"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao submeter atualização de cliente", new { ClientId = clientId });
                return StatusCode(500, new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Erro interno do servidor. Tente novamente em alguns minutos."
                });
            }
        }

        #endregion

        #region Consulta de Status

        /// <summary>
        /// Busca solicitações do usuário atual
        /// </summary>
        /// <returns>Lista de solicitações do usuário</returns>
        [HttpGet("my-requests")]
        public async Task<ActionResult<List<ClientWorkflowStatusDto>>> GetMyRequests()
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                var requests = await _workflowService.GetUserRequestsAsync(user);
                
                _logger.LogUserAction("VIEW_MY_INTEGRATION_REQUESTS", new { Count = requests.Count }, user.UserID.ToString());

                return Ok(new ApiResponseDto<List<ClientWorkflowStatusDto>>
                {
                    Success = true,
                    Data = requests,
                    Message = $"{requests.Count} solicitações encontradas"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar solicitações do usuário");
                return StatusCode(500, new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Erro ao carregar suas solicitações"
                });
            }
        }

        /// <summary>
        /// Busca status de uma solicitação específica
        /// </summary>
        /// <param name="integrationControlId">ID do controle de integração</param>
        /// <returns>Status detalhado da solicitação</returns>
        [HttpGet("request-status/{integrationControlId}")]
        public async Task<ActionResult<ClientWorkflowStatusDto>> GetRequestStatus(int integrationControlId)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                var status = await _workflowService.GetRequestStatusAsync(integrationControlId, user);
                
                if (status == null)
                {
                    return NotFound(new ApiResponseDto<object>
                    {
                        Success = false,
                        Message = "Solicitação não encontrada"
                    });
                }

                // Verificar se o usuário pode ver esta solicitação
                if (status.SubmittedBy != user?.Name && !IsUserApprover())
                {
                    return Forbid();
                }

                _logger.LogUserAction("VIEW_INTEGRATION_REQUEST_STATUS", new { IntegrationControlId = integrationControlId }, user?.UserID.ToString());

                return Ok(new ApiResponseDto<ClientWorkflowStatusDto>
                {
                    Success = true,
                    Data = status,
                    Message = "Status da solicitação obtido com sucesso"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar status da solicitação", new { IntegrationControlId = integrationControlId });
                return StatusCode(500, new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Erro ao carregar status da solicitação"
                });
            }
        }

        /// <summary>
        /// Busca solicitações por tracking number
        /// </summary>
        /// <param name="trackingNumber">Número de rastreamento</param>
        /// <returns>Status da solicitação</returns>
        [HttpGet("track/{trackingNumber}")]
        public async Task<ActionResult<ClientWorkflowStatusDto>> TrackRequest(string trackingNumber)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                // Extrair ID do tracking number (formato: CLT-CREATE-000001)
                if (!TryParseTrackingNumber(trackingNumber, out int integrationControlId))
                {
                    return BadRequest(new ApiResponseDto<object>
                    {
                        Success = false,
                        Message = "Número de rastreamento inválido"
                    });
                }

                var status = await _workflowService.GetRequestStatusAsync(integrationControlId, user);
                
                if (status == null)
                {
                    return NotFound(new ApiResponseDto<object>
                    {
                        Success = false,
                        Message = "Solicitação não encontrada com este número de rastreamento"
                    });
                }

                // Verificar permissão
                if (status.SubmittedBy != user?.Name && !IsUserApprover())
                {
                    return Forbid();
                }

                _logger.LogUserAction("TRACK_INTEGRATION_REQUEST", new { TrackingNumber = trackingNumber }, user?.UserID.ToString());

                return Ok(new ApiResponseDto<ClientWorkflowStatusDto>
                {
                    Success = true,
                    Data = status,
                    Message = "Solicitação encontrada"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao rastrear solicitação", new { TrackingNumber = trackingNumber });
                return StatusCode(500, new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Erro ao rastrear solicitação"
                });
            }
        }

        #endregion

        #region Métodos Auxiliares
        private bool IsUserApprover()
        {
            // TODO: Implementar quando tiver autenticação JWT com roles
            if (User.Identity?.IsAuthenticated == true)
            {
                return User.IsInRole("ClientApprover") || User.IsInRole("Admin");
            }
            
            // Mock para desenvolvimento - retorna true para permitir testes
            return true;
        }

        private bool TryParseTrackingNumber(string trackingNumber, out int integrationControlId)
        {
            integrationControlId = 0;
            
            // Formato esperado: RITM0902130 ou RITM0902131
            var parts = trackingNumber.Split('-');
            if (parts.Length != 2 || parts[0] != "RITM")
            {
                return false;
            }

            return int.TryParse(parts[2], out integrationControlId);
        }

        #endregion
    }
}