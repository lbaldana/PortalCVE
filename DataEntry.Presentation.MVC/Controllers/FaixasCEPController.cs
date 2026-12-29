using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Presentation.MVC.DataAnottations;
using DataEntry.Presentation.MVC.Enums;
using DataEntry.Presentation.MVC.Extensions;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using DataEntry.Shared.Common.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Identity.Abstractions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class FaixasCEPController : BaseController
    {
        public FaixasCEPController(
            LoggedUserHelper loggedUserHelper,
            DownstreamApiHelper downstreamApiHelper,
            IDownstreamApi api,
            ILogger<FaixasCEPController> logger) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {

        }

        [HttpGet]
        public async Task<IActionResult> GetByLocalidade(string localidade, string uf)
        {
            if (String.IsNullOrEmpty(localidade) || String.IsNullOrEmpty(uf))
            {
                return NotFound();
            }

            var faixas = await _api.CallApiForUserAsync<List<FaixasCEPViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/FaixasCEP/getbylocalidade?Localidade={localidade}&UF={uf}";
                options.HttpMethod = "GET";
            });

            if (faixas == null || !faixas.Any())
            {
                return Json(new { erro = true, mensagem = "Localidade não encontrada" });
            }

            return Json(faixas);
        }

       

    }
}
