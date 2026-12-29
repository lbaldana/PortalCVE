using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class ReportController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
