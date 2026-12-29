using Microsoft.AspNetCore.Mvc;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Identity.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace DataEntry.Presentation.API.Controllers.Client
{
    /// <summary>
    /// Controller para operações específicas de cada step do formulário de cliente
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class StepController(
        ILogger<StepController> logger,
        IClientService clientService,
        ICurrentUserService currentUserService) : ControllerBase
    {
        private readonly ILogger<StepController> _logger = logger;
        private readonly IClientService _clientService = clientService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        /// <summary>
        /// Obtém os dados básicos de um cliente para o step de dados básicos
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Dados básicos do cliente</returns>
        /// <response code="200">Retorna os dados básicos do cliente</response>
        /// <response code="404">Cliente não encontrado</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpGet("basic-data/{clientId}")]
        [ProducesResponseType(typeof(ClientBasicDataDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClientBasicDataDto>> GetBasicData(int clientId)
        {
            try
            {
                _logger.LogInformation("Buscando dados básicos para o cliente {ClientId}...", clientId);

                var basicData = await _clientService.GetBasicDataAsync(clientId);
                if (basicData == null)
                {
                    return NotFound(new { message = "Cliente não encontrado." });
                }

                _logger.LogInformation("Dados básicos encontrados para o cliente {ClientId}", clientId);
                return Ok(basicData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar dados básicos do cliente {ClientId}", clientId);
                return StatusCode(500, new { message = "Erro interno do servidor." });
            }
        }

        /// <summary>
        /// Obtém TODOS os dados dos steps de uma vez para um cliente
        /// Usado para Central de Cadastro editar clientes parcialmente criados
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Dados consolidados de todos os steps do cliente</returns>
        /// <response code="200">Retorna todos os dados dos steps do cliente</response>
        /// <response code="404">Cliente não encontrado</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpGet("all-steps-data/{clientId}")]
        [ProducesResponseType(typeof(AllStepsDataDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<AllStepsDataDto>> GetAllStepsData(int clientId)
        {
            try
            {
                _logger.LogInformation("Buscando todos os dados dos steps para o cliente {ClientId}...", clientId);

                var allStepsData = await _clientService.GetAllStepsDataAsync(clientId);
                if (allStepsData == null)
                {
                    return NotFound(new { message = "Cliente não encontrado." });
                }

                _logger.LogInformation("Todos os dados dos steps encontrados para o cliente {ClientId}", clientId);
                return Ok(allStepsData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar todos os dados dos steps do cliente {ClientId}", clientId);
                return StatusCode(500, new { message = "Erro interno do servidor." });
            }
        }
    }
}
