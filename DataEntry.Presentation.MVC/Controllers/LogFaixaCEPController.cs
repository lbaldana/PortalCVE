using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class LogFaixaCEPController : BaseController
    {
        public LogFaixaCEPController(LoggedUserHelper loggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<LogFaixaCEPController> logger) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {

        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddLog([FromBody] LogFaixaCEPViewModel model)
        {
            try
            {
                model.DataHora = DateTime.Now;

                // Chama a API via DownstreamApiHelper
                var response = await _downstreamApiHelper.PostAsync("api/LogFaixaCEP/AddLog", model);

                if (response.IsSuccessStatusCode)
                {
                    // Se necessário, você pode desserializar o conteúdo retornado
                    var createdLog = await response.Content.ReadFromJsonAsync<LogFaixaCEPViewModel>();

                    return Json(new
                    {
                        sucesso = true,
                        mensagem = "LogFaixaCEP criado com sucesso!",
                        grupo = createdLog
                    });
                }
                else
                {
                    return Json(new
                    {
                        erro = true,
                        mensagem = $"Erro ao criar LogFaixaCEP: {response.StatusCode}"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar LogFaixaCEP.");
                return Json(new { erro = true, mensagem = "Ocorreu um erro ao criar o LogFaixaCEP." });
            }
        }
    }
}
