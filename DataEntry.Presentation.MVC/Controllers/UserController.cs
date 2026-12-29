using DataEntry.Presentation.MVC.Extensions;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;
using System.Text.Json;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class UserController : BaseController
    {
      
        public UserController(LoggedUserHelper loggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<UserController> logger) : base(loggedUserHelper,downstreamApiHelper, api,logger)
        {
            
        }


        // GET: UserController
        public async Task<IActionResult> Index()
        {
            var list = await _api.CallApiForUserAsync<List<UserViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/User/Search/{Guid.NewGuid().ToString()}";
                options.HttpMethod = "GET";
            });

            
            return View(list);
        }






        // GET: UserController
        [HttpPost]
        public async Task<IActionResult> Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return BadRequest("Informe pelo menos um filtro para pesquisa.");
            }

            var list = await _api.CallApiForUserAsync<List<UserViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/User/Search/{q}";
                options.HttpMethod = "GET";
            });


            return View("Index",list);
        }







        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                var response = await _downstreamApiHelper.PostAsync("api/User", model);
                if (response.IsSuccessStatusCode)
                {

                    var payload = new
                    {
                        Controller = "UserController",
                        Action = "Create",
                        UserId = _loggedUserHelper.UserId,
                        LogEmail = _loggedUserHelper.Email,
                        Model = model
                    };
                    var json = JsonSerializer.Serialize(payload);
                    _logger.LogInformation("Payload: {Json}", json);

                    this.SetSuccessMessage("Usuário criado com sucesso!");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    this.SetErrorMessage($"Erro ao criar usuário: {response.StatusCode}");
                    return View(model);
                }

                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar usuário {@Model}", model);

                this.SetErrorMessage(
                "Não foi possível concluir a operação. Tente novamente mais tarde.");

                return View(model);
            }
        }






        // GET: UserController/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // Buscar dados atuais do usuário via API pra preencher o formulário
            var user = await _api.CallApiForUserAsync<UserViewModel>("MyApi", options =>
            {
                options.RelativePath = $"api/User/{id}";
                options.HttpMethod = "GET";
            });

            if (user == null)
                return NotFound();

            return View(user);
        }


        // POST: UserController/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _downstreamApiHelper.PutAsync($"api/User/{id}", model);
                if (response.IsSuccessStatusCode)
                {
                    this.SetSuccessMessage("Usuário atualizado com sucesso!");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    this.SetErrorMessage($"Erro ao atualizar usuário: {response.StatusCode}");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                this.SetErrorMessage("Ocorreu um erro: " + ex.Message);
                return View(model);
            }
        }







        

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _downstreamApiHelper.DeleteAsync($"api/User/{id}");
                if (response.IsSuccessStatusCode)
                {
                    this.SetSuccessMessage("Usuário excluído com sucesso!");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    this.SetErrorMessage($"Erro ao excluir usuário: {response.StatusCode}");
                    return RedirectToAction(nameof(Delete), new { id });
                }
            }
            catch (Exception ex)
            {
                this.SetErrorMessage("Ocorreu um erro: " + ex.Message);
                return RedirectToAction(nameof(Delete), new { id });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllByProfile(int systemProfileID)
        {
            if (systemProfileID <= 0)
            {
                return BadRequest("systemProfileID inválido.");
            }

            var list = await _api.CallApiForUserAsync<List<UserViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/User/GetAllByProfile/{systemProfileID}";
                options.HttpMethod = "GET";
            });

            if (list == null)
                return NotFound();

            return Json(list);
        }


    }
}
