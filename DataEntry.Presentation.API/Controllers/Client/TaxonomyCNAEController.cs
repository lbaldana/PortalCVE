using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Application.Services;
using DataEntry.Presentation.API.Controllers.Client;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.Controllers.Client
{
    // Controller API
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class TaxonomyCNAEController : ControllerBase
    {
        private readonly ITaxonomyCNAEService _taxonomyCNAEService;

        public TaxonomyCNAEController(ITaxonomyCNAEService cnaeService)
        {
            _taxonomyCNAEService = cnaeService;
        }

        /// <summary>
        /// Retorna o CNAE buscando pelo código
        /// </summary>
        /// <param name="codigoCNAE"></param>
        /// <returns></returns>
        [HttpGet("search/{codigoCNAE}")]
        [ProducesResponseType(typeof(TaxonomyCNAEDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<TaxonomyCNAEDto>> BuscarPorCodigo(string codigoCNAE)
        {
            var result = await _taxonomyCNAEService.GetByCodeAsync(codigoCNAE);

            if (result == null)
            {
                return NotFound(new { erro = true, mensagem = "CNAE não encontrado" });
            }

            return Ok(result); // DTO retornando JSON normalmente
        }

        /// <summary>
        /// Retorna a lista de CNAEs filtrando por Industry
        /// </summary>
        /// <returns>Lista de TaxonomyCNAE filtrados</returns>
        [HttpGet("getAllIndustries")]
        [ProducesResponseType(typeof(IEnumerable<TaxonomyCNAEDto>), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IEnumerable<TaxonomyCNAEDto>>> GetAllIndustries()
        {
            var result = await _taxonomyCNAEService.GetAllIndustriesAsync();

            if (result == null || !result.Any())
            {
                return NotFound(new { erro = true, mensagem = "Nenhuma Industry encontrada" });
            }

            return Ok(result);
        }

        /// <summary>
        /// Retorna a lista de CNAEs filtrando por Industry
        /// </summary>
        /// <param name="industry">Nome da indústria</param>
        /// <returns>Lista de TaxonomyCNAE filtrados</returns>
        [HttpGet("getByIndustry/{industry}")]
        [ProducesResponseType(typeof(IEnumerable<TaxonomyCNAEDto>), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IEnumerable<TaxonomyCNAEDto>>> GetByIndustry(string industry)
        {
            var result = await _taxonomyCNAEService.GetByIndustryAsync(industry);

            if (result == null || !result.Any())
            {
                return NotFound(new { erro = true, mensagem = "Nenhum registro encontrado para o Industry informado." });
            }

            return Ok(result);
        }

        /// <summary>
        /// Retorna a lista de Setores do CNAE filtrando por industria
        /// </summary>
        /// <param name="industry"></param>
        /// <returns></returns>
        [HttpGet("getSectorByIndustry/{industry}")]
        [ProducesResponseType(typeof(IEnumerable<TaxonomyCNAEDto>), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IEnumerable<TaxonomyCNAEDto>>> GetSectorByIndustry(string industry)
        {
            var result = await _taxonomyCNAEService.GetSectorByIndustryAsync(industry);

            if (result == null)
            {
                return NotFound(new { erro = true, mensagem = "Setor não encontrado" });
            }

            return Ok(result);
        }

        /// <summary>
        /// Retorna a lista de SubSegmentos do CNAE filtrando por Setor
        /// </summary>
        /// <param name="sector"></param>
        /// <returns></returns>
        [HttpGet("getSubSectorBySector/{sector}")]
        [ProducesResponseType(typeof(IEnumerable<TaxonomyCNAEDto>), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IEnumerable<TaxonomyCNAEDto>>> GetSubSectorBySector(string sector)
        {
            var result = await _taxonomyCNAEService.GetSubSectorBySectorAsync(sector);

            if (result == null)
            {
                return NotFound(new { erro = true, mensagem = "SubSetor não encontrado" });
            }

            return Ok(result);
        }

       /// <summary>
       /// Retorna uma lista de Codigo CNAE e Descrição
       /// </summary>
       /// <param name="request"></param>
       /// <returns></returns>
        [HttpGet("getCNAEByFilters")]
        [ProducesResponseType(typeof(TaxonomyCNAEDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IEnumerable<TaxonomyCNAEDto>>> SearchGroups([FromQuery] TaxonomyCNAESearchRequestDto request)
        {
            var result = await _taxonomyCNAEService.GetCNAEByFiltersAsync(request.Industria, request.Setor, request.Subsegmento);

            if (result == null)
            {
                return NotFound(new { erro = true, mensagem = "CNAE não encontrado" });
            }

            return Ok(result);
        }
    }
}
