using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class BusinessGroupSAPController : BaseController
    {
        public BusinessGroupSAPController(LoggedUserHelper loggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<BusinessGroupSAPController> logger) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {


        }

        [HttpGet]
        public async Task<IActionResult> Search(int groupCode, string groupName)
        {

            var groups = await _api.CallApiForUserAsync<List<BusinessGroupSAPViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/BusinessGroupSAP/search?GroupCode={groupCode}&GroupName={groupName}";
                options.HttpMethod = "GET";
            });

            if (groups == null || !groups.Any())
            {
                return Json(new { erro = true, mensagem = "Grupo não encontrado" });
            }

            return Json(groups);
        }

        // POST: BusinessGroupSAP/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] BusinessGroupSAPViewModel model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Grupo))
            {
                return Json(new { erro = true, mensagem = "Os dados do grupo de negócios são obrigatórios." });
            }

            try
            {
                // Chama a API via DownstreamApiHelper
                var response = await _downstreamApiHelper.PostAsync("api/BusinessGroupSAP", model);

                if (response.IsSuccessStatusCode)
                {
                    // Se necessário, você pode desserializar o conteúdo retornado
                    var createdGroup = await response.Content.ReadFromJsonAsync<BusinessGroupSAPViewModel>();

                    return Json(new
                    {
                        sucesso = true,
                        mensagem = "Grupo de negócios criado com sucesso!",
                        grupo = createdGroup
                    });
                }
                else
                {
                    return Json(new
                    {
                        erro = true,
                        mensagem = $"Erro ao criar grupo de negócios: {response.StatusCode}"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar grupo de negócios.");
                return Json(new { erro = true, mensagem = "Ocorreu um erro ao criar o grupo de negócios." });
            }
        }


    }
}
