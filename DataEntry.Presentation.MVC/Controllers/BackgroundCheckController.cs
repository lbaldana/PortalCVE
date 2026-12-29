using DataEntry.Client.Application.DTOs;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class BackgroundCheckController : BaseController
    {

        public BackgroundCheckController(
           LoggedUserHelper loggedUserHelper,
           DownstreamApiHelper downstreamApiHelper,
           IDownstreamApi api,
           ILogger<CountrySAPController> logger
       ) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {
        }

        [HttpGet]
        public async Task<IActionResult> Consultar(string documentNumber, string entityName)
        {
            var response = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = $"api/background-check/consultar?documentNumber={documentNumber}&entityName={entityName}";
                options.HttpMethod = "GET";
            });

            if (response.StatusCode == HttpStatusCode.NoContent)
                return NoContent();

            var apiResult = await response.Content.ReadFromJsonAsync<ApiExpirationResponse>();

            var vm = new BackgroundCheckExpirationViewModel
            {
                NormalExpirationDate = apiResult?.NormalExpirationDate?.ToString("dd/MM/yyyy"),
                AdditionalExpirationDate = apiResult?.AdditionalExpirationDate?.ToString("dd/MM/yyyy"),
                SanctionExpirationDate = apiResult?.SanctionExpirationDate?.ToString("dd/MM/yyyy")
            };

            return Json(vm);
        }
    }

    public class ApiExpirationResponse
    {
        public DateTime? NormalExpirationDate { get; set; }
        public DateTime? AdditionalExpirationDate { get; set; }
        public DateTime? SanctionExpirationDate { get; set; }
    }
}
