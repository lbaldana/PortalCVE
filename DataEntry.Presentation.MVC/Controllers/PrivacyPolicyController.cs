using DataEntry.Presentation.MVC.Extensions;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Humanizer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class PrivacyPolicyController : BaseController
    {

        public PrivacyPolicyController(LoggedUserHelper LoggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<PrivacyPolicyController> logger) : base(LoggedUserHelper, downstreamApiHelper, api, logger)
        {

        }


        // GET: PrivacyPolicyController
        public async Task<IActionResult> Index()
        {
            var list = await _api.CallApiForUserAsync<List<PrivacyPolicyViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/PrivacyPolicy/all";
                options.HttpMethod = "GET";
            });


            return View(list);
        }










        // GET: PrivacyPolicyController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PrivacyPolicyController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PrivacyPolicyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                model.CreateUserId = _loggedUserHelper.UserId;
                model.CreatedDate = DateTime.Now;
                model.Active = true;

                var response = await _downstreamApiHelper.PostAsync("api/PrivacyPolicy", model);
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






        // GET: PrivacyPolicyController/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // Buscar dados atuais do Registro via API pra preencher o formulário
            var PrivacyPolicy = await _api.CallApiForUserAsync<PrivacyPolicyViewModel>("MyApi", options =>
            {
                options.RelativePath = $"api/PrivacyPolicy/{id}";
                options.HttpMethod = "GET";
            });

            if (PrivacyPolicy == null)
                return NotFound();

            return View(PrivacyPolicy);
        }


        // POST: PrivacyPolicyController/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, PrivacyPolicyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _downstreamApiHelper.PutAsync($"api/PrivacyPolicy/{id}", model);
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









        // POST: PrivacyPolicyController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _downstreamApiHelper.DeleteAsync($"api/PrivacyPolicy/{id}");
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
