using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class TaxonomyCNAEController : BaseController
    {
        public TaxonomyCNAEController(LoggedUserHelper loggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<TaxonomyCNAEController> logger) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {


        }

        [HttpGet]
        public async Task<IActionResult> Search(string codigoCNAE)
        {
            if (string.IsNullOrWhiteSpace(codigoCNAE))
            {
                return BadRequest("Indique pelo menos um código para busca do CNAE");
            }

            var taxonomyCNAE = await _api.CallApiForUserAsync<TaxonomyCNAEViewModel>("MyApi", options =>
            {
                options.RelativePath = $"api/TaxonomyCNAE/search/{codigoCNAE}";
                options.HttpMethod = "GET";
            });

            if (taxonomyCNAE == null)
            {
                return Json(new { erro = true, mensagem = "CNAE não encontrado" });
            }

            // devolve JSON desserializado
            return Json(taxonomyCNAE);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllIndustries()
        {
            var result = await _api.CallApiForUserAsync<IEnumerable<TaxonomyCNAEViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/TaxonomyCNAE/getAllIndustries";
                options.HttpMethod = "GET";
            });

            if (result == null)
            {
                return Json(new { erro = true, mensagem = "Industry não encontrado" });
            }

            // devolve JSON desserializado
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetByIndustry(string primaryIndustryName)
        {
            if (string.IsNullOrWhiteSpace(primaryIndustryName))
            {
                return BadRequest();
            }

            var result = await _api.CallApiForUserAsync<IEnumerable<TaxonomyCNAEViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/TaxonomyCNAE/getByIndustry/{primaryIndustryName}";
                options.HttpMethod = "GET";
            });

            if (result == null)
            {
                return Json(new { erro = true, mensagem = "Industry não encontrado" });
            }

            // devolve JSON desserializado
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetSectorByIndustry(string industry)
        {
            if (string.IsNullOrWhiteSpace(industry))
            {
                return BadRequest();
            }

            var result = await _api.CallApiForUserAsync<IEnumerable<TaxonomyCNAEViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/TaxonomyCNAE/getSectorByIndustry/{industry}";
                options.HttpMethod = "GET";
            });

            if (result == null)
            {
                return Json(new { erro = true, mensagem = "Setor não encontrado" });
            }

            // devolve JSON desserializado
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetSubSectorBySector(string sector)
        {
            if (string.IsNullOrWhiteSpace(sector))
            {
                return BadRequest();
            }

            var result = await _api.CallApiForUserAsync<IEnumerable<TaxonomyCNAEViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/TaxonomyCNAE/getSubSectorBySector/{sector}";
                options.HttpMethod = "GET";
            });

            if (result == null)
            {
                return Json(new { erro = true, mensagem = "SubSetor não encontrado" });
            }

            // devolve JSON desserializado
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetCNAEByFilters(string industry, string sector, string subSector)
        {
            if (string.IsNullOrWhiteSpace(industry) && string.IsNullOrWhiteSpace(sector) && string.IsNullOrWhiteSpace(subSector))
            {
                return BadRequest("Informe pelo menos um filtro para pesquisa.");
            }

            // Faz o encode de cada parâmetro individualmente
            var encodedIndustry = Uri.EscapeDataString(industry ?? string.Empty);
            var encodedSector = Uri.EscapeDataString(sector ?? string.Empty);
            var encodedSubSector = Uri.EscapeDataString(subSector ?? string.Empty);

            var cnaes = await _api.CallApiForUserAsync<IEnumerable<TaxonomyCNAEViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/TaxonomyCNAE/getCNAEByFilters?Industria={encodedIndustry}&Setor={encodedSector}&Subsegmento={encodedSubSector}";
                options.HttpMethod = "GET";
            });

            if (cnaes == null || !cnaes.Any())
            {
                return Json(new { erro = true, mensagem = "CNAE não encontrado" });
            }

            return Json(cnaes);
        }
    }
}


