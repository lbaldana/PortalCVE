using DataEntry.Presentation.MVC.Extensions;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class UserSystemProfileController : BaseController
    {

        public UserSystemProfileController(LoggedUserHelper LoggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<UserSystemProfileController> logger) : base(LoggedUserHelper, downstreamApiHelper, api, logger)
        {

        }


        // GET: UserSystemProfileController
        public async Task<IActionResult> Index()
        {
            var list = await _api.CallApiForUserAsync<List<UserSystemProfileViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/UserSystemProfile/UserSystemProfileGetAll";
                options.HttpMethod = "GET";
            });


            return View(list);
        }




        // GET: UserSystemProfileController/Create
        public async Task<ActionResult> Create()
        {
            var list = await _api.CallApiForUserAsync<List<SystemProfileViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/SystemProfile";
                options.HttpMethod = "GET";
            });


            ViewBag.SystemProfiles = list;
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int userId, int[] systemProfileIds)
        {
            if (userId <= 0)
            {
                ModelState.AddModelError("", "Usuário é obrigatório.");
                return View();
            }

            systemProfileIds ??= Array.Empty<int>();

            bool hasError = false;
            List<string> errors = new();

            try
            {
                // 1. Buscar perfis atuais do usuário (via API)
                var list = await _api.CallApiForUserAsync<List<UserSystemProfileViewModel>>("MyApi", options =>
                {
                    options.RelativePath = "api/UserSystemProfile/UserSystemProfileGetAll";
                    options.HttpMethod = "GET";
                });
                if (list != null)
                {
                    list = list.Where(w => w.UserId == userId).ToList();
                }

                var currentProfilesResponse = list;
                if (currentProfilesResponse == null)
                {
                    this.SetErrorMessage("Erro ao obter perfis atuais do usuário.");
                    return View();
                }
                var currentProfileIds = currentProfilesResponse.Select(s => s.SystemProfileId);

                // 2. Perfis a remover (que estão no banco, mas não foram enviados no form)
                var profilesToRemove = currentProfileIds.Except(systemProfileIds).ToList();

                // 3. Perfis a adicionar (que foram enviados, mas não estavam no banco)
                var profilesToAdd = systemProfileIds.Except(currentProfileIds).ToList();

                // 4. Remover os perfis não selecionados
                foreach (var profileId in profilesToRemove)
                {
                    var idToRemove = list.Where(w => w.SystemProfileId == profileId).FirstOrDefault().Id;
                    var removeResponse = await _downstreamApiHelper.DeleteAsync($"api/UserSystemProfile/{idToRemove}");
                    if (!removeResponse.IsSuccessStatusCode)
                    {
                        hasError = true;
                        errors.Add($"Erro ao remover associação do perfil {profileId}: {removeResponse.StatusCode}");
                    }
                }

                // 5. Adicionar os perfis selecionados novos
                foreach (var profileId in profilesToAdd)
                {
                    var model = new UserSystemProfileViewModel
                    {
                        UserId = userId,
                        SystemProfileId = profileId
                    };

                    var addResponse = await _downstreamApiHelper.PostAsync("api/UserSystemProfile", model);
                    if (!addResponse.IsSuccessStatusCode)
                    {
                        hasError = true;
                        errors.Add($"Erro ao adicionar associação do perfil {profileId}: {addResponse.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                errors.Add($"Erro geral: {ex.Message}");
            }

            if (hasError)
            {
                this.SetErrorMessage(string.Join("<br>", errors));
                return View();
            }

            this.SetSuccessMessage("Associações atualizadas com sucesso!");
            return RedirectToAction("Index");
        }




        [HttpGet]
        //[AllowAnonymous]
        public async Task<IActionResult> SearchUsers(string term)
        {
            if(string.IsNullOrWhiteSpace(term))
            {
                return BadRequest("Informe pelo menos um filtro para pesquisa.");
            }

            var list = await _api.CallApiForUserAsync<List<UserViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/User";
                options.HttpMethod = "GET";
            });

            var users = list.Where(w => w.Email.Contains(term,StringComparison.CurrentCultureIgnoreCase))
                .Select(u => new {
                    id = u.UserID,
                    email = u.Email
                });

            return Json(users);
        }


        [HttpGet]
        //[AllowAnonymous]
        public async Task<IActionResult> GetUserProfiles(int userId)
        {
            var list = await _api.CallApiForUserAsync<List<UserSystemProfileViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/UserSystemProfile/UserSystemProfileGetAll";
                options.HttpMethod = "GET";
            });


            var profileIds = list.Where(w => w.UserId == userId).Select(s => s.SystemProfileId);

            return Json(profileIds);
        }











        // POST: UserSystemProfileController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _downstreamApiHelper.DeleteAsync($"api/UserSystemProfile/{id}");
                if (response.IsSuccessStatusCode)
                {
                    this.SetSuccessMessage("Registro excluído com sucesso!");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    this.SetErrorMessage($"Erro ao excluir Registro: {response.StatusCode}");
                    return RedirectToAction(nameof(Delete), new { id });
                }
            }
            catch (Exception ex)
            {
                this.SetErrorMessage("Ocorreu um erro: " + ex.Message);
                return RedirectToAction(nameof(Delete), new { id });
            }
        }
    }
}
