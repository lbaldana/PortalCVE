using DataEntry.Presentation.MVC.Extensions;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;

namespace DataEntry.Presentation.MVC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionController : BaseController
    {

        public PermissionController(LoggedUserHelper LoggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<PermissionController> logger) : base(LoggedUserHelper, downstreamApiHelper, api, logger)
        {

        }

        // GET: PermissionController
        public async Task<IActionResult> Index()
        {
            var list = await _api.CallApiForUserAsync<List<PermissionViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/Permission";
                options.HttpMethod = "GET";
            });


            return View(list);
        }

        // GET: PermissionController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PermissionController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PermissionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                var response = await _downstreamApiHelper.PostAsync("api/Permission", model);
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

        // GET: PermissionController/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // Buscar dados atuais do Registro via API pra preencher o formulário
            var Permission = await _api.CallApiForUserAsync<PermissionViewModel>("MyApi", options =>
            {
                options.RelativePath = $"api/Permission/{id}";
                options.HttpMethod = "GET";
            });

            if (Permission == null)
                return NotFound();

            return View(Permission);
        }


        // POST: PermissionController/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, PermissionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _downstreamApiHelper.PutAsync($"api/Permission/{id}", model);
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

        // POST: PermissionController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _downstreamApiHelper.DeleteAsync($"api/Permission/{id}");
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
