using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;
using Newtonsoft.Json;
using System.Diagnostics.Metrics;
using System.Text.Json;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class CountrySAPController : BaseController
    {
        public CountrySAPController(
            LoggedUserHelper loggedUserHelper,
            DownstreamApiHelper downstreamApiHelper,
            IDownstreamApi api,
            ILogger<CountrySAPController> logger
        ) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _api.CallApiForUserAsync<IEnumerable<CountrySAPViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/CountrySAP";
                options.HttpMethod = "GET";
            });

            if (result == null || !result.Any())
                return Json(new { erro = true, mensagem = "Nenhum país encontrado." });

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var country = await _api.CallApiForUserAsync<CountrySAPViewModel>("MyApi", options =>
            {
                options.RelativePath = $"api/CountrySAP/{id}";
                options.HttpMethod = "GET";
            });

            if (country == null)
                return Json(new { erro = true, mensagem = "País não encontrado." });

            return Json(country);
        }

        [HttpGet]
        public async Task<IActionResult> GetByPrefix(string countryPrefix)
        {
            if (String.IsNullOrEmpty(countryPrefix))
            {
                return NotFound();
            }
           
            var country = await _api.CallApiForUserAsync<CountrySAPViewModel>("MyApi", options =>
            {
                options.RelativePath = $"api/CountrySAP/GetByPrefix/{countryPrefix}";
                options.HttpMethod = "GET";
            });

            if (country == null)
                return Json(new { erro = true, mensagem = "País não encontrado." });

            return Json(country);
        }

        [HttpGet]
        public async Task<IActionResult> Find(int? countryID = null, string? countryName = null, string? countryPrefix = null)
        {
            var response = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = $"api/CountrySAP/find?CountryID={countryID}&CountryName={countryName}&CountryPrefix={countryPrefix}";
                options.HttpMethod = "GET";
            });

            if (response == null || !response.IsSuccessStatusCode)
                return Json(new { erro = true, mensagem = "País não encontrado." });

            var content = await response.Content.ReadAsStringAsync();

            // Desserializa o conteúdo retornado pela API interna
            var country = JsonConvert.DeserializeObject<CountrySAP>(content);

            if (country == null)
                return Json(new { erro = true, mensagem = "País não encontrado." });

            return Json(country);
        }


    }
}