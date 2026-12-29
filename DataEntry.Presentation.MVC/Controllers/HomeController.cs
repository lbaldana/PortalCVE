using DataEntry.Identity.Domain.Entities;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;
using Microsoft.Identity.Web;
using System;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class HomeController : BaseController
    {

        public HomeController(LoggedUserHelper loggedUserHelper,DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<HomeController> logger): base(loggedUserHelper, downstreamApiHelper, api, logger)
        {
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToAction("Login", "Account");
            }
            else
            {

                var response = await _api.GetForUserAsync<ValidateUserViewModel>("MyApi", options =>
                {
                    options.RelativePath = "api/auth/validate";
                });


                if (response.Authenticated)
                {
                    var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
                    ViewBag.Claims = claims;

                    _loggedUserHelper.UserId = response.UserId;
                    _loggedUserHelper.Email = User.Identity?.Name ?? User.FindFirst(ClaimTypes.Email)?.Value ?? User.FindFirst("preferred_username")?.Value;
                    _loggedUserHelper.FrontendPermissionList = response.FrontendPermissionList;
                    _loggedUserHelper.MenuPermissionList = response.MenuPermissionList;
                    _loggedUserHelper.HasAcceptedLastPrivacyPolicy = response.HasAcceptedLastPrivacyPolicy;


                    if (response.HasAcceptedLastPrivacyPolicy == false)
                    {
                        return RedirectToAction("Privacy", "Home");
                    }
                    else if (response.ProfileId == 0)
                    {
                        return RedirectToAction("ChooseProfile", "Account");
                    }

                    return RedirectToAction("Index", "Inicio");

                }
            }

            return RedirectToAction("Login", "Account", new { error = "UserNotFound" });

        }

        [AllowAnonymous]
        public async Task<IActionResult> Privacy()
        {

            var response = await _api.GetForUserAsync<PrivacyPolicyViewModel>("MyApi", options =>
            {
                options.RelativePath = "api/PrivacyPolicy/last";
            });

            return View(response);
        }


        [HttpPost]
        [AllowAnonymous]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            var allowedCultures = new[] { "pt-BR", "en-US", "es-ES" };

            if (!string.IsNullOrEmpty(culture) && allowedCultures.Contains(culture))
            {
                // Cria o cookie com a cultura selecionada, validade de 1 ano
                Response.Cookies.Append(
                    CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                      new CookieOptions
                      {
                          Expires = DateTimeOffset.UtcNow.AddHours(24),
                          Secure = true, // Garante que o cookie só será enviado via HTTPS
                          HttpOnly = true, // Impede acesso via JavaScript
                          SameSite = SameSiteMode.Lax // Protege contra CSRF, mas permite navegação normal
                      }
                );
            }
            if (string.IsNullOrWhiteSpace(returnUrl))
            {
                return RedirectToAction("Index", "Home");
            }

            return LocalRedirect(returnUrl ?? "/");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [AllowAnonymous]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
