using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;

namespace DataEntry.Presentation.Controllers.Client
{
    [ApiController]
    [Route("api/background-check")]
    public class BackgroundCheckController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public BackgroundCheckController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        ///  Consulta se existe BCK para o pesquisado (BCKPerson)
        /// </summary>
        /// <param name="documentNumber"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        [Authorize]
        [HttpGet("consultar")]
        public async Task<IActionResult> Consultar(string documentNumber, string entityName)
        {
            var client = _httpClientFactory.CreateClient();

            var user = _configuration.GetSection("ServiceNowCredentials:User");
            var password = _configuration.GetSection("ServiceNowCredentials:Pass");

            var auth = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(user + ":" + password)
                );

            client.DefaultRequestHeaders.Add("Accept", "application/json");
            client.DefaultRequestHeaders.Add("Authorization", $"Basic {auth}");

            var url =
                $"https://deloitteamedev.service-now.com/api/now/table/x_dgs_bck_entity?sysparm_query=" +
                "u_x_dgs_bck_document_number_onlySTARTSWITH" + Uri.EscapeDataString(documentNumber) +
                "%5E" + "OR" +
                "x_dgs_bck_nameSTARTSWITH" + Uri.EscapeDataString(entityName);

            var response = await client.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.NoContent)
                return NoContent();

            var content = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var data = JsonSerializer.Deserialize<BackgroundCheckExpirationResponseDto>(content, options);

            if (data?.Result == null || data.Result.Count == 0)
            {
                return NoContent(); // HTTP 204
            }

            var bckExpiration = data?.Result?.FirstOrDefault();

            return Ok(new
            {
                NormalExpirationDate = ParseDate(bckExpiration.NormalExpirationDate),
                AdditionalExpirationDate = ParseDate(bckExpiration.AdditionalExpirationDate),
                SanctionExpirationDate = ParseDate(bckExpiration.SanctionExpirationDate)
            });

        }

        private static DateTime? ParseDate(string value)
        {
            if(string.IsNullOrWhiteSpace(value)) 
                return null;

            return string.IsNullOrEmpty(value)
                ? (DateTime?)null
                : DateTime.ParseExact(
                value,
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture
                );
        }

    }
}
