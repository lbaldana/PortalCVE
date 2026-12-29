using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class InicioController : BaseController
    {
        // Cartões do Início, na ordem da tela: módulo novo = um item aqui e os textos no SharedResources (PT, EN e ES)
        private static readonly ModuloInicio[] Modulos =
        {
            new("StartPageClientPortalTitle", "StartPageClientPortalText", "StartPageClientPortalButton", MenuPortal.UrlPortalClientes, "bi-building"),
            new("StartPageHubTitle", "StartPageHubText", "StartPageHubButton", MenuPortal.UrlSolicitacao, "bi-clipboard-check")
        };

        public InicioController(LoggedUserHelper loggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<InicioController> logger) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {
        }

        // Aberta a todo usuário autenticado com perfil escolhido e política aceita; cada módulo aparece só se o perfil acessa a tela de destino
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            if (_loggedUserHelper.ProfileId == 0 || !_loggedUserHelper.HasAcceptedLastPrivacyPolicy)
            {
                return RedirectToAction("Index", "Home");
            }

            var permissoes = _loggedUserHelper.FrontendPermissionList;

            return View(new InicioViewModel
            {
                Modulos = Modulos.Where(m => MenuPortal.PodeAbrir(permissoes, m.Url)).ToList()
            });
        }
    }
}
