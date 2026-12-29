using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.Controllers.Client
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CountryStatesSAPController : ControllerBase
    {
        private readonly ICountryStatesSAPService _service;

        public CountryStatesSAPController(ICountryStatesSAPService service)
        {
            _service = service;
        }

        // GET: api/CountryStatesSAP
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CountryStatesSAP>>> GetAll()
        {
            var states = await _service.GetAllAsync();
            return Ok(states);
        }

        // GET: api/CountryStatesSAP/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CountryStatesSAP>> GetById(int id)
        {
            var state = await _service.GetByIdAsync(id);
            if (state == null) return NotFound();
            return Ok(state);
        }

        // GET: api/CountryStatesSAP/getByCountry/{countryPrefix}
        [HttpGet("getByCountry/{countryPrefix}")]
        public async Task<ActionResult<IEnumerable<CountryStatesSAP>>> GetByCountry(string countryPrefix)
        {
            var states = await _service.GetByCountryAsync(countryPrefix);
            return Ok(states);
        }
    }
}