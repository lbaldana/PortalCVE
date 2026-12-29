using DataEntry.Client.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Net.Mime;
using System.Text.Json;

namespace DataEntry.Presentation.Controllers.ExternalInfoProvider
{
    public class CNPJInfoScrapController : ControllerBase
    {
          
        private readonly ICNPJInfoService _service;

        public CNPJInfoScrapController(ICNPJInfoService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }


        public string ExtractFieldFromJson(string rawJson, string field)
        {
            if (string.IsNullOrWhiteSpace(rawJson))
                return "";

            try
            {
                using var doc = JsonDocument.Parse(rawJson);
                var root = doc.RootElement;

                if (!root.TryGetProperty(field, out var situacaoProp) ||
                    situacaoProp.ValueKind != JsonValueKind.String)
                {
                    return "";
                }

                var text = (situacaoProp.GetString() ?? string.Empty).Trim();

                return text;
            }
            catch
            {
                return "";
            }
        }

        // No Program.cs changes: local HttpClient per request
        private static string NormalizeCnpj(string cnpj) =>
            new string(cnpj.Where(char.IsDigit).ToArray());

        //[HttpGet("CNPJInfoScrap/{cnpj}")]
        //public async Task<IActionResult> GetCnpjAsync([FromRoute] string cnpj, CancellationToken ct)
        //{
        //    var normalized = NormalizeCnpj(cnpj);

        //    if (string.IsNullOrWhiteSpace(normalized) || normalized.Length != 14)
        //        return BadRequest(new { error = "CNPJ inválido. Deve conter exatamente 14 dígitos." });

        //    var cnpjUrl = $"https://minhareceita.org/{normalized}";
        //    var updatedUrl = "https://minhareceita.org/updated";

        //    using var http = new HttpClient
        //    {
        //        Timeout = TimeSpan.FromSeconds(10)
        //    };

        //    // Common headers
        //    var req = new HttpRequestMessage(HttpMethod.Get, cnpjUrl);
        //    req.Headers.Accept.Clear();
        //    req.Headers.Accept.ParseAdd("application/json");

        //    HttpResponseMessage resp;
        //    try
        //    {
        //        resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        //    }
        //    catch (TaskCanceledException)
        //    {
        //        // Timeout or cancellation
        //        return StatusCode(504, new { error = "Timeout ao consultar o provedor." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(502, new { error = "Falha ao consultar o provedor.", detail = ex.Message });
        //    }

        //    if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
        //        return NotFound(new { error = "CNPJ não encontrado no provedor." });

        //    if (!resp.IsSuccessStatusCode)
        //        return StatusCode((int)resp.StatusCode, new { error = "Erro no provedor.", status = (int)resp.StatusCode });

        //    var rawJson = await resp.Content.ReadAsStringAsync(ct);

        //    // Fetch update date from /updated endpoint
        //    DateTime lastUpdate;
        //    try
        //    {
        //        using var updatedReq = new HttpRequestMessage(HttpMethod.Get, updatedUrl);
        //        updatedReq.Headers.Accept.Clear();
        //        updatedReq.Headers.Accept.ParseAdd("application/json");

        //        using var updatedResp = await http.SendAsync(updatedReq, HttpCompletionOption.ResponseHeadersRead, ct);
        //        if (!updatedResp.IsSuccessStatusCode)
        //        {
        //            // Fallback if provider error
        //            lastUpdate = DateTime.Now;
        //        }
        //        else
        //        {
        //            var updatedJson = await updatedResp.Content.ReadAsStringAsync(ct);

        //            // Parse {"message":"2025-11-09"}
        //            using var doc = JsonDocument.Parse(updatedJson);
        //            if (doc.RootElement.TryGetProperty("message", out var messageProp) &&
        //                messageProp.ValueKind == JsonValueKind.String)
        //            {
        //                var dateText = messageProp.GetString();
        //                // Expecting ISO date (yyyy-MM-dd)
        //                if (!DateTime.TryParseExact(
        //                        dateText,
        //                        "yyyy-MM-dd",
        //                        CultureInfo.InvariantCulture,
        //                        DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
        //                        out lastUpdate))
        //                {
        //                    // If format changes, try broader parsing
        //                    if (!DateTime.TryParse(dateText, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out lastUpdate))
        //                    {
        //                        lastUpdate = DateTime.Now;
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                lastUpdate = DateTime.Now;
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        // Network/parse errors: fallback
        //        lastUpdate = DateTime.Now;
        //    }

        //    //TODO: Precisa de processo para jogar todos os CNPJS na tabela de CNPJInfo ( porem excluindo os que foram atualizado recentemente ) (SQL)
        //    //TODO: Precisa de um processo que vai rodar essa api, fazendo em lote de tempos em tempos para nao consumir os recursos da minha receita e também daqui. (TASK)
        //    //TODO: vai adicionar do jeito que está, ou atualizar quem tem um request vamos dizer assim.

        //    var cnpjListFound = await _service.GetListAsync(c => c.CNPJ == normalized && String.IsNullOrEmpty(c.JsonValue) == true);

        //    if (cnpjListFound != null && cnpjListFound.Any())
        //    {
        //        var cnpjFound = cnpjListFound.Last();
        //        cnpjFound.JsonValue = rawJson;
        //        cnpjFound.ProviderLastUpdate = lastUpdate;
        //        cnpjFound.Situation = ExtractFieldFromJson(rawJson, "descricao_situacao_cadastral");
        //        cnpjFound.LastUpdate = DateTime.Now;
        //        cnpjFound.ScrapStatus = "Processed";

        //        await _service.UpdateAsync(cnpjFound);
        //    }
        //    else
        //    {
        //        // Persist with the update date from /updated
        //        await _service.AddAsync(new DataEntry.Client.Application.DTOs.CNPJInfoDto
        //        {
        //            CNPJ = normalized,
        //            JsonValue = rawJson,
        //            ProviderLastUpdate = lastUpdate,
        //            Situation = ExtractFieldFromJson(rawJson, "descricao_situacao_cadastral"),
        //            LastUpdate = DateTime.Now,
        //            ScrapStatus = "Processed"
        //        });

        //    }
        //    // Return the JSON exactly as received
        //    return Content(rawJson, MediaTypeNames.Application.Json);
        //}


        [Authorize]
        [HttpGet("CNPJInfoScrapProviderLastUpdate")]
        public async Task<IActionResult> GetProviderLastUpdateAsync(CancellationToken ct)
        {
            return Ok(new { lastUpdate = await GetProviderLastUpdateInternal(ct) });
        }



        [HttpGet("CNPJInfoScrap/{cnpj}")]
        public async Task<IActionResult> GetCnpjAsync([FromRoute] string cnpj, CancellationToken ct)
        {
            var normalized = NormalizeCnpj(cnpj);

            if (string.IsNullOrWhiteSpace(normalized) || normalized.Length != 14)
                return BadRequest(new { error = "CNPJ inválido. Deve conter exatamente 14 dígitos." });

            var cnpjUrl = $"https://minhareceita.org/{normalized}";

            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };

            var req = new HttpRequestMessage(HttpMethod.Get, cnpjUrl);
            req.Headers.Accept.Clear();
            req.Headers.Accept.ParseAdd("application/json");

            HttpResponseMessage resp;
            try
            {
                resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, new { error = "Timeout ao consultar o provedor." });
            }
            catch (Exception ex)
            {
                return StatusCode(502, new { error = "Falha ao consultar o provedor.", detail = ex.Message });
            }

            if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
                return NotFound(new { error = "CNPJ não encontrado no provedor." });

            if (!resp.IsSuccessStatusCode)
                return StatusCode((int)resp.StatusCode, new { error = "Erro no provedor.", status = (int)resp.StatusCode });

            var rawJson = await resp.Content.ReadAsStringAsync(ct);

            // ✅ Chama o método separado para obter a data
            var lastUpdate = await GetProviderLastUpdateInternal(ct);

            var cnpjListFound = await _service.GetListAsync(c => c.CNPJ == normalized && String.IsNullOrEmpty(c.JsonValue));

            if (cnpjListFound != null && cnpjListFound.Any())
            {
                var cnpjFound = cnpjListFound.Last();
                cnpjFound.JsonValue = rawJson;
                cnpjFound.ProviderLastUpdate = lastUpdate;
                cnpjFound.Situation = ExtractFieldFromJson(rawJson, "descricao_situacao_cadastral");
                cnpjFound.LastUpdate = DateTime.Now;
                cnpjFound.ScrapStatus = "Processed";

                await _service.UpdateAsync(cnpjFound);
            }
            else
            {
                await _service.AddAsync(new DataEntry.Client.Application.DTOs.CNPJInfoDto
                {
                    CNPJ = normalized,
                    JsonValue = rawJson,
                    ProviderLastUpdate = lastUpdate,
                    Situation = ExtractFieldFromJson(rawJson, "descricao_situacao_cadastral"),
                    LastUpdate = DateTime.Now,
                    ScrapStatus = "Processed"
                });
            }

            return Content(rawJson, MediaTypeNames.Application.Json);
        }

        // 🔹 Método interno para reutilizar lógica
        private async Task<DateTime> GetProviderLastUpdateInternal(CancellationToken ct)
        {
            var updatedUrl = "https://minhareceita.org/updated";
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };

            try
            {
                using var updatedReq = new HttpRequestMessage(HttpMethod.Get, updatedUrl);
                updatedReq.Headers.Accept.Clear();
                updatedReq.Headers.Accept.ParseAdd("application/json");

                using var updatedResp = await http.SendAsync(updatedReq, HttpCompletionOption.ResponseHeadersRead, ct);
                if (!updatedResp.IsSuccessStatusCode)
                    return new DateTime(2000, 1, 1);

                var updatedJson = await updatedResp.Content.ReadAsStringAsync(ct);
                using var doc = JsonDocument.Parse(updatedJson);
                if (doc.RootElement.TryGetProperty("message", out var messageProp) &&
                    messageProp.ValueKind == JsonValueKind.String)
                {
                    if (DateTime.TryParse(messageProp.GetString(), out var parsed))
                        return parsed;
                }
            }
            catch { }

            return new DateTime(2000, 1, 1);
        }



    }
}
