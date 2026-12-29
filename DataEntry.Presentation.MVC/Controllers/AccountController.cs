using DataEntry.Identity.Domain.Entities;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;
using System.Text.Json;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class AccountController : BaseController
    {
        public AccountController(LoggedUserHelper loggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<AccountController> logger) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {
            
        }

        [AllowAnonymous]
        public IActionResult Login()
        {

            return View();
        }
        
        [AllowAnonymous]
        public IActionResult SignIn()
        {
            return Challenge(new AuthenticationProperties
            {
                RedirectUri = "/"
            }, OpenIdConnectDefaults.AuthenticationScheme);
        }


        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            // 1. Limpa a sessão
            HttpContext.Session.Clear();

            // 2. Remove cookies de autenticação
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // 3. (Opcional) Limpar cookies adicionais, como MFA ou customizados
            Response.Cookies.Delete(".AspNetCore.Cookies"); // cookie padrão de auth

            // 4. Redireciona para a tela de login
            return RedirectToAction("Login", "Account");
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AcceptPrivacyPolicy(int privacyPolicyId)
        {
            await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = $"api/UserPrivacyPolicyAccept?privacyPolicyId={privacyPolicyId}";
                options.HttpMethod = "POST";
            });

            return RedirectToAction("Index", "Inicio");
        }

        [HttpGet]
        public async Task<IActionResult> ChooseProfile()
        {
            var httpResponse = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = "api/UserSystemProfile/UserSystemProfileByUser";
                options.HttpMethod = "GET";
            });

            if (!httpResponse.IsSuccessStatusCode)
            {
                // Lide com erro
            }

            var json = await httpResponse.Content.ReadAsStringAsync();
            var systemProfiles = new List<SystemProfileViewModel>();

            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                // Iterando sobre cada item da lista
                foreach (var item in doc.RootElement.EnumerateArray())
                {
                    // Acessando a parte do 'systemProfile' de cada item
                    var systemProfile = item.GetProperty("systemProfile");

                    // Criando e populando o SystemProfileViewModel
                    var systemProfileViewModel = new SystemProfileViewModel
                    {
                        Id = systemProfile.GetProperty("id").GetInt32(),
                        Name = systemProfile.GetProperty("name").GetString()
                    };

                    // Adicionando o model à lista
                    systemProfiles.Add(systemProfileViewModel);
                }
            }

            //var model = JsonSerializer.Deserialize<UserSystemProfileViewModel>(json, new JsonSerializerOptions
            //{
            //    PropertyNameCaseInsensitive = true,  // Ignora diferenças de maiúsculas/minúsculas
            //    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull // Ignora propriedades desconhecidas
            //});


            if (systemProfiles != null && systemProfiles.Count() == 1)
            {
                return ChooseProfile(systemProfiles.FirstOrDefault().Id, systemProfiles.FirstOrDefault().Name);
            }

            return View(systemProfiles); // Passando o modelo para a view
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChooseProfile(int systemProfileId, string systemProfileName)
        {

            _loggedUserHelper.ProfileId = systemProfileId;
            _loggedUserHelper.ProfileName = systemProfileName;
            // Lógica para processar o perfil selecionado
            _logger.LogInformation("Perfil selecionado: {ProfileId}", systemProfileId);

            // Aqui você pode associar o perfil ao usuário ou fazer outra lógica necessária

            // Redirecionar o usuário para outra página após a seleção
            return RedirectToAction("Index", "Home");
        }




        [AllowAnonymous]
        public IActionResult NotAuthenticated()
        {
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> AccessDenied(string? ReturnUrl)
        {
            // 1. Limpa a sessão
            HttpContext.Session.Clear();

            // 2. Remove cookies de autenticação
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // 3. (Opcional) Limpar cookies adicionais, como MFA ou customizados
            Response.Cookies.Delete(".AspNetCore.Cookies"); // cookie padrão de auth

            return RedirectToAction("Login", "Account", new { error = "AccessDenied", returnUrl  = ReturnUrl } );
        }
    }
}
