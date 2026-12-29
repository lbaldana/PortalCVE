using DataEntry.Client.Application.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DataEntry.Presentation.API.Controllers.Config
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ConfigController : ControllerBase
    {
        private readonly FeatureOptions _features;

        public ConfigController(IOptions<FeatureOptions> options)
        {
            _features = options.Value;
        }

        [Authorize]
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                permitirCnpjAlfanumerico = _features.PermitirCnpjAlfanumerico,
                mockAPIReceita = _features.MockAPIReceita
            });
        }
    }
}
