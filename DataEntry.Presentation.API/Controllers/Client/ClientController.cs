using DataEntry.Application.DTOs;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.DTOs.DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Enums;
using DataEntry.Identity.Application.DTOs.User;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Application.Services;
using DataEntry.Infrastructure.Services;
using DataEntry.Shared.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Security.Claims;


namespace DataEntry.Presentation.API.Controllers.Client
{
    /// <summary>
    /// Controller para operações de consulta de clientes
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class ClientController(
        ILogger<ClientController> logger,
        IClientService clientService,
        //ClientWorkflowService workflowService,
        ICurrentUserService currentUserService,
        IAddressService addressService,
        IResponsiblePersonnelService responsiblePersonnelService,
        ITaxonomyCNAEService taxonomyCNAEService,
        //IUserSystemProfileService userSystemProfileService,
        INotificationService notificationService,
        IDocumentsTypeService documentsTypeService,
        IUserService userService,
        IConfiguration configuration,
        IWebHostEnvironment env
        ) : ControllerBase
    {
        private readonly ILogger<ClientController> _logger = logger;
        private readonly IClientService _clientService = clientService;
        //private readonly ClientWorkflowService _workflowService = workflowService;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly IAddressService _addressService = addressService;
        private readonly IResponsiblePersonnelService _responsiblePersonnelService = responsiblePersonnelService;
        private readonly ITaxonomyCNAEService _taxonomyCNAEService = taxonomyCNAEService;
        private readonly INotificationService _notificationservice = notificationService;
        //private readonly IUserSystemProfileService _userSystemProfileService = userSystemProfileService;
        private readonly IDocumentsTypeService _documentsTypeService = documentsTypeService;
        private readonly IUserService _userService = userService;
        private readonly IConfiguration _configuration = configuration;
        private readonly IWebHostEnvironment _env = env;

        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("{id}")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<ClientInfoDto>> GetById(int id)
        {
            try
            {
                var client = await _clientService.GetByIdWithRelationsAsync(id);
                if (client == null)
                    return NotFound();

                var bckMigrados = await _clientService.GetBCKMigradosAsync(id, client.DocumentNumber);

                if (client.BCKs.Count == 0 && bckMigrados != null && bckMigrados.Any())
                {
                    client.BCKs ??= new List<BCKDto>();

                    foreach (var migrado in bckMigrados)
                    {
                        var novoBCKMigrado = new BCKDto
                        {
                            ClientId = client.ClientID,
                            Business = "BCK Migrado",
                            BCKFinalization_SN = migrado.BCKFinalization_SN,
                            LastUpdate = migrado.LastUpdate,
                            BCKCreation_SN = migrado.BCKFinalization_SN.Value,
                            BCKTypeId = 1,
                            BCKID_SN = "BCK Migrado",
                            CreatedDate = migrado.BCKFinalization_SN.Value,
                            ModifiedDate = migrado.BCKFinalization_SN.Value,
                            Id = migrado.Id
                        };

                        client.BCKs.Add(novoBCKMigrado);
                    }
                }

                return Ok(client);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar cliente");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("RegisterInCVECount")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<int>> RegisterInCVECount(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                int total = await _clientService.RegisterInCVECount(startDate, endDate);

                return total;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar total");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }


        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("RegisterInCVECountExport")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<IEnumerable<ClientChartReportExportDto>>> RegisterInCVECountExport(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                IEnumerable<ClientChartReportExportDto> result = await _clientService.RegisterInCVECountExport(startDate, endDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar total");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        



        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("EditInCVECount")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<int>> EditInCVECount(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                int total = await _clientService.EditInCVECount(startDate, endDate);

                return total;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar total");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }


        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("EditInCVECountExport")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<IEnumerable<ClientChartReportExportDto>>> EditInCVECountExport(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                IEnumerable<ClientChartReportExportDto> result = await _clientService.EditInCVECountExport(startDate, endDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar total");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }



        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("GetMonthlyClientActivities")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<IEnumerable<MonthlyClientActivityDto>>> GetMonthlyClientActivities(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                IEnumerable<MonthlyClientActivityDto> MonthlyClientActivityDtoList = await _clientService.GetMonthlyClientActivities(startDate, endDate);
                return Ok(MonthlyClientActivityDtoList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar total");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }


        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("GetClientStatusReport")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<IEnumerable<ClientStatusReportDto>>> GetClientStatusReport(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                IEnumerable<ClientStatusReportDto> MonthlyClientActivityDtoList = await _clientService.GetClientStatusReport(startDate, endDate);
                return Ok(MonthlyClientActivityDtoList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar total");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("GetClientStatusReportExport")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<IEnumerable<ClientChartReportExportDto>>> GetClientStatusReportExport(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                IEnumerable<ClientChartReportExportDto> result = await _clientService.GetClientStatusReportExport(startDate, endDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar total");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }



        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("GetClientFinishedRange")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<IEnumerable<ClientFinishedRangeDto>>> GetClientFinishedRange(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                IEnumerable<ClientFinishedRangeDto> clientFinishedRangeDtoList = await _clientService.GetClientFinishedRange(startDate, endDate);
                return Ok(clientFinishedRangeDtoList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar total");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }


        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("GetClientFinishedRangeExport")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<IEnumerable<ClientChartReportExportDto>>> GetClientFinishedRangeExport(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                IEnumerable<ClientChartReportExportDto> result = await _clientService.GetClientFinishedRangeExport(startDate, endDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar total");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }



        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("GetClientStatusRange")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<IEnumerable<ClientFinishedRangeDto>>> GetClientStatusRange(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                IEnumerable<ClientFinishedRangeDto> clientFinishedRangeDtoList = await _clientService.GetClientStatusRange(startDate, endDate);
                return Ok(clientFinishedRangeDtoList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar total");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }


        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("GetClientStatusRangeExport")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<IEnumerable<ClientChartReportExportDto>>> GetClientStatusRangeExport(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                IEnumerable<ClientChartReportExportDto> result = await _clientService.GetClientStatusRangeExport(startDate, endDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar total");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }




        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("GetClientDashboardByCC")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<IEnumerable<ClientDashboardByCCDto>>> GetClientDashboardByCC()
        {
            try
            {
                IEnumerable<ClientDashboardByCCDto> result = await _clientService.ClientDashboardByCC();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar total");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }






        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientInfoDto>>> GetAll()
        {
            try
            {
                var entities = await _clientService.GetAllWithRelationship();
                return Ok(entities);
            }
            catch (Exception ex)
            {

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }


        [HttpGet("nolegacy")]
        public async Task<ActionResult<IEnumerable<ClientInfoDto>>> GetAllNoLegacy()
        {
            try
            {
                var entities = await _clientService.GetAllWithRelationship(false);
                return Ok(entities);
            }
            catch (Exception ex)
            {

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }



        [HttpGet("GetClientManageList")]
        public async Task<ActionResult<IEnumerable<ClientManageDto>>> GetClientManageList(string? executiveUserEmail)
        {
            try
            {
                var entities = await _clientService.GetClientManageList(executiveUserEmail);
                return Ok(entities);
            }
            catch (Exception ex)
            {

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        






        [HttpGet("all-draft")]
        public async Task<ActionResult<IEnumerable<ClientInfoDto>>> GetAllDrafts(string taxid)
        {
            try
            {
                var entities = await _clientService.GetAllDrafts(taxid);
                return Ok(entities);
            }
            catch (Exception ex)
            {

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        [HttpPost]
        public async Task<ActionResult> Add(ClientInfoDto dto)
        {
            try
            {
                var result = await _clientService.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.ClientID }, result);
            }
            catch (Exception ex)
            {

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, ClientInfoDto dto)
        {
            try
            {
                await _clientService.UpdateAsync(dto);
                return NoContent();
            }
            catch (Exception ex)
            {

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _clientService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }












        /// <summary>
        /// Consulta clientes baseado nos critérios de busca fornecidos
        /// </summary>
        /// <param name="request">Critérios de busca para consulta de clientes</param>
        /// <returns>Lista de clientes encontrados</returns>
        /// <response code="200">Retorna a lista de clientes encontrados</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpGet("search")]
        [ProducesResponseType(typeof(ClientSearchResponseDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClientSearchResponseDto>> SearchClients([FromQuery] ClientSearchRequestDto request)
        {
            try
            {
                _logger.LogInformation("Iniciando consulta de clientes...");

                // Validações
                if (string.IsNullOrWhiteSpace(request.OrgRegNumber) &&
                    string.IsNullOrWhiteSpace(request.TaxID) &&
                    string.IsNullOrWhiteSpace(request.CompanyName) &&
                     (request.StatusID == null) &&
                     string.IsNullOrWhiteSpace(request.Address))
                {
                    return BadRequest(new { message = "Pelo menos um critério de busca deve ser informado." });
                }

                // Service JÁ retorna DTOs - SEM mapeamento!
                var clientDtos = await _clientService.SearchClientsAsync(
                    request.OrgRegNumber,
                    request.TaxID,
                    request.CompanyName,
                    request.StatusID,
                    request.Address);

                var response = new ClientSearchResponseDto
                {
                    Clients = clientDtos.ToList(),  // ← Direto, sem AutoMapper
                    TotalCount = clientDtos.Count(),
                    Message = clientDtos.Any() ? "Consulta realizada com sucesso." : "Nenhum cliente encontrado. Para cadastrar um cliente, acesse diretamente o sistema de origem ou entre em contato com a equipe responsável."
                };

                _logger.LogInformation("Consulta concluída. {Count} clientes encontrados.", response.TotalCount);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao consultar clientes");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }


        /// <summary>
        /// Consulta todos os clientes baseado nos critérios de busca fornecidos e sem regras de negócio
        /// </summary>
        /// <param name="request">Critérios de busca para consulta de clientes</param>
        /// <returns>Lista de clientes encontrados</returns>
        /// <response code="200">Retorna a lista de clientes encontrados</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpGet("search_all_clients_without_rules")]
        [ProducesResponseType(typeof(ClientSearchResultDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClientSearchResultDto>> SearchAllClientsWithoutRulesAsync([FromQuery] ClientSearchRequestDto request)
        {
            try
            {
                _logger.LogInformation("Iniciando consulta de clientes...");

                // Validações
                if (string.IsNullOrWhiteSpace(request.OrgRegNumber) &&
                    string.IsNullOrWhiteSpace(request.TaxID) &&
                    string.IsNullOrWhiteSpace(request.CompanyName) &&
                    string.IsNullOrWhiteSpace(request.EntityName) &&
                     (request.StatusID == null) &&
                     string.IsNullOrWhiteSpace(request.Address))
                {
                    return BadRequest(new { message = "Pelo menos um critério de busca deve ser informado." });
                }

                // Service JÁ retorna DTOs - SEM mapeamento!
                var response = await _clientService.SearchAllClientsWithoutRulesAsync(
                    request.OrgRegNumber,
                    request.TaxID,
                    request.CompanyName,
                    request.EntityName,
                    request.StatusID,
                    request.Address,
                    request.UserID,
                    1,
                    100);

             

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao consultar clientes");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        /// <summary>
        /// Consulta todos os clientes baseado nos critérios de busca fornecidos e sem regras de negócio
        /// </summary>
        /// <param name="request">Critérios de busca para consulta de clientes</param>
        /// <returns>Lista de clientes encontrados</returns>
        /// <response code="200">Retorna a lista de clientes encontrados</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpGet("search_all_clients_no_rules")]
        [ProducesResponseType(typeof(ClientSearchResponseDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClientSearchResponseDto>> SearchAllClientsNoRulesAsync([FromQuery] ClientSearchRequestDto request)
        {
            try
            {
                _logger.LogInformation("Iniciando consulta de clientes...");

                // Validações
                if (string.IsNullOrWhiteSpace(request.OrgRegNumber) &&
                    string.IsNullOrWhiteSpace(request.TaxID) &&
                    string.IsNullOrWhiteSpace(request.CompanyName) &&
                    string.IsNullOrWhiteSpace(request.EntityName) &&
                     (request.StatusID == null) &&
                     string.IsNullOrWhiteSpace(request.Address))
                {
                    return BadRequest(new { message = "Pelo menos um critério de busca deve ser informado." });
                }

                // Service JÁ retorna DTOs - SEM mapeamento!
                var clientDtos = await _clientService.SearchAllClientsNoRulesAsync(
                    request.OrgRegNumber,
                    request.TaxID,
                    request.CompanyName,
                    request.EntityName,
                    request.StatusID,
                    request.Address,
                    request.UserID);

                var response = new ClientSearchResponseDto
                {
                    Clients = clientDtos.ToList(),  // ← Direto, sem AutoMapper
                    TotalCount = clientDtos.Count(),
                    Message = clientDtos.Any() ? "Consulta realizada com sucesso." : "Nenhum cliente encontrado. Para cadastrar um cliente, acesse diretamente o sistema de origem ou entre em contato com a equipe responsável."
                };

                _logger.LogInformation("Consulta concluída. {Count} clientes encontrados.", response.TotalCount);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao consultar clientes");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        /// <summary>
        /// Consulta clientes com paginação para uso em modais
        /// </summary>
        /// <param name="request">Critérios de busca para consulta de clientes</param>
        /// <param name="page">Número da página (padrão: 1)</param>
        /// <param name="pageSize">Tamanho da página (padrão: 10)</param>
        /// <returns>Lista paginada de clientes encontrados</returns>
        /// <response code="200">Retorna a lista paginada de clientes encontrados</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpGet("search/paginated")]
        [ProducesResponseType(typeof(ClientSearchResponseDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<ClientSearchResponseDto>> SearchClientsPaginated(
            [FromQuery] ClientSearchRequestDto request,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                _logger.LogInformation("Iniciando consulta paginada de clientes... Página: {Page}, Tamanho: {PageSize}", page, pageSize);

                // Validações
                if (string.IsNullOrWhiteSpace(request.OrgRegNumber) &&
                    string.IsNullOrWhiteSpace(request.TaxID) &&
                    string.IsNullOrWhiteSpace(request.CompanyName))
                {
                    return BadRequest(new { message = "Pelo menos um critério de busca deve ser informado." });
                }

                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                // Service JÁ retorna DTOs - SEM mapeamento!
                var clientDtos = await _clientService.SearchClientsAsync(
                    request.OrgRegNumber,
                    request.TaxID,
                    request.CompanyName);

                var totalCount = clientDtos.Count();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                // Aplicar paginação
                var paginatedClients = clientDtos
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var response = new ClientSearchResponseDto
                {
                    Clients = paginatedClients,
                    TotalCount = totalCount,
                    Message = paginatedClients.Any() ? "Consulta realizada com sucesso." : "Nenhum cliente encontrado."
                };

                _logger.LogInformation("Consulta paginada concluída. {Count} clientes encontrados, Página {Page} de {TotalPages}.",
                    response.TotalCount, page, totalPages);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao consultar clientes com paginação");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

    

        /// <summary>
        /// Busca opções para dropdowns
        /// </summary>
        [HttpGet("dropdown-options")]
        public async Task<IActionResult> GetDropdownOptions()
        {
            try
            {
                //var documentTypeOptions = _documentsTypeService.GetAllAsync();
                var categoryOptions = await _clientService.GetCategoryOptionsAsync();
                var clientProgramOptions = await _clientService.GetClientProgramOptionsAsync();
                var privateClientCategoryOptions = await _clientService.GetPrivateClientCategoryOptionsAsync();
                var localizationOptions = await _clientService.GetLocalizationOptionsAsync();
                var organizationTypeOptions = await _clientService.GetOrganizationTypeOptionsAsync();
                var bckPersonnelTypeOptions = await _clientService.GetBckPersonTypeOptionsAsync();
                var bckTypeOptions = await _clientService.GetBCKTypeOptionsAsync();
                var responsibilityTypeOptions = await _clientService.GetResponsibilityTypeOptionsAsync();
                var clientStatusOptions = await _clientService.GetClientStatusOptionsAsync();
                var bckBusinessTypeOptions = await _clientService.GetBCKBusinessTypeOptionsAsync();

                var dropdownOptions = new
                {
                    categoryOptions,
                    clientProgramOptions,
                    privateClientCategoryOptions,
                    localizationOptions,
                    organizationTypeOptions,
                    bckPersonnelTypeOptions,
                    bckTypeOptions,
                    responsibilityTypeOptions,
                    clientStatusOptions,
                    bckBusinessTypeOptions,
                };

                return Ok(dropdownOptions);
            }
            catch (Exception ex)
            {

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        /// <summary>
        /// Busca opções de status de cliente
        /// </summary>
        [HttpGet("status-options")]
        [ProducesResponseType(typeof(IEnumerable<ClientStatusDto>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetClientStatusOptions()
        {
            try
            {
                var clientStatusOptions = await _clientService.GetClientStatusOptionsAsync();
                return Ok(clientStatusOptions);
            }
            catch (Exception ex)
            {

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        /// <summary>
        /// Verifica se um documento já existe no banco de dados
        /// </summary>
        /// <param name="taxId">Número do documento (sem máscara)</param>
        /// <returns>Resultado da verificação</returns>
        /// <response code="200">Retorna o resultado da verificação</response>
        /// <response code="400">TaxID inválido</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpGet("validate-document")]
        [ProducesResponseType(typeof(DocumentValidationResponseDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<DocumentValidationResponseDto>> ValidateDocument([FromQuery] string taxID, int documentTypeId)
        {
            try
            {

               _logger.LogInformation("Iniciando validação de documento: {TaxId}", taxID);

                // Validações
                if (string.IsNullOrWhiteSpace(taxID))
                {
                    return BadRequest(new { message = "TaxID é obrigatório." });
                }

                // Remover máscara do documento
                var cleanTaxId = new string(taxID.Where(char.IsDigit).ToArray());

                if (documentTypeId == 3)
                {
                    cleanTaxId = taxID;
                }

                if (string.IsNullOrWhiteSpace(cleanTaxId))
                {
                    return BadRequest(new { message = "TaxID deve conter pelo menos um dígito." });
                }

                // Verificar se documento existe no banco
                var existingClients = await _clientService.SearchClientsAsync(
                    orgRegNumber: null,
                    taxID: cleanTaxId,
                    companyName: null);

                var documentExists = existingClients.Any();

                var response = new DocumentValidationResponseDto
                {
                    TaxId = cleanTaxId,
                    Exists = documentExists,
                    Message = documentExists
                        ? "Documento já cadastrado no sistema."
                        : "Documento não encontrado no banco de dados.",
                    FoundClients = documentExists ? existingClients.ToList() : new List<ClientInfoDto>()
                };

                _logger.LogInformation("Validação concluída. Documento {TaxId} existe: {Exists}", cleanTaxId, documentExists);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao validar documento {TaxId}", taxID);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        /// <summary>
        /// Busca clientes pelos quais o usuário atual é responsável
        /// </summary>
        /// <returns>Lista de clientes responsáveis pelo usuário atual</returns>
        /// <response code="200">Retorna a lista de clientes responsáveis</response>
        /// <response code="401">Usuário não autenticado</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpGet("my-responsible-accounts")]
        [ProducesResponseType(typeof(ResponsibleClientsResponseDto), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        //[AllowAnonymous]
        public async Task<ActionResult<ResponsibleClientsResponseDto>> GetMyResponsibleAccounts()
        {
            try
            {
                _logger.LogInformation("Iniciando consulta de contas responsáveis pelo usuário atual...");

                // Obter usuário atual
                var currentUser = await _currentUserService.GetCurrentUserAsync(User)
                    ?? throw new UnauthorizedAccessException("Usuário não autenticado");

                // Buscar clientes baseado na função do usuário usando o serviço centralizado
                var responsibleClients = await _clientService.GetClientsWithChangesByUserFunctionAsync(
                    currentUser.UserID,
                    currentUser.Function ?? string.Empty);

                var response = new ResponsibleClientsResponseDto
                {
                    Clients = [.. responsibleClients],
                    TotalCount = responsibleClients.Count(),
                    Message = responsibleClients.Any()
                        ? "Consulta de contas responsáveis realizada com sucesso."
                        : "Nenhuma conta responsável encontrada para o usuário atual.",
                    CurrentUser = new CurrentUserDto
                    {
                        UserId = currentUser.UserID,
                        UserName = currentUser.Name,
                        UserEmail = currentUser.Email,
                        UserFunction = currentUser.Function ?? string.Empty
                    },
                };

                _logger.LogInformation("Consulta de contas responsáveis concluída. {Count} clientes encontrados para o usuário {UserId}.",
                    response.TotalCount, currentUser.UserID);

                return Ok(response);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { message = "Usuário não autenticado." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao consultar contas responsáveis pelo usuário atual");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }


        /// <summary>
        /// Busca clientes pelos quais o usuário logado pelo perfil é o responsável 
        /// </summary>
        /// <returns>Lista de clientes responsáveis pelo usuário atual</returns>
        /// <response code="200">Retorna a lista de clientes que o usuário logado pegando pelo seu perfil é o responsável</response>
        /// <response code="401">Usuário não autenticado</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpGet("my-responsible-accounts-by-profile")]
        [ProducesResponseType(typeof(ResponsibleClientsResponseDto), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        //[AllowAnonymous]
        public async Task<ActionResult<ResponsibleClientsResponseDto>> GetMyResponsibleAccountsByProfile()
        {
            try
            {
                _logger.LogInformation("Iniciando consulta de contas responsáveis pelo usuário atual...");

                // Obter usuário atual
                var currentUser = await _currentUserService.GetCurrentUserAsync(User)
                    ?? throw new UnauthorizedAccessException("Usuário não autenticado");

                var profileName = HttpContext.Request.Headers["X-User-ProfileName"].FirstOrDefault();

                // Buscar clientes baseado na função do usuário usando o serviço centralizado
                var responsibleClients = await _clientService.GetClientsWithChangesByUserProfileAsync(
                    currentUser.UserID,
                    profileName ?? string.Empty);

                var response = new ResponsibleClientsResponseDto
                {
                    Clients = [.. responsibleClients],
                    TotalCount = responsibleClients.Count(),
                    Message = responsibleClients.Any()
                        ? "Consulta de contas responsáveis realizada com sucesso."
                        : "Nenhuma conta responsável encontrada para o usuário atual.",
                    CurrentUser = new CurrentUserDto
                    {
                        UserId = currentUser.UserID,
                        UserName = currentUser.Name,
                        UserEmail = currentUser.Email,
                        UserFunction = currentUser.Function ?? string.Empty
                    },
                };

                _logger.LogInformation("Consulta de contas responsáveis concluída. {Count} clientes encontrados para o usuário {UserId}.",
                    response.TotalCount, currentUser.UserID);

                return Ok(response);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { message = "Usuário não autenticado." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao consultar contas responsáveis pelo usuário atual");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        /// <summary>
        /// Obtém as diferenças entre a versão editada e a versão original de um cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Diferenças entre as versões</returns>
        /// <response code="200">Retorna as diferenças encontradas</response>
        /// <response code="404">Cliente não encontrado</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpGet("{id}/changes")]
        [ProducesResponseType(typeof(ClientChangesDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClientChangesDto>> GetClientChanges(int id)
        {
            try
            {
                _logger.LogInformation("Iniciando busca de mudanças para o cliente {ClientId}...", id);

                var changes = await _clientService.GetClientChangesAsync(id);

                if (changes == null)
                {
                    return NotFound(new { message = "Cliente não encontrado." });
                }
                _logger.LogInformation("Mudanças encontradas para o cliente {ClientId}: {ChangeCount} alterações",
                    id, changes.Changes?.Count ?? 0);

                return Ok(changes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEBUG] Exception in GetClientChanges: {ex.Message}");
                _logger.LogError(ex, "Erro ao buscar mudanças do cliente {ClientId}", id);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, new
                    {
                        message = ex.Message,
                        detail = ex.StackTrace
                    });
                }

                return StatusCode(500, new
                {
                    message = "Erro interno do servidor"
                });

            }
        }

        /// <summary>
        /// Salva um rascunho do cliente
        /// </summary>
        /// <param name="basicData">Dados básicos do cliente</param>
        /// <returns>Cliente salvo com dados básicos e status</returns>
        /// <response code="201">Rascunho salvo com sucesso</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpPost("save-basic-data")]
        [ProducesResponseType(typeof(ClientBasicDataDto), 201)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClientBasicDataDto>> SaveBasicData([FromBody] ClientBasicDataDto basicData)
        {
            try
            {
                _logger.LogInformation("Iniciando criação de cliente com dados básicos...");

                // Validações básicas do controller
                if (basicData == null)
                {
                    return BadRequest(new { message = "Dados básicos são obrigatórios." });
                }

                if (string.IsNullOrWhiteSpace(basicData.TaxID))
                {
                    return BadRequest(new { message = "TaxID é obrigatório para criar o cliente." });
                }

                if (string.IsNullOrWhiteSpace(basicData.OrgName))
                {
                    return BadRequest(new { message = "Nome da organização é obrigatório." });
                }

                // Obter usuário atual
                var currentUser = await _currentUserService.GetCurrentUserAsync(User);
                if (currentUser == null)
                {
                    return Unauthorized(new { message = "Usuário não autenticado." });
                }

                // Chamar o service para criar o cliente com dados básicos
                var createdClient = await _clientService.CreateClientWithBasicDataAsync(basicData, currentUser.UserID);

                _logger.LogInformation("Cliente criado com sucesso com status: {Status}", createdClient.ClientStatus);

                return CreatedAtAction(nameof(GetById), new { id = 0 }, createdClient);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para criação: {Message}", ex.Message);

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
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Operação inválida para criação: {Message}", ex.Message);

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
                _logger.LogError(ex, "Erro ao criar cliente com dados básicos");
                return StatusCode(500, new { message = "Erro interno do servidor." });
            }
        }

        /// <summary>
        /// Atualiza dados básicos de um cliente existente
        /// </summary>
        /// <param name="id">ID do cliente</param>
        /// <param name="basicData">Dados básicos atualizados</param>
        /// <returns>Cliente atualizado</returns>
        /// <response code="200">Dados básicos atualizados com sucesso</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="404">Cliente não encontrado</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpPut("{id}/basic-data")]
        [ProducesResponseType(typeof(ClientInfoDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClientInfoDto>> UpdateBasicData(int id, [FromBody] ClientBasicDataDto basicData)
        {
            try
            {
                _logger.LogInformation("Iniciando atualização de dados básicos para o cliente {ClientId}...", id);

                // Validações básicas do controller
                if (basicData == null)
                {
                    return BadRequest(new { message = "Dados básicos são obrigatórios." });
                }

                if (string.IsNullOrWhiteSpace(basicData.OrgName))
                {
                    return BadRequest(new { message = "Nome da organização é obrigatório." });
                }

                // Obter usuário atual
                var currentUser = await _currentUserService.GetCurrentUserAsync(User);
                if (currentUser == null)
                {
                    return Unauthorized(new { message = "Usuário não autenticado." });
                }

                // Verificar se o cliente existe
                var existingClient = await _clientService.GetByIdAsync(id);
                if (existingClient == null)
                {
                    return NotFound(new { message = "Cliente não encontrado." });
                }

                // Chamar o service para atualizar os dados básicos
                var updatedClient = await _clientService.UpdateClientBasicDataAsync(id, basicData, currentUser.UserID);

                _logger.LogInformation("Dados básicos atualizados com sucesso para o cliente {ClientId}", id);

                return Ok(updatedClient);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para atualização: {Message}", ex.Message);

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
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Operação inválida para atualização: {Message}", ex.Message);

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
                _logger.LogError(ex, "Erro ao atualizar dados básicos do cliente {ClientId}", id);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");

            }
        }

        /// <summary>
        /// Atualiza o endereço de um cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="addressDto">Dados do endereço</param>
        /// <returns>Dados do endereço atualizado</returns>
        /// <response code="200">Endereço atualizado com sucesso</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="404">Cliente não encontrado</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpPost("{clientId}/address")]
        [ProducesResponseType(typeof(ClientAddressDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClientAddressDto>> UpdateClientAddress(int clientId, [FromBody] ClientAddressDto addressDto)
        {
             try
            {
                var result = await _addressService.UpdateClientAddressAsync(clientId, addressDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno ao salvar endereço: {ex.Message}");
            }
        }

        
        /// <summary>
        /// Obtém o endereço de um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Dados do endereço do cliente</returns>
        [HttpGet("{clientId}/address")]
        [ProducesResponseType(typeof(ClientAddressDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClientAddressDto>> GetClientAddress(int clientId)
        {
            try
            {
                var address = await _addressService.GetClientAddressAsync(clientId);
                return Ok(address);
            }
            catch (Exception ex)
            {

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");

            }
        }

        /// <summary>
        /// Obtém os contatos de um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de contatos do cliente</returns>
        [HttpGet("{clientId}/contacts")]
        [ProducesResponseType(typeof(List<ClientContactDto>), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<List<ClientContactDto>>> GetClientContacts(int clientId)
        {
            try
            {
                var contacts = await _clientService.GetClientContactsAsync(clientId);
                return Ok(contacts);
            }
            catch (Exception ex)
            {

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");

            }
        }

        /// <summary>
        /// Salva um contato para um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="contactDto">Dados do contato</param>
        /// <returns>Contato salvo</returns>
        [HttpPost("{clientId}/contacts")]
        [ProducesResponseType(typeof(ClientContactDto), 201)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClientContactDto>> SaveClientContact(int clientId, [FromBody] ClientContactDto contactDto)
        {
            try
            {
                // Validações básicas
                if (contactDto == null)
                {
                    return BadRequest(new { message = "Dados do contato são obrigatórios." });
                }

                if (contactDto.ContactsTypeID <= 0)
                {
                    return BadRequest(new { message = "Tipo de contato é obrigatório." });
                }

                if (string.IsNullOrWhiteSpace(contactDto.ContactValue))
                {
                    return BadRequest(new { message = "Valor do contato é obrigatório." });
                }

                // Definir o ClientID do contato
                contactDto.ClientID = clientId;

                // Salvar o contato usando o service
                var savedContact = await _clientService.SaveClientContactAsync(contactDto);

                return CreatedAtAction(nameof(GetClientContacts), new { clientId }, savedContact);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para salvar contato: {Message}", ex.Message);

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
                _logger.LogError(ex, "Erro ao salvar contato para o cliente {ClientId}", clientId);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");

            }
        }

        /// <summary>
        /// Atualiza um contato existente de um cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="contactId">ID do contato</param>
        /// <param name="contactDto">Dados atualizados do contato</param>
        /// <returns>Contato atualizado</returns>
        [HttpPut("{clientId}/contacts/{contactId}")]
        [ProducesResponseType(typeof(ClientContactDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClientContactDto>> UpdateClientContact(int clientId, int contactId, [FromBody] ClientContactDto contactDto)
        {
            try
            {
                // Validações básicas
                if (contactDto == null)
                {
                    return BadRequest(new { message = "Dados do contato são obrigatórios." });
                }

                if (contactDto.ContactsTypeID <= 0)
                {
                    return BadRequest(new { message = "Tipo de contato é obrigatório." });
                }

                if (string.IsNullOrWhiteSpace(contactDto.ContactValue))
                {
                    return BadRequest(new { message = "Valor do contato é obrigatório." });
                }

                // Definir os IDs
                contactDto.ClientID = clientId;
                contactDto.ClientContactID = contactId;

                // Atualizar o contato usando o service
                var updatedContact = await _clientService.UpdateClientContactAsync(contactDto);

                return Ok(updatedContact);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para atualizar contato: {Message}", ex.Message);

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
                _logger.LogError(ex, "Erro ao atualizar contato {ContactId} do cliente {ClientId}", contactId, clientId);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Remove um contato de um cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="contactId">ID do contato</param>
        /// <returns>Resultado da operação</returns>
        [HttpDelete("{clientId}/contacts/{contactId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteClientContact(int clientId, int contactId)
        {
            try
            {
                // Remover o contato usando o service
                await _clientService.DeleteClientContactAsync(contactId);

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para remover contato: {Message}", ex.Message);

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
                _logger.LogError(ex, "Erro ao remover contato {ContactId} do cliente {ClientId}", contactId, clientId);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Obtém os executivos de um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de executivos do cliente</returns>
        [HttpGet("{clientId}/executives")]
        [ProducesResponseType(typeof(List<BCKPersonDto>), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<List<BCKPersonDto>>> GetClientExecutives(int clientId)
        {
            try
            {
                var executives = await _clientService.GetClientExecutivesAsync(clientId);
                return Ok(executives);
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Salva um executivo para um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="executiveDto">Dados do executivo</param>
        /// <returns>Executivo salvo</returns>
        [HttpPost("{clientId}/executives")]
        [ProducesResponseType(typeof(BCKPersonDto), 201)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<BCKPersonDto>> SaveClientExecutive(int clientId, [FromBody] CreateBCKPersonDto executiveDto)
        {
            try
            {
                // Validações básicas
                if (executiveDto == null)
                {
                    return BadRequest(new { message = "Dados do executivo são obrigatórios." });
                }

                if (executiveDto.BCKPersonnelTypeId <= 0)
                {
                    return BadRequest(new { message = "Tipo de pessoal BCK é obrigatório." });
                }

                // Definir o ClientID do executivo
                executiveDto.ClientID = clientId;

                // Salvar o executivo usando o service
                var savedExecutive = await _clientService.SaveClientExecutiveAsync(executiveDto);

                return CreatedAtAction(nameof(GetClientExecutives), new { clientId }, savedExecutive);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para salvar executivo: {Message}", ex.Message);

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
                _logger.LogError(ex, "Erro ao salvar executivo para o cliente {ClientId}", clientId);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Atualiza um executivo existente de um cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="executiveId">ID do executivo</param>
        /// <param name="executiveDto">Dados atualizados do executivo</param>
        /// <returns>Executivo atualizado</returns>
        [HttpPut("{clientId}/executives/{executiveId}")]
        [ProducesResponseType(typeof(BCKPersonDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<BCKPersonDto>> UpdateClientExecutive(int clientId, int executiveId, [FromBody] BCKPersonDto executiveDto)
        {
            try
            {
                // Validações básicas
                if (executiveDto == null)
                {
                    return BadRequest(new { message = "Dados do executivo são obrigatórios." });
                }

                if (executiveDto.BCKPersonnelTypeId <= 0)
                {
                    return BadRequest(new { message = "Tipo de pessoal BCK é obrigatório." });
                }

                // Definir os IDs
                executiveDto.ClientID = clientId;
                executiveDto.BCKPersonID = executiveId;

                // Atualizar o executivo usando o service
                var updatedExecutive = await _clientService.UpdateClientExecutiveAsync(executiveDto);

                return Ok(updatedExecutive);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para atualizar executivo: {Message}", ex.Message);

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
                _logger.LogError(ex, "Erro ao atualizar executivo {ExecutiveId} do cliente {ClientId}", executiveId, clientId);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Remove um executivo de um cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="executiveId">ID do executivo</param>
        /// <returns>Resultado da operação</returns>
        [HttpDelete("{clientId}/executives/{executiveId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteClientExecutive(int clientId, int executiveId)
        {
            try
            {
                // Remover o executivo usando o service
                await _clientService.DeactivateBCKPersonAsync(executiveId);

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para remover executivo: {Message}", ex.Message);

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
                _logger.LogError(ex, "Erro ao remover executivo {ExecutiveId} do cliente {ClientId}", executiveId, clientId);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Atualiza o status do cliente para "Pendente Central de Cadastro"
        /// Usado quando Executivo da Conta completa o step de Contatos
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Resultado da operação</returns>
        /// <response code="200">Status atualizado com sucesso</response>
        /// <response code="404">Cliente não encontrado</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpPut("{clientId}/status/change-client-status")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> ChangeClientStatus(int clientId, int newStatusId)
        {
            try
            {
                var permitirCNPJAlfanumerico = _configuration.GetValue<bool>("Features:PermitirCnpjAlfanumerico");

                var userIdHeader = HttpContext.Request.Headers["X-User-Id"].FirstOrDefault();
                int.TryParse(userIdHeader, out int userId);

                var currentUser = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                _logger.LogInformation("Iniciando atualização de status para 'Pendente Central de Cadastro' do cliente {ClientId}...", clientId);

                // Verificar se o cliente existe
                var existingClient = await _clientService.GetByIdAsync(clientId);
                if (existingClient == null)
                {
                    return NotFound(new { message = "Cliente não encontrado." });
                }

                await _clientService.UpdateClientStatusAsync(clientId, newStatusId,userId);

                //TODO: Enviar email para a central de cadastro
                //                Dictionary<string,string> UserSystemProfileDtoList =
                //new Dictionary<string, string>
                //{
                //    { "pnakakoge@deloitte.com", "Paulo" }
                //};
                //_userSystemProfileService.GetAllBySystemProfileWithInfoAsync("Central de Cadastro").Result.ToDictionary(s => s.User.Email, s => s.User.Name);
                // Obter usuário atual

                ClientInfoDto client = await _clientService.GetByIdAsync(clientId);

                IEnumerable<ClientResponsiblePersonnelDto> clientResponsiblePersonnelDtos = await _responsiblePersonnelService.GetByClientAsync(clientId);
                Dictionary<string, string> clientResponsiblePersonnelEmails = new Dictionary<string, string>();
                if (clientResponsiblePersonnelDtos != null && clientResponsiblePersonnelDtos.Any())
                {
                    foreach (ClientResponsiblePersonnelDto ClientResponsiblePersonnel in clientResponsiblePersonnelDtos)
                    {
                        var user = await _userService.GetByIdAsync(ClientResponsiblePersonnel.UserID);
                        try
                        {
                            clientResponsiblePersonnelEmails.Add(user.Email, user.Name);
                        }
                        catch
                        {
                        }
                    }
                }

                if (client.DocumentTypeID == 1)
                {
                    client.TaxID = Convert.ToUInt64(client.TaxID).ToString(@"000\.000\.000\-00");
                }
                else if (client.DocumentTypeID == 2)
                {
                    var cnpj = client.TaxID;

                    if (permitirCNPJAlfanumerico)
                    {
                        if (!string.IsNullOrWhiteSpace(cnpj))
                        {
                            // Remove tudo que não for letra ou número
                            cnpj = System.Text.RegularExpressions.Regex.Replace(cnpj, "[^a-zA-Z0-9]", "");

                            // Deixa em maiúsculo (padrão)
                            cnpj = cnpj.ToUpper();

                            // Aplica máscara padrão: 00.000.000/0000-00
                            if (cnpj.Length == 14)
                            {
                                cnpj = System.Text.RegularExpressions.Regex.Replace(
                                    cnpj,
                                    @"^([A-Z0-9]{2})([A-Z0-9]{3})([A-Z0-9]{3})([A-Z0-9]{4})([A-Z0-9]{2})$",
                                    "$1.$2.$3/$4-$5"
                                );
                            }

                            client.TaxID = cnpj;
                        }

                    }
                    else
                    {
                        client.TaxID = Convert.ToUInt64(client.TaxID).ToString(@"00\.000\.000\/0000\-00");
                    }
                }
                
                var documentTypeOptions = await _documentsTypeService.GetAllAsync();

                Dictionary<string, string> dict = clientResponsiblePersonnelEmails ?? new Dictionary<string, string>();
                dict.Add("regNumber", client.OrgRegNumber);
                dict.Add("taxId", client.TaxID);
                dict.Add("entityName", client.EntityName);
                dict.Add("documentType", documentTypeOptions.Where(w => w.DocumentTypeID == client.DocumentTypeID).FirstOrDefault().Name);


                if ((newStatusId == 2 && client.isFix != true) || newStatusId == 4) // Saindo do draft para central
                {
                    _notificationservice.SendChangeClientStatusAsync(newStatusId, "RegistrationCentral", dict, currentUser.Email);
                }
                else if (newStatusId == 7)
                {
                    _notificationservice.SendChangeClientStatusAsync(newStatusId, "RegistrationBilling", dict, currentUser.Email);
                }

                _logger.LogInformation("Status do cliente {ClientId} atualizado para 'Pendente Central de Cadastro' com sucesso", clientId);

                return Ok(new { 
                    message = "Status do cliente atualizado para 'Pendente Central de Cadastro' com sucesso.",
                    clientId = clientId,
                    newStatus = "",
                    statusId = newStatusId
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para atualizar status: {Message}", ex.Message);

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
                _logger.LogError(ex, "Erro ao atualizar status do cliente {ClientId} para 'Pendente Central de Cadastro'", clientId);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Salva dados de Background Check e informações gerais do cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="backgroundCheckData">Dados de Background Check</param>
        /// <returns>Dados salvos</returns>
        /// <response code="200">Dados salvos com sucesso</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="404">Cliente não encontrado</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpPost("{clientId}/background-check")]
        [ProducesResponseType(typeof(BackgroundCheckStepDataDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<BackgroundCheckStepDataDto>> SaveBackgroundCheckData(int clientId, [FromBody] BackgroundCheckStepDataDto backgroundCheckData)
        {
            try
            {
                _logger.LogInformation("Iniciando salvamento de dados de Background Check para o cliente {ClientId}...", clientId);

                // Validações básicas
                if (backgroundCheckData == null)
                {
                    return BadRequest(new { message = "Dados de Background Check são obrigatórios." });
                }

                // Verificar se o cliente existe
                var existingClient = await _clientService.GetByIdAsync(clientId);
                if (existingClient == null)
                {
                    return NotFound(new { message = "Cliente não encontrado." });
                }

                // Definir o ClientID
                backgroundCheckData.ClientID = clientId;

                // Salvar os dados usando o service
                var savedData = await _clientService.SaveBackgroundCheckDataAsync(backgroundCheckData);

                _logger.LogInformation("Dados de Background Check salvos com sucesso para o cliente {ClientId}", clientId);

                return Ok(savedData);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para salvar Background Check: {Message}", ex.Message);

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
                _logger.LogError(ex, "Erro ao salvar dados de Background Check para o cliente {ClientId}", clientId);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }




        /// <summary>
        /// Busca cliente por ID
        /// </summary>
        [HttpGet("responsible-personnel/{id}")]
        //[Authorize(Roles = "Admin, User")]
        public async Task<ActionResult<ClientResponsiblePersonnelDto>> GetResponsiblePersonnelById(int id)
        {
            try
            {
                var client = await _responsiblePersonnelService.GetByIdAsync(id);
                if (client == null)
                    return NotFound();

                return Ok(client);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar ClientResponsiblePersonnelDto");

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Adiciona uma pessoa responsável ao cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="createDto">Dados para criar a pessoa responsável</param>
        /// <returns>Pessoa responsável criada</returns>
        /// <response code="200">Pessoa responsável adicionada com sucesso</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="404">Cliente não encontrado</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpPost("{clientId}/responsible-personnel")]
        [ProducesResponseType(typeof(ClientResponsiblePersonnelDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClientResponsiblePersonnelDto>> AddResponsiblePersonnel(int clientId, [FromBody] CreateClientResponsiblePersonnelDto createDto)
        {
            try
            {
                _logger.LogInformation("Iniciando adição de pessoa responsável para o cliente {ClientId}...", clientId);

                // Validações básicas
                if (createDto == null)
                {
                    return BadRequest(new { message = "Dados da pessoa responsável são obrigatórios." });
                }

                // Verificar se o cliente existe
                var existingClient = await _clientService.GetByIdAsync(clientId);
                if (existingClient == null)
                {
                    return NotFound(new { message = "Cliente não encontrado." });
                }

                // Definir o ClientID
                createDto.ClientID = clientId;

                // Obter o usuário atual para ChangedByUserID
                var currentUser = await _currentUserService.GetCurrentUserAsync(User);
                if (currentUser != null)
                {
                    createDto.ChangedByUserID = currentUser.UserID;
                }

                // Salvar via serviço
                var savedData = await _responsiblePersonnelService.AddResponsiblePersonnelAsync(createDto);

                _logger.LogInformation("Pessoa responsável adicionada com sucesso para o cliente {ClientId}", clientId);

                return Ok(savedData);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para adicionar pessoa responsável: {Message}", ex.Message);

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
                _logger.LogError(ex, "Erro ao adicionar pessoa responsável para o cliente {ClientId}", clientId);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }


        /// <summary>
        /// Adiciona uma pessoa responsável ao cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="createDto">Dados para criar a pessoa responsável</param>
        /// <returns>Pessoa responsável criada</returns>
        /// <response code="200">Pessoa responsável adicionada com sucesso</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="404">Cliente não encontrado</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpPut("{personelId}/responsible-personnel")]
        [ProducesResponseType(typeof(ClientResponsiblePersonnelDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ClientResponsiblePersonnelDto>> UpdateResponsiblePersonnel(int personelId,CreateClientResponsiblePersonnelDto dto)
        {
            try
            {
                return  Ok(await _clientService.UpdateClientResponsiblePersonnelAsync(personelId, dto));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para adicionar pessoa responsável: {Message}", ex.Message);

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
                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Remove uma pessoa responsável do cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="responsiblePersonnelId">ID da pessoa responsável</param>
        /// <returns>Resultado da operação</returns>
        /// <response code="200">Pessoa responsável removida com sucesso</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="404">Cliente ou pessoa responsável não encontrada</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpDelete("{clientId}/responsible-personnel/{responsiblePersonnelId}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> RemoveResponsiblePersonnel(int clientId, int responsiblePersonnelId)
        {
            try
            {
                _logger.LogInformation("Iniciando remoção da pessoa responsável {ResponsiblePersonnelId} do cliente {ClientId}...", responsiblePersonnelId, clientId);

                // Validações básicas
                if (responsiblePersonnelId <= 0)
                {
                    return BadRequest(new { message = "ID da pessoa responsável é obrigatório e deve ser maior que zero." });
                }

                // Verificar se o cliente existe
                var existingClient = await _clientService.GetByIdAsync(clientId);
                if (existingClient == null)
                {
                    return NotFound(new { message = "Cliente não encontrado." });
                }

                // Verificar se a pessoa responsável existe e pertence ao cliente
                var responsiblePersonnel = await _responsiblePersonnelService.GetByClientAsync(clientId);
                var targetPersonnel = responsiblePersonnel.FirstOrDefault(rp => rp.ClientResponsiblePersonnelID == responsiblePersonnelId);
                
                if (targetPersonnel == null)
                {
                    return NotFound(new { message = "Pessoa responsável não encontrada para este cliente." });
                }

                // Remover via serviço
                var removed = await _responsiblePersonnelService.RemoveResponsiblePersonnelAsync(responsiblePersonnelId);

                if (!removed)
                {
                    return NotFound(new { message = "Pessoa responsável não encontrada ou não pôde ser removida." });
                }

                _logger.LogInformation("Pessoa responsável {ResponsiblePersonnelId} removida com sucesso do cliente {ClientId}", responsiblePersonnelId, clientId);

                return Ok(new { 
                    message = "Pessoa responsável removida com sucesso.",
                    clientId = clientId,
                    responsiblePersonnelId = responsiblePersonnelId,
                    removed = true
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para remover pessoa responsável: {Message}", ex.Message);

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
                _logger.LogError(ex, "Erro ao remover pessoa responsável {ResponsiblePersonnelId} do cliente {ClientId}", responsiblePersonnelId, clientId);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Retorna o Executivo do cliente
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("{clientId}/executive-responsible")]
        public async Task<ActionResult<ClientResponsiblePersonnelDto>> GetExecutiveResponsible(int clientId)
        {
            var responsibles = await _responsiblePersonnelService.GetByClientAsync(clientId);

            var executive =
                responsibles.FirstOrDefault(x =>
                    x.ResponsibilityTypeID ==
                    (int)ResponsibleTypeEnum.Executive);

            if (executive == null)
                return Ok(null);

            return Ok(executive);
        }


        /// <summary>
        /// Remove uma pessoa responsável do cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="responsiblePersonnelId">ID da pessoa responsável</param>
        /// <returns>Resultado da operação</returns>
        /// <response code="200">Pessoa responsável removida com sucesso</response>
        /// <response code="400">Dados de entrada inválidos</response>
        /// <response code="404">Cliente ou pessoa responsável não encontrada</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpDelete("{clientId}/responsible-personnel-lcsp/{userId}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> RemoveResponsiblePersonnelAllLCSP(int clientId, int userId)
        {
            try
            {
                _logger.LogInformation("Iniciando remoção dos LCSP, menos {responsiblePersonnelIdExcept} do cliente {ClientId}...", userId, clientId);

                // Validações básicas
                if (userId <= 0)
                {
                    return BadRequest(new { message = "ID da exceção da pessoa responsável é obrigatório e deve ser maior que zero." });
                }

                // Verificar se o cliente existe
                var existingClient = await _clientService.GetByIdAsync(clientId);
                if (existingClient == null)
                {
                    return NotFound(new { message = "Cliente não encontrado." });
                }

                // Verificar se a pessoa responsável existe e pertence ao cliente
                var responsiblePersonnel = await _responsiblePersonnelService.GetByClientAsync(clientId);
                List<ClientResponsiblePersonnelDto> targetPersonnel = responsiblePersonnel.Where(rp => rp.ResponsibilityTypeID == 2 && rp.UserID != userId).ToList();

                bool removed = true;
                if (targetPersonnel != null && targetPersonnel.Any())
                {
                    foreach (ClientResponsiblePersonnelDto clientResponsiblePersonnelDto in targetPersonnel)
                    {
                        removed = await _responsiblePersonnelService.RemoveResponsiblePersonnelAsync(clientResponsiblePersonnelDto.ClientResponsiblePersonnelID);
                    }
                    
                }

                // Remover via serviço
                

                if (!removed)
                {
                    return NotFound(new { message = "LCSP não encontrada ou não pôde ser removida." });
                }

                _logger.LogInformation("LCSP com exceção do id {userId} removida com sucesso do cliente {ClientId}", userId, clientId);

                return Ok(new
                {
                    message = "Pessoa responsável removida com sucesso.",
                    clientId = clientId,
                    responsiblePersonnelId = userId,
                    removed = true
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para remover os LCSP: {Message}", ex.Message);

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
                _logger.LogError(ex, "Erro ao remover os LCSP, e mantendo pessoa responsável {ResponsiblePersonnelId} do cliente {ClientId}", userId, clientId);

                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Atribuo o Executivo como Responsável pelo cadastro do cliente
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="executiveUserID"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        [HttpPost("{clientId}/executiveAssignAccount/{executiveUserID}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> ExecutiveAssignAccount(int clientId, int executiveUserID)
        {
            var client = await _clientService.GetByIdAsync(clientId);

            if (client == null) return NotFound();

            CreateClientResponsiblePersonnelDto createCRPDto = new CreateClientResponsiblePersonnelDto();

            createCRPDto.ClientID = clientId;
            createCRPDto.UserID = executiveUserID;
            createCRPDto.ResponsibilityTypeID = 1;   // Executivo
            createCRPDto.ChangedByUserID = executiveUserID;
            createCRPDto.IsActive = true;

            await _clientService.AddClientResponsiblePersonnelAsync(createCRPDto);

            return Ok();
        }


        /// <summary>
        /// Inativa o cliente
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpPost("{clientId}/inactivate")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Inactivate(int clientId)
        {

            var userIdHeader = HttpContext.Request.Headers["X-User-Id"].FirstOrDefault();
            int.TryParse(userIdHeader, out int userId);


            var client = await _clientService.GetByIdAsync(clientId);
            if (client == null) return NotFound();

            if (client.StatusID == (int)ClientStatusEnum.Descartado)
                throw new InvalidOperationException("Cliente já está inativo.");

            await _clientService.UpdateClientStatusAsync(clientId, (int)ClientStatusEnum.Descartado, userId);

            return Ok();
        }

        /// <summary>
        /// Altero o status do cliente para Rascunho
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpPost("{clientId}/change-status-to-draft")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> ChangeStatusToDraft(int clientId)
        {

            var userIdHeader = HttpContext.Request.Headers["X-User-Id"].FirstOrDefault();
            int.TryParse(userIdHeader, out int userId);

            var client = await _clientService.GetByIdAsync(clientId);
            if (client == null) return NotFound();

            await _clientService.UpdateClientStatusAsync(clientId, (int)ClientStatusEnum.Draft,userId);

            return Ok();
        }

        /// <summary>
        /// Altera o status do Cliente e o usuário da Central de Cadastro se atribui para ser o responsável
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="registrationCentralUserId"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        [HttpPost("{clientId}/changestatustoanalysis/{registrationCentralUserId}/{blockReplaceIfExists}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> ChangeStatusToAnalysis(int clientId, int registrationCentralUserId, bool blockReplaceIfExists = false)
        {
            var client = await _clientService.GetByIdAsync(clientId);
            if (client == null) return NotFound();

            if (client.StatusID == (int)ClientStatusEnum.EmAnalise) throw new InvalidOperationException("Cliente já está em Análise.");

            await _clientService.UpdateClientStatusRegistrationCentralUserAsync(clientId, (int)ClientStatusEnum.EmAnalise, registrationCentralUserId, blockReplaceIfExists);

            return Ok();
        }

        /// <summary>
        /// Altera o status do Cliente e o usuário da Central de Cadastro se atribui para ser o responsável
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="registrationCentralUserId"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        [HttpPost("{clientId}/changestatustoriskanalysis/{registrationCentralUserId}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> ChangeStatusToRiskAnalysis(int clientId, int registrationCentralUserId)
        {
            var client = await _clientService.GetByIdAsync(clientId);
            if (client == null) return NotFound();

            if (client.StatusID == (int)ClientStatusEnum.AnaliseDeRisco) throw new InvalidOperationException("Cliente já está em Análise de Risco.");

            await _clientService.UpdateClientStatusAsync(clientId, (int)ClientStatusEnum.AnaliseDeRisco);

            return Ok();
        }

        /// <summary>
        /// Retorna o responsável da Central de Cadastro pelo Cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Nome do usuário</returns>
        [HttpGet("{clientId}/getRegistrationCenterUser")]
        public async Task<ActionResult<ClientResponsiblePersonnelWithUserDto>> GetRegistrationCenterUser(int clientId)
        {
            if (clientId <= 0)
                return BadRequest("ClientId inválido.");

            ClientResponsiblePersonnelWithUserDto crp = await _clientService.GetRegistrationCenterUserAsync(clientId);

            // Se não existir, retorna string vazia
            if(crp == null)
                return Ok(null);
            else
                return Ok(crp);
        }

        [HttpPost("{clientId}/assignUserToClient/{registrationCentralUserId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> AssignUserToClient(int clientId, int registrationCentralUserId)
        {
            // Validação básica
            if (clientId <= 0 || registrationCentralUserId <= 0)
                return BadRequest(new { success = false, message = "IDs inválidos." });

            try
            {
                // Busca cliente
                var client = await _clientService.GetByIdAsync(clientId);
                if (client == null)
                    return NotFound(new { success = false, message = "Cliente não encontrado." });

                int newStatusId = 0;

                if (client.StatusID < 4)
                {
                    newStatusId = (int)ClientStatusEnum.EmAnalise;
                }
                else if (client.StatusID >= 5)
                {
                    newStatusId = (int)ClientStatusEnum.AnaliseDeRisco;
                }

                // Chama service para atribuir usuário e alterar status
                await _clientService.AssignUserToClientAsync(clientId, registrationCentralUserId, newStatusId);

                // Retorno de sucesso
                return Ok(new { success = true, message = "Usuário atribuído ao cliente com sucesso!" });
            }
            catch (Exception ex)
            {
                // Retorno de erro padronizado
                if (_env.IsDevelopment())
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }

                return StatusCode(500, "Erro interno do servidor");
            }
        }

        [AllowAnonymous]
        [HttpGet("current-bck-client")]
        public async Task<IActionResult> GetCurrentBCKByClient([FromQuery] int clientId)
        {
            BackgroundCheckStepDataDto bck = await _clientService.GetBackgroundCheckDataAsync(clientId);

            if (bck.CurrentBCK == null)
            {
                return Ok(new
                {
                    bckId = 0,
                    exists = false
                });
            }

            return Ok(new
            {
                bckId = bck.CurrentBCK.Id,
                exists = true,
                business = bck.CurrentBCK.Business,
                bckTypeId = bck.CurrentBCK.BCKTypeId,
                bckCreation_SN = bck.CurrentBCK.BCKCreation_SN,
                bckFinalization_SN = bck.CurrentBCK.BCKFinalization_SN,
                bckIDSN = bck.CurrentBCK.BCKID_SN
            });
        }

        [HttpPost("finalize-bck")]
        public async Task<IActionResult> FinalizeBck([FromBody] FinalizeBckRequestDto dto)
        {
            var userIdHeader = HttpContext.Request.Headers["X-User-Id"].FirstOrDefault();
            int.TryParse(userIdHeader, out int userId);

            await _clientService.FinalizeBCKAsync(dto, userId);

            await _clientService.UpdateClientStatusAsync(dto.ClientId, ClientStatusEnum.Finalizado.GetHashCode(), userId);

            return Ok(new
            {
                success = true,
                message = "BCK finalizado com sucesso."
            });
        }


    }
}