using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class CountryStatesSAPController : BaseController
    {
        public CountryStatesSAPController(
            LoggedUserHelper loggedUserHelper,
            DownstreamApiHelper downstreamApiHelper,
            IDownstreamApi api,
            ILogger<CountryStatesSAPController> logger
        ) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _api.CallApiForUserAsync<IEnumerable<CountryStatesSAPViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/CountryStatesSAP";
                options.HttpMethod = "GET";
            });

            if (result == null || !result.Any())
                return Json(new { erro = true, mensagem = "Nenhum estado encontrado." });

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var state = await _api.CallApiForUserAsync<CountryStatesSAPViewModel>("MyApi", options =>
            {
                options.RelativePath = $"api/CountryStatesSAP/{id}";
                options.HttpMethod = "GET";
            });

            if (state == null)
                return Json(new { erro = true, mensagem = "Estado não encontrado." });

            return Json(state);
        }

        [HttpGet]
        public async Task<IActionResult> GetByCountry(string countryPrefix)
        {
            if (String.IsNullOrEmpty(countryPrefix))
            {
                return NotFound();
            }

            var states = await _api.CallApiForUserAsync<IEnumerable<CountryStatesSAPViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/CountryStatesSAP/getByCountry/{countryPrefix}";
                options.HttpMethod = "GET";
            });

            if (states == null || !states.Any())
                return Json(new { erro = true, mensagem = "Nenhum estado encontrado para o país informado." });

            return Json(states);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string stateCode)
        {
            if (string.IsNullOrWhiteSpace(stateCode))
            {
                return BadRequest();
            }

            var state = await _api.CallApiForUserAsync<CountryStatesSAPViewModel>("MyApi",
            options =>
            {
                options.RelativePath = $"api/CountryStatesSAP/search/{stateCode}";
                options.HttpMethod = "GET";
            });

            if (state == null)
            {
                return NotFound();
            }

            return Json(state);
        }
    }
}