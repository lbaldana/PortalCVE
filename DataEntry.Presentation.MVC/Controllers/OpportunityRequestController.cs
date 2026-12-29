using DataEntry.Presentation.MVC.DataAnottations;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;
using System.Text.Json;

namespace DataEntry.Presentation.MVC.Controllers
{
    /// <summary>
    /// Formulário de criação de oportunidade (Dados para Oportunidade → Orçamento - PAF).
    /// As ações JSON repassam para a API (api/OpportunityRequest), que aplica todas as regras.
    /// Rotas usam query string porque o CustomAuthorizeFilter valida permissão pelo path.
    /// </summary>
    [Breadcrumb("Oportunidade")]
    public class OpportunityRequestController : BaseController
    {
        private const string ApiBase = "api/OpportunityRequest";
        private const long MaxAttachmentBytes = 10 * 1024 * 1024;

        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        public OpportunityRequestController(
            LoggedUserHelper loggedUserHelper,
            DownstreamApiHelper downstreamApiHelper,
            IDownstreamApi api,
            ILogger<OpportunityRequestController> logger) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {
        }

        #region Telas

        [Breadcrumb("Solicitações de oportunidade")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var response = await _downstreamApiHelper.GetAsync(ApiBase);
            if (!response.IsSuccessStatusCode) return new EmptyResult();

            var json = await response.Content.ReadAsStringAsync();
            var list = JsonSerializer.Deserialize<List<OpportunityRequestSummaryViewModel>>(json, JsonOptions) ?? new();
            return View(list);
        }

        /// <summary>Cria um rascunho e abre o formulário.</summary>
        [HttpGet]
        public async Task<IActionResult> New()
        {
            var response = await _downstreamApiHelper.PostAsync(ApiBase, new { });
            if (!response.IsSuccessStatusCode) return new EmptyResult();

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var id = doc.RootElement.GetProperty("request").GetProperty("opportunityRequestId").GetInt32();
            return RedirectToAction(nameof(Wizard), new { id });
        }

        [Breadcrumb("Dados para Oportunidade")]
        [HttpGet]
        public IActionResult Wizard(int id)
        {
            if (id <= 0) return NotFound();
            return View(new OpportunityRequestWizardViewModel { OpportunityRequestId = id });
        }

        #endregion

        #region Ações JSON (proxy para a API)

        [HttpGet]
        public async Task<IActionResult> Get(int id) =>
            await Proxy(_downstreamApiHelper.GetAsync($"{ApiBase}/{id}"));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveStep(int id, int step, bool advance, [FromBody] JsonElement payload) =>
            await Proxy(_downstreamApiHelper.PutAsync($"{ApiBase}/{id}/steps/{step}?advance={advance.ToString().ToLowerInvariant()}", payload));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LookupClient([FromBody] JsonElement payload) =>
            await Proxy(_downstreamApiHelper.PostAsync($"{ApiBase}/client-lookup", payload));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClientConfirmation(int id, [FromBody] JsonElement payload) =>
            await Proxy(_downstreamApiHelper.PostAsync($"{ApiBase}/{id}/client-confirmation", payload));

        [HttpGet]
        public async Task<IActionResult> People(string? term) =>
            await Proxy(_downstreamApiHelper.GetAsync($"{ApiBase}/people?term={Uri.EscapeDataString(term ?? string.Empty)}"));

        [HttpGet]
        public async Task<IActionResult> Lookups(string category, string? parentCode) =>
            await Proxy(_downstreamApiHelper.GetAsync(
                $"{ApiBase}/lookups/{Uri.EscapeDataString(category ?? string.Empty)}?parentCode={Uri.EscapeDataString(parentCode ?? string.Empty)}"));

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(12 * 1024 * 1024)]
        public async Task<IActionResult> UploadAttachment(int id, int type, IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return Json(new { success = false, message = "Selecione um arquivo." });
            if (file.Length > MaxAttachmentBytes)
                return Json(new { success = false, message = "O arquivo excede o limite de 10 MB." });

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var payload = new
            {
                fileName = Path.GetFileName(file.FileName),
                contentType = file.ContentType,
                base64Content = Convert.ToBase64String(ms.ToArray())
            };

            return await Proxy(_downstreamApiHelper.PostAsync($"{ApiBase}/{id}/attachments/{type}", payload));
        }

        [HttpGet]
        public async Task<IActionResult> DownloadAttachment(int id, int type)
        {
            var response = await _downstreamApiHelper.GetAsync($"{ApiBase}/{id}/attachments/{type}");
            if (!response.IsSuccessStatusCode) return new EmptyResult();

            var content = JsonSerializer.Deserialize<AttachmentContentViewModel>(await response.Content.ReadAsStringAsync(), JsonOptions);
            if (content == null || string.IsNullOrEmpty(content.Base64Content)) return NotFound();

            return File(Convert.FromBase64String(content.Base64Content), content.ContentType, content.FileName);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAttachment(int id, int type) =>
            await Proxy(_downstreamApiHelper.DeleteAsync($"{ApiBase}/{id}/attachments/{type}"));

        /// <summary>
        /// Em caso de erro o DownstreamApiHelper já escreveu status e corpo na resposta;
        /// em caso de sucesso, repassa o JSON da API.
        /// </summary>
        private static async Task<IActionResult> Proxy(Task<HttpResponseMessage> call)
        {
            var response = await call;
            if (!response.IsSuccessStatusCode) return new EmptyResult();

            var content = await response.Content.ReadAsStringAsync();
            return new ContentResult { Content = content, ContentType = "application/json", StatusCode = 200 };
        }

        #endregion
    }
}
