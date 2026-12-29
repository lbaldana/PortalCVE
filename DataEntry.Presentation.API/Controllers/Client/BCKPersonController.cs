using Microsoft.AspNetCore.Mvc;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace DataEntry.Presentation.API.Controllers.Client
{
    /// <summary>
    /// Controller para operações relacionadas a pessoas BCK (Background Check)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class BCKPersonController : ControllerBase
    {
        private readonly ILogger<BCKPersonController> _logger;
        private readonly IBCKPersonService _bckPersonService;
        private readonly IWebHostEnvironment _env;

        public BCKPersonController(
            ILogger<BCKPersonController> logger,
            IBCKPersonService bckPersonService,
            IWebHostEnvironment env)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _bckPersonService = bckPersonService ?? throw new ArgumentNullException(nameof(bckPersonService));
            _env = env;
        }

        /// <summary>
        /// Busca pessoa por número de documento
        /// </summary>
        /// <param name="documentNumber">Número do documento</param>
        /// <param name="documentTypeId">Tipo do documento (opcional)</param>
        /// <returns>Dados da pessoa se encontrada</returns>
        /// <response code="200">Pessoa encontrada com sucesso</response>
        /// <response code="404">Pessoa não encontrada</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpGet("search-person")]
        [ProducesResponseType(typeof(PersonDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<PersonDto>> GetPersonByDocument(
            [FromQuery] string documentNumber,
            [FromQuery] int? documentTypeId = null)
        {
            try
            {
                _logger.LogInformation("Iniciando busca de pessoa por documento: {DocumentNumber}", documentNumber);

                // Validações básicas
                if (string.IsNullOrWhiteSpace(documentNumber))
                {
                    return BadRequest(new { message = "Número do documento é obrigatório." });
                }

                // Buscar pessoa por documento
                var person = await _bckPersonService.SearchPersonByDocumentAsync(documentNumber, documentTypeId);

                if (person == null)
                {
                    return NotFound(new { message = "Pessoa não encontrada com o documento informado." });
                }

                _logger.LogInformation("Pessoa encontrada com sucesso: {PersonId}", person.PersonID);

                return Ok(person);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar pessoa por documento: {DocumentNumber}", documentNumber);
                return StatusCode(500, new { message = "Erro interno ao buscar pessoa." });
            }
        }

        /// <summary>
        /// Cria uma nova pessoa BCK associada a um cliente
        /// </summary>
        /// <param name="bckPersonDto">Dados da pessoa BCK a ser criada</param>
        /// <returns>Pessoa BCK criada com sucesso</returns>
        /// <response code="201">Pessoa BCK criada com sucesso</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpPost("create-bck-person")]
        [ProducesResponseType(typeof(BCKPersonDto), 201)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<BCKPersonDto>> CreateBCKPerson([FromBody] CreateBCKPersonDto bckPersonDto)
        {
            try
            {
                _logger.LogInformation("Iniciando criação de nova pessoa BCK para cliente {ClientId}...", bckPersonDto.ClientID);

                // Validações básicas
                if (bckPersonDto == null)
                {
                    return BadRequest(new { message = "Dados da pessoa BCK são obrigatórios." });
                }

                if (bckPersonDto.ClientID <= 0)
                {
                    return BadRequest(new { message = "ID do cliente é obrigatório." });
                }

                if (bckPersonDto.BCKPersonnelTypeId <= 0)
                {
                    return BadRequest(new { message = "Tipo de pessoal BCK é obrigatório." });
                }

                // Criar a pessoa BCK
                var createdBCKPerson = await _bckPersonService.SaveClientExecutiveAsync(bckPersonDto);

                _logger.LogInformation("Pessoa BCK criada com sucesso: {BCKPersonId}", createdBCKPerson.BCKPersonID);

                return CreatedAtAction(nameof(GetPersonByDocument), new { documentNumber = createdBCKPerson.DocumentNumber }, createdBCKPerson);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar pessoa BCK para cliente {ClientId}", bckPersonDto?.ClientID);
                return StatusCode(500, new { message = "Erro interno ao criar pessoa BCK." });
            }
        }

        /// <summary>
        /// Atualiza uma pessoa BCK existente
        /// </summary>
        /// <param name="bckPersonId">ID da pessoa BCK a ser atualizada</param>
        /// <param name="bckPersonDto">Dados atualizados da pessoa BCK</param>
        /// <returns>Pessoa BCK atualizada com sucesso</returns>
        /// <response code="200">Pessoa BCK atualizada com sucesso</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="404">Pessoa BCK não encontrada</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpPut("{bckPersonId}/update")]
        [ProducesResponseType(typeof(BCKPersonDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<BCKPersonDto>> UpdateBCKPerson(int bckPersonId, [FromBody] BCKPersonDto bckPersonDto)
        {
            try
            {
                _logger.LogInformation("Iniciando atualização da pessoa BCK {BCKPersonId}...", bckPersonId);

                // Validações básicas
                if (bckPersonDto == null)
                {
                    return BadRequest(new { message = "Dados da pessoa BCK são obrigatórios." });
                }

                if (bckPersonId <= 0)
                {
                    return BadRequest(new { message = "ID da pessoa BCK é obrigatório." });
                }

                if (bckPersonDto.BCKPersonnelTypeId <= 0)
                {
                    return BadRequest(new { message = "Tipo de pessoal BCK é obrigatório." });
                }

                // Garantir que o ID da URL seja usado
                bckPersonDto.BCKPersonID = bckPersonId;

                // Atualizar a pessoa BCK
                var updatedBCKPerson = await _bckPersonService.UpdateClientExecutiveAsync(bckPersonDto);

                _logger.LogInformation("Pessoa BCK {BCKPersonId} atualizada com sucesso", bckPersonId);

                return Ok(updatedBCKPerson);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para atualizar pessoa BCK: {Message}", ex.Message);

                if (_env.IsDevelopment())
                {
                    return BadRequest(new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return BadRequest(new
                {
                    message = "Invalid request"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar pessoa BCK {BCKPersonId}", bckPersonId);
                return StatusCode(500, new { message = "Erro interno ao atualizar pessoa BCK." });
            }
        }

        /// <summary>
        /// Remove uma pessoa BCK permanentemente
        /// </summary>
        /// <param name="bckPersonId">ID da pessoa BCK a ser removida</param>
        /// <returns>Resultado da operação</returns>
        /// <response code="200">Pessoa BCK removida com sucesso</response>
        /// <response code="404">Pessoa BCK não encontrada</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpDelete("{bckPersonId}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteBCKPerson(int bckPersonId)
        {
            try
            {
                _logger.LogInformation("Iniciando remoção permanente da pessoa BCK {BCKPersonId}...", bckPersonId);

                // Remover a pessoa BCK permanentemente
                await _bckPersonService.DeleteBCKPersonAsync(bckPersonId);

                _logger.LogInformation("Pessoa BCK {BCKPersonId} removida com sucesso", bckPersonId);

                return Ok(new { 
                    message = "Pessoa BCK removida permanentemente com sucesso.",
                    bckPersonId = bckPersonId
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para remover pessoa BCK: {Message}", ex.Message);

                if (_env.IsDevelopment())
                {
                    return BadRequest(new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return BadRequest(new
                {
                    message = "Invalid request"
                });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao remover pessoa BCK {BCKPersonId}", bckPersonId);
                return StatusCode(500, new { message = "Erro interno ao remover pessoa BCK." });
            }
        }
    }
}
