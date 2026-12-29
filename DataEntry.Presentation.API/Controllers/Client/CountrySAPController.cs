using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Application.Services;
using DataEntry.Client.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Metrics;

namespace DataEntry.Presentation.Controllers.Client
{
    // Controller API
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CountrySAPController : ControllerBase
    {
        private readonly ICountrySAPService _service;

        public CountrySAPController(ICountrySAPService service)
        {
            _service = service;
        }

        // GET: api/CountrySAP
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CountrySAP>>> GetAll()
        {
            var countries = await _service.GetAllAsync();
            return Ok(countries);
        }

        // GET: api/CountrySAP/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CountrySAP>> GetById(int id)
        {
            var country = await _service.GetByIdAsync(id);
            if (country == null) return NotFound();
            return Ok(country);
        }

        [HttpGet("getByPrefix/{countryPrefix}")]
        public async Task<ActionResult<CountrySAP>> GetByPrefix(string countryPrefix)
        {
            var country = await _service.GetByPrefixAsync(countryPrefix);
            if (country == null) return NotFound();
            return Ok(country);
        }

        [HttpGet("find")]
        [ProducesResponseType(typeof(CountrySAPSearchResponseDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<CountrySAPSearchResponseDto>> Find([FromQuery] CountrySAPSearchRequestDto request)
        {
            try
            {
                var country = await _service.FindAsync( request.CountryID,
                                                        request.CountryName,
                                                        request.CountryPrefix);

                if (country == null) return NotFound();
                return Ok(country);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor." });
            }
        }

    }
}