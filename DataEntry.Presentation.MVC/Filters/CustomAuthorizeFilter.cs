using Azure;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Identity.Abstractions;
using Newtonsoft.Json;
using System.CodeDom;
using System.Text.Json;

namespace DataEntry.Presentation.MVC.Filters
{
    public class CustomAuthorizeFilter : IAsyncAuthorizationFilter
    {
        protected DownstreamApiHelper _downstreamApiHelper;
        protected LoggedUserHelper _loggedUserHelper;
        public CustomAuthorizeFilter(LoggedUserHelper loggedUserHelper, DownstreamApiHelper downstreamApiHelper)
        {
            _downstreamApiHelper = downstreamApiHelper;
            _loggedUserHelper = loggedUserHelper;
        }
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var httpContext = context.HttpContext;

            // Respeita [AllowAnonymous]
            var endpoint = httpContext.GetEndpoint();
            if (endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null)
            {
                return;
            }

            // Verifica se usuário está autenticado
            if (httpContext.User?.Identity == null || !httpContext.User.Identity.IsAuthenticated)
            {
                context.Result = new RedirectToActionResult("Login", "Account", new { error = "AccessDeniedUserNotLogged" });
                return;
            }

            var session = httpContext.Session;

            // Pega permissões da sessão (já carregadas em outro ponto, ex: login)
            var jsonPermissions = session.GetString("FrontendPermission");

            if (string.IsNullOrEmpty(jsonPermissions) || jsonPermissions.Length < 5)
            {
                // Se por algum motivo não tiver permissões na sessão, bloqueia o acesso
                context.Result = new ForbidResult();
                return;
            }

            var permissions = JsonConvert.DeserializeObject<List<PermissionViewModel>>(jsonPermissions);

            var method = httpContext.Request.Method;
            var path = httpContext.Request.Path.Value?.ToLower() ?? "";

            bool hasPermission = permissions.Any(p =>
                MatchPathWithTemplate(path, p.Url.ToLower())
            );

            if (!hasPermission)
            {

#if DEBUG
                var controller = context.RouteData.Values["controller"]?.ToString();
                var action = context.RouteData.Values["action"]?.ToString();
                var url = $"/{controller}/{action}";

                try
                {
                    var permissaoPayload = new
                    {
                        Type = "frontend",
                        Hey = "Page",
                        Url = url,
                        Description = "Adicionado automaticamente pelo Admin"
                    };

                    var response = await _downstreamApiHelper.PostAsync("api/Permission", permissaoPayload);
                    var content = await response.Content.ReadAsStringAsync();

                    // Desserializa o conteúdo original da API para um objeto dinâmico
                    var jsonDoc = JsonDocument.Parse(content);
                    var root = jsonDoc.RootElement;
                    int permissionId = root.GetProperty("id").GetInt32();
                    int profileId = _loggedUserHelper.ProfileId;

                    var systemProfilePermissionPayload = new
                    {
                        SystemProfileId = profileId,
                        PermissionId = permissionId
                    };
                    var response1 = await _downstreamApiHelper.PostAsync("api/SystemProfilePermission", systemProfilePermissionPayload);
                    //if (!response1.IsSuccessStatusCode)
                    //{
                    //    var responseContent = await response1.Content.ReadAsStringAsync();

                    //    // Tenta processar os erros da API
                    //    try
                    //    {
                    //        using var jsonDoc1 = JsonDocument.Parse(responseContent);
                    //        var root1 = jsonDoc1.RootElement;

                    //        if (root1.TryGetProperty("errors", out var errors))
                    //        {
                    //            foreach (var property in errors.EnumerateObject())
                    //            {
                    //                var fieldName = property.Name;
                    //                var messages = property.Value.EnumerateArray().Select(e => e.GetString());

                    //                Console.WriteLine($"Erro no campo '{fieldName}':");

                    //                foreach (var msg in messages)
                    //                {
                    //                    Console.WriteLine($"  - {msg}");
                    //                }
                    //            }
                    //        }
                    //        else
                    //        {
                    //            Console.WriteLine("Erro desconhecido: " + responseContent);
                    //        }
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        Console.WriteLine("Erro ao processar resposta de erro: " + ex.Message);
                    //        Console.WriteLine("Resposta bruta: " + responseContent);
                    //    }
                    //}




                    //var respostaPermissao = await httpClient.PostAsJsonAsync("https://sua-api.com/api/permissoes", permissaoPayload);
                    //respostaPermissao.EnsureSuccessStatusCode();

                    //// 2️⃣ Chama API para associar permissão ao perfil
                    //var perfilPayload = new
                    //{
                    //    PerfilId = 1, // ou pegue dinamicamente
                    //    Rota = url
                    //};

                    //var respostaPerfil = await httpClient.PostAsJsonAsync("https://sua-api.com/api/perfis/adicionar-permissao", perfilPayload);
                    //respostaPerfil.EnsureSuccessStatusCode();
                }
                catch (Exception ex)
                {
                    // 🔧 Em debug, mostre erro (ou logue)
                    Console.WriteLine("Erro ao registrar permissão automática: " + ex.Message);
                }
#endif
                context.Result = new ForbidResult();
                return;
            }
            
        }

        private bool MatchPathWithTemplate(string path, string template)
        {
            var pathSegments = path.Trim('/').Split('/');
            var templateSegments = template.Trim('/').Split('/');

            if (pathSegments.Length != templateSegments.Length)
                return false;

            for (int i = 0; i < templateSegments.Length; i++)
            {
                var templateSegment = templateSegments[i];
                var pathSegment = pathSegments[i];

                if (templateSegment.StartsWith("{") && templateSegment.EndsWith("}") && int.TryParse(pathSegment, out _))
                {
                    continue;
                }
                else
                {
                    if (!string.Equals(pathSegment, templateSegment, StringComparison.OrdinalIgnoreCase))
                        return false;
                }


                
            }

            return true;
        }
    }
}
