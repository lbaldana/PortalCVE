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
    /// Controller para operações relacionadas BCK Approval History
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class FaixasCEPController : ControllerBase
    {
        private readonly IFaixasCEPService _service;

        public FaixasCEPController(
            IFaixasCEPService faixasCEPService)
        {
            _service = faixasCEPService ?? throw new ArgumentNullException(nameof(faixasCEPService));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet("getbylocalidade")]
        [ProducesResponseType(typeof(FaixasCEPDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IEnumerable<FaixasCEPDto>>> GetByLocalidade([FromQuery] FaixasCEPRequestDto request)
        {
            var resultList = await _service.GetByLocalidadeUFAsync(request.Localidade, request.UF);

            if (resultList == null)
            {
                return NotFound(new { erro = true, mensagem = "Localidade não encontrada" });
            }

            return Ok(resultList);
        }
    }
}
