using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.MVC.Controllers
{
    // Item de menu antigo (/HUB/Index): a tela do HUB é a FormularioSolicitacao
    public class HUBController : Controller
    {
        public IActionResult Index() => RedirectToAction("Index", "FormularioSolicitacao");
    }
}
