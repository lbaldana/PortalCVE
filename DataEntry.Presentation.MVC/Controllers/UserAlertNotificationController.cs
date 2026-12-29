using DataEntry.Presentation.MVC.Extensions;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Abstractions;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class UserAlertNotificationController : BaseController
    {

        public UserAlertNotificationController(LoggedUserHelper loggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<UserAlertNotificationController> logger) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {
            
        }

        // Action para retornar partial view com lista de notificações
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetNotifications()
        {
                var notifications = await _api.CallApiForUserAsync<List<UserAlertNotificationViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/UserAlertNotification/byuser";
                options.HttpMethod = "GET";
            });

            return PartialView("_NotificationsPartial", notifications);
        }

        // Action para marcar notificação como lida
        [HttpPost]
        public async Task<IActionResult> MarkAsRead([FromBody] int id)
        {
            await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = $"api/UserAlertNotification/markread/{id}";
                options.HttpMethod = "PUT";
            });

            return Ok();
        }



        // GET: UserAlertNotificationController
        public async Task<IActionResult> Index()
        {
            var list = await _api.CallApiForUserAsync<List<UserAlertNotificationViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/UserAlertNotification";
                options.HttpMethod = "GET";
            });


            return View(list);
        }










        // GET: UserAlertNotificationController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserAlertNotificationController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserAlertNotificationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                model.CreatedDate = DateTime.Now;
                model.UserSenderId = _loggedUserHelper.UserId;
                
                var response = await _downstreamApiHelper.PostAsync("api/UserAlertNotification", model);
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











        // POST: UserAlertNotificationController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _downstreamApiHelper.DeleteAsync($"api/UserAlertNotification/{id}");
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
