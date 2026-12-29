using DataEntry.Presentation.MVC.Extensions;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;
using System.Text.Json;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class SystemProfilePermissionController : BaseController
    {

        public SystemProfilePermissionController(LoggedUserHelper LoggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<SystemProfilePermissionController> logger) : base(LoggedUserHelper, downstreamApiHelper, api, logger)
        {

        }


        [HttpGet]
        public async Task<IActionResult> GetPermissionsByProfile(int id)
        {
            var list = await _api.CallApiForUserAsync<List<SystemProfilePermissionViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/SystemProfilePermission/BySystemProfileId/{id}";
                options.HttpMethod = "GET";
            });

            return Json(list.Select(s => s.Permission.Id));
        }

        // GET: SystemProfilePermissionController
        public async Task<IActionResult> Index()
        {
            var list = await _api.CallApiForUserAsync<List<SystemProfilePermissionViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/SystemProfilePermission";
                options.HttpMethod = "GET";
            });


            return View(list);
        }

        private async Task<IActionResult> RemovePermissionList(List<SystemProfilePermissionViewModel> systemProfilePermissionList)
        {
            try
            {
                //var response = await _downstreamApiHelper.PostAsync("api/Client", model);
                var response = await _downstreamApiHelper.PostAsync("api/SystemProfilePermission/bulk-delete", systemProfilePermissionList);
                var content = await response.Content.ReadAsStringAsync();

                // Desserializa o conteúdo original da API para um objeto dinâmico
                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                // Cria um novo objeto que inclui "success" baseado no StatusCode
                var resultObj = new
                {
                    success = response.IsSuccessStatusCode, // true ou false
                    data = root, // inclui todo o conteúdo original da API dentro de "data"
                    statusCode = (int)response.StatusCode
                };

                // Serializa para JSON novamente
                var newContent = System.Text.Json.JsonSerializer.Serialize(resultObj);

                return new ContentResult
                {
                    Content = newContent,
                    ContentType = "application/json",
                    StatusCode = (int)response.StatusCode
                };

            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Erro interno.",
                    details = ex.Message
                });
            }
        }


        private async Task<IActionResult> AddPermissionList(List<SystemProfilePermissionViewModel> systemProfilePermissionList)
        {
            try
            {
                //var response = await _downstreamApiHelper.PostAsync("api/Client", model);
                var response = await _downstreamApiHelper.PostAsync("api/SystemProfilePermission/bulk-insert", systemProfilePermissionList);
                var content = await response.Content.ReadAsStringAsync();

                // Desserializa o conteúdo original da API para um objeto dinâmico
                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                // Cria um novo objeto que inclui "success" baseado no StatusCode
                var resultObj = new
                {
                    success = response.IsSuccessStatusCode, // true ou false
                    data = root, // inclui todo o conteúdo original da API dentro de "data"
                    statusCode = (int)response.StatusCode
                };

                // Serializa para JSON novamente
                var newContent = System.Text.Json.JsonSerializer.Serialize(resultObj);

                return new ContentResult
                {
                    Content = newContent,
                    ContentType = "application/json",
                    StatusCode = (int)response.StatusCode
                };

            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Erro interno.",
                    details = ex.Message
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePermissions(int SystemProfileId, List<int> SelectedPermissionIds)
        {
            // Validar perfil
            if (SystemProfileId <= 0)
            {
                return BadRequest("Perfil inválido.");
            }


            var systemProfilePermissionList = await _api.CallApiForUserAsync<List<SystemProfilePermissionViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/SystemProfilePermission";
                options.HttpMethod = "GET";
            });

            var existingPermissionList = await _api.CallApiForUserAsync<List<SystemProfilePermissionViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/SystemProfilePermission/BySystemProfileId/{SystemProfileId}";
                options.HttpMethod = "GET";
            });

            var existingPermissionIds = existingPermissionList.Select(s => s.Permission.Id);


            // Permissões a adicionar (estão nos selecionados, mas não no banco)
            var permissionsToAdd = SelectedPermissionIds
                .Where(id => !existingPermissionIds.Contains(id))
                .ToList();

            // Permissões a remover (estão no banco, mas não foram selecionadas)
            var permissionsToRemove = existingPermissionIds
                .Where(id => !SelectedPermissionIds.Contains(id))
                .ToList();

            // Remover do banco
            var toRemoveEntities = systemProfilePermissionList
                .Where(p => p.SystemProfileId == SystemProfileId && permissionsToRemove.Contains(p.PermissionId))
                .ToList();

            await RemovePermissionList(toRemoveEntities);
            //_context.SystemProfilePermissions.RemoveRange(toRemoveEntities);

            // Adicionar ao banco
            var toAddEntities = permissionsToAdd
                .Select(id => new SystemProfilePermissionViewModel
                {
                    SystemProfileId = SystemProfileId,
                    PermissionId = id
                }).ToList();

            await AddPermissionList(toAddEntities);

            //_context.SystemProfilePermissions.AddRange(toAddEntities);

            //_context.SaveChanges();

            return Ok(new { message = "Permissões atualizadas com sucesso." });
        }





        // GET: SystemProfilePermissionController/Create
        public async Task<ActionResult> Create()
        {
            var permissionList = await _api.CallApiForUserAsync<List<PermissionViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/Permission";
                options.HttpMethod = "GET";
            });

            var systemProfileList = await _api.CallApiForUserAsync<List<SystemProfileViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/SystemProfile";
                options.HttpMethod = "GET";
            });

            ViewBag.SystemProfiles = systemProfileList.ToList();
            ViewBag.Permissions = permissionList.ToList();

            return View();
        }

        // POST: SystemProfilePermissionController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SystemProfilePermissionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                var response = await _downstreamApiHelper.PostAsync("api/SystemProfilePermission", model);
                if (response.IsSuccessStatusCode)
                {
                    this.SetSuccessMessage("Registro criado com sucesso!");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    this.SetErrorMessage($"Erro ao criar Registro: {response.StatusCode}");
                    return View(model);
                }


            }
            catch (Exception ex)
            {
                this.SetErrorMessage("Ocorreu um erro: " + ex.Message);
                return View(model);
            }
        }






        // GET: SystemProfilePermissionController/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // Buscar dados atuais do Registro via API pra preencher o formulário
            var SystemProfilePermission = await _api.CallApiForUserAsync<SystemProfilePermissionViewModel>("MyApi", options =>
            {
                options.RelativePath = $"api/SystemProfilePermission/{id}";
                options.HttpMethod = "GET";
            });

            if (SystemProfilePermission == null)
                return NotFound();

            return View(SystemProfilePermission);
        }


        // POST: SystemProfilePermissionController/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, SystemProfilePermissionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _downstreamApiHelper.PutAsync($"api/SystemProfilePermission/{id}", model);
                if (response.IsSuccessStatusCode)
                {
                    this.SetSuccessMessage("Registro atualizado com sucesso!");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    this.SetErrorMessage($"Erro ao atualizar Registro: {response.StatusCode}");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                this.SetErrorMessage("Ocorreu um erro: " + ex.Message);
                return View(model);
            }
        }









        // POST: SystemProfilePermissionController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _downstreamApiHelper.DeleteAsync($"api/SystemProfilePermission/{id}");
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
