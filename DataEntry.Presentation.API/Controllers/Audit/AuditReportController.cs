using Microsoft.AspNetCore.Mvc;
using DataEntry.Audit.Application.DTOs;
using DataEntry.Audit.Application.Interfaces;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Identity.Application.Interfaces;

namespace DataEntry.Presentation.API.Controllers.Audit
{
    /// <summary>
    /// Controller para relatórios de auditoria
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuditReportController : ControllerBase
    {
        private readonly IAuditReportService _auditReportService;
        private readonly IDataEntryLogger<AuditReportController> _logger;
        private readonly ICurrentUserService _currentUserService;

        public AuditReportController(
            IAuditReportService auditReportService,
            IDataEntryLogger<AuditReportController> logger,
            ICurrentUserService currentUserService)
        {
            _auditReportService = auditReportService ?? throw new ArgumentNullException(nameof(auditReportService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        }

        /// <summary>
        /// Busca estatísticas de auditoria do usuário atual
        /// </summary>
        /// <param name="startDate">Data inicial (opcional)</param>
        /// <param name="endDate">Data final (opcional)</param>
        /// <returns>Estatísticas de auditoria</returns>
        [HttpGet("statistics")]
        public async Task<ActionResult<AuditStatisticsDto>> GetAuditStatistics([FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("VIEW_AUDIT_STATISTICS", new { startDate, endDate }, user.UserID.ToString());

                var result = await _auditReportService.GetAuditStatisticsAsync(user.UserID, startDate, endDate);
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar estatísticas de auditoria");
                return StatusCode(500, new { message = "Erro interno do servidor ao carregar estatísticas" });
            }
        }

        /// <summary>
        /// Busca relatório de auditoria com informações de integração do usuário atual
        /// </summary>
        /// <param name="filter">Filtros aplicados</param>
        /// <returns>Relatório paginado de auditoria com dados de integração</returns>
        [HttpGet("with-integration")]
        public async Task<ActionResult<AuditReportResponseDto>> GetAuditEntriesWithIntegration([FromQuery] AuditReportFilterDto filter)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("VIEW_AUDIT_WITH_INTEGRATION", filter, user.UserID.ToString());
                _logger.LogInformation("Buscando relatório de auditoria com integração para usuário {UserId} com filtros: {@Filter}", user.UserID, filter);

                var result = await _auditReportService.GetAuditEntriesWithIntegrationAsync(user.UserID, filter);
                
                _logger.LogInformation("Relatório de auditoria com integração retornado: {TotalCount} itens, {Page}/{TotalPages} páginas", 
                    result.TotalCount, result.Page, result.TotalPages);
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar relatório de auditoria com integração");
                return StatusCode(500, new { message = "Erro interno do servidor ao carregar relatório com integração" });
            }
        }
    }
} 