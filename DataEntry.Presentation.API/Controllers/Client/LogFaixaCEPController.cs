using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Application.Services;
using DataEntry.Client.Domain.Entities;
using DataEntry.Presentation.API.Controllers.Client;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.Controllers.Client
{
    /// <summary>
    /// Controller para operações relacionadas LogFaixaController
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    //[Authorize]
    public class LogFaixaCEPController : ControllerBase
    {
        private readonly ILogFaixaCEPService _service;

        public LogFaixaCEPController(
            ILogFaixaCEPService logFaixasCEPService)
        {
            _service = logFaixasCEPService ?? throw new ArgumentNullException(nameof(logFaixasCEPService));
        }

        [HttpPost("AddLog")]
        public async Task<IActionResult> AddLog([FromBody] LogFaixaCEPDto logFaixasCEPDto)
        {
            try
            {
                if (logFaixasCEPDto == null)
                    return BadRequest();

                await _service.AddAsync(logFaixasCEPDto);

                return Ok(new {success = true, message = "Log registrado com sucesso"});
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        
    }
}
