using DataEntry.Client.Domain.Enums;
using DataEntry.Identity.Domain.ValueObjects;
using DataEntry.Presentation.MVC.DataAnottations;
using DataEntry.Presentation.MVC.Extensions;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Identity.Abstractions;
using System.Reflection;

namespace DataEntry.Presentation.MVC.Controllers
{
    [Breadcrumb("Oportunidade")]
    public class OpportunityController : BaseController
    {
        public OpportunityController(LoggedUserHelper loggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<OpportunityController> logger) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {


        }


        [Breadcrumb("Dashboard_ciclo_de_vida_do_engagements")]
        [HttpGet]

        public async Task<IActionResult> Dashboard(string? manager, string? opportunityId)
        {

            bool isCentralCadastro = _loggedUserHelper.ProfileId == (int)UserProfileEnum.CentralCadastro;

            ViewBag.IsCentralCadastro = isCentralCadastro;

            string? email = null;

            if (!isCentralCadastro)
            {
                email = _loggedUserHelper.Email;
            }

            if (isCentralCadastro)
            {
                var managers = await LoadManagersListAsync();

                ViewBag.Managers = managers;
            }

            if (isCentralCadastro &&
                 string.IsNullOrWhiteSpace(manager) &&
                 string.IsNullOrWhiteSpace(opportunityId))
            {
                return View(new List<DashboardItemViewModel>());
            }

            var opportunityViewModelList = await _api.CallApiForUserAsync<IEnumerable<OpportunityDashboardViewModel>>("MyApi", options =>
            {
                options.RelativePath =
                    $"api/OpportunityDashboard/MyDashboard" +
                    $"?email={email}" +
                    $"&manager={manager}" +
                    $"&opportunityId={opportunityId}";
                options.HttpMethod = "GET";
            });

            var items = opportunityViewModelList.Select(vm => new DashboardItemViewModel
            {
                Columns = DashboardDictionaryBuilder.ToColumnsDictionary(vm)
            }
            ).ToList();

            if (items == null || items.Any() == false)
            {
                this.SetWarningMessage("Nenhum registro encontrado.");
            }

            ViewBag.SelectedManager = manager;
            ViewBag.SelectedOpportunityId = opportunityId;

            return View(items);

        }


        [Breadcrumb("Consultar Oportunidades")]
        [HttpGet]
        public async Task<IActionResult> Index(string? email)
        {
            TempData["email"] = email;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Index(OpportunitySearch model)
        {
            string email = "";

            try
            {
                email = TempData.Peek("email").ToString();
            }
            catch
            {
            }
            if (string.IsNullOrEmpty(email) == true)
            {
                email = _loggedUserHelper.Email;
            }

            var opportunityViewModelList = await _api.CallApiForUserAsync<IEnumerable<OpportunitySearchResultViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/Opportunity/Search?email={email}&documentType={model.DocumentType}&documentNumber={model.DocumentNumber}&clientName={model.EntityName}&OpportunityId={model.OpportunityId}&Engagement={model.Engagement}";
                options.HttpMethod = "GET";
            });

            model.OpportunityList = opportunityViewModelList;

            if (opportunityViewModelList == null || opportunityViewModelList.Any() == false)
            {
                this.SetWarningMessage("Nenhum registro encontrado.");
            }

            return View(model);
        }



        [HttpGet]
        public async Task<IActionResult> View(int opportunityId)
        {
            var opportunityViewModel = await _api.CallApiForUserAsync<OpportunityViewModel>("MyApi", options =>
            {
                options.RelativePath = $"api/Opportunity/GetByIdWithRelationship/{opportunityId}";
                options.HttpMethod = "GET";
            });

            
            return View(opportunityViewModel);
        }


        //[AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> SaveSRMid([FromBody] OpportunityDESCQuestionaryViewModel model)
        {
            var OpportunityDESCPayload = new
            {
                idOppDashboardIX = model.idOppDashboardIX,
                SrmId = model.SrmId
            };

            var response = await _downstreamApiHelper.PostAsync("api/OpportunityDashboard/SaveSRMid", OpportunityDESCPayload);
            var content = await response.Content.ReadAsStringAsync();

            return Content(content, "application/json");
        }

        /// <summary>
        /// Carrega uma lista de SelectListItem os gerentes das oportunidades
        /// </summary>
        /// <returns></returns>
        private async Task<IEnumerable<SelectListItem>> LoadManagersListAsync()
        {
            var partners =
                await _api.CallApiForUserAsync<List<ManagerViewModel>>(
                    "MyApi",
                    options =>
                    {
                        options.RelativePath = "api/OpportunityDashboard/GetAllManagers";
                        options.HttpMethod = "GET";
                    })
                ?? new List<ManagerViewModel>();

            return partners
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Name,
                    Text = x.Name
                });
        }
    }
}
