using DataEntry.Presentation.MVC.Extensions;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class SystemProfileController : BaseController
    {

        public SystemProfileController(LoggedUserHelper loggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<SystemProfileController> logger) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {

        }

        // GET: SystemProfileController
        public async Task<IActionResult> Index()
        {
            var list = await _api.CallApiForUserAsync<List<SystemProfileViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/SystemProfile";
                options.HttpMethod = "GET";
            });


            return View(list);
        }

        // GET: SystemProfileController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SystemProfileController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SystemProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                var response = await _downstreamApiHelper.PostAsync("api/SystemProfile", model);
                if (response.IsSuccessStatusCode)
                {
                    this.SetSuccessMessage("Perfil de Sistema criado com sucesso!");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    this.SetErrorMessage($"Erro ao criar Perfil de Sistema: {response.StatusCode}");
                    return View(model);
                }


            }
            catch (Exception ex)
            {
                this.SetErrorMessage("Ocorreu um erro: " + ex.Message);
                return View(model);
            }
        }

        // GET: SystemProfileController/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // Buscar dados atuais do usuário via API pra preencher o formulário
            var user = await _api.CallApiForUserAsync<SystemProfileViewModel>("MyApi", options =>
            {
                options.RelativePath = $"api/SystemProfile/{id}";
                options.HttpMethod = "GET";
            });

            if (user == null)
                return NotFound();

            return View(user);
        }

        // POST: SystemProfileController/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, SystemProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _downstreamApiHelper.PutAsync($"api/SystemProfile/{id}", model);
                if (response.IsSuccessStatusCode)
                {
                    this.SetSuccessMessage("Perfil de Sistema atualizado com sucesso!");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    this.SetErrorMessage($"Erro ao atualizar Perfil de Sistema: {response.StatusCode}");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                this.SetErrorMessage("Ocorreu um erro: " + ex.Message);
                return View(model);
            }
        }

        // POST: SystemProfileController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _downstreamApiHelper.DeleteAsync($"api/SystemProfile/{id}");
                if (response.IsSuccessStatusCode)
                {
                    this.SetSuccessMessage("Perfil de Sistema excluído com sucesso!");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    this.SetErrorMessage($"Erro ao excluir Perfil de Sistema: {response.StatusCode}");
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

