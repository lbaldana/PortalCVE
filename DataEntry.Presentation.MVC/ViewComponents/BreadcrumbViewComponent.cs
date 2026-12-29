using DataEntry.Presentation.MVC.DataAnottations;
using DataEntry.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using System.Reflection;
using System.Security.Policy;

namespace DataEntry.Presentation.MVC.ViewComponents
{
    public class BreadcrumbViewComponent : ViewComponent
    {

        private readonly IStringLocalizer<SharedResources> _localizer;

        public BreadcrumbViewComponent(IStringLocalizer<SharedResources> localizer)
        {
            _localizer = localizer;
        }


        public IViewComponentResult Invoke()
        {
            var breadcrumbs = new List<(string title, string url)>();

            var routeData = ViewContext.RouteData;
            var controllerName = routeData.Values["controller"]?.ToString();
            var actionName = routeData.Values["action"]?.ToString();

            var controllerType = Assembly.GetExecutingAssembly()
                .GetTypes()
                .FirstOrDefault(t => t.Name == $"{controllerName}Controller");

            if (controllerType != null)
            {
                // Controller-level attribute
                var controllerAttr = controllerType.GetCustomAttribute<BreadcrumbAttribute>();
                if (controllerAttr != null)
                {

                    var key = controllerAttr.Title.Replace(" ", "_");
                    var localized = _localizer[key];

                    var titulo = localized.ResourceNotFound ? controllerAttr.Title : localized.Value;

                    breadcrumbs.Add((titulo, Url.Action("Index", controllerName)));
                }

                // Action-level attribute
                var actionMethod = controllerType
                    .GetMethods()
                    .FirstOrDefault(m => m.Name == actionName);

                var actionAttr = actionMethod?.GetCustomAttribute<BreadcrumbAttribute>();
                if (actionAttr != null)
                {
                    var key = actionAttr.Title.Replace(" ", "_");
                    var localized = _localizer[key];

                    var titulo = localized.ResourceNotFound ? controllerAttr.Title : localized.Value;
                    breadcrumbs.Add((titulo, Url.Action(actionName, controllerName)));
                }
            }

            // 👇 Aqui é o segredo: se não houver breadcrumbs, retorna Empty
            if (!breadcrumbs.Any())
            {
                return Content(string.Empty);
            }

            return View(breadcrumbs);
        }
    }


}
