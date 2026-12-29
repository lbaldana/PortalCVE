using Azure.Core;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Presentation.MVC.DataAnottations;
using DataEntry.Presentation.MVC.Enums;
using DataEntry.Presentation.MVC.Extensions;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using DataEntry.Shared.Common.Extensions;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Identity.Abstractions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System.Configuration;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;
using static DataEntry.Presentation.MVC.Controllers.MockupController;

namespace DataEntry.Presentation.MVC.Controllers
{
    [Breadcrumb("Cliente")]
    public class ClientController : BaseController
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public ClientController(LoggedUserHelper loggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<ClientController> logger, 
                                                    IWebHostEnvironment env, IConfiguration configuration) : base(loggedUserHelper, downstreamApiHelper, api, logger)
        {
            _env = env;
            _configuration = configuration;
        }

        public async Task<ActionResult<ClientWorkflowResultViewModel>> SubmitClientCreation(ClientViewModel client)
        {
            ModelState.Remove("Description");
            ModelState.Remove("EntityDesignation");
            ModelState.Remove("ExecutiveOwner");
            ModelState.Remove("RegistrationCenterUserID");
            ModelState.Remove("RegistrationCenterUserName");
            ModelState.Remove("RegistrationCenterUserEmail");
            ModelState.Remove("ExecutiveUserID");
            ModelState.Remove("ExecutiveName");
            ModelState.Remove("ExecutiveEmail");
            ModelState.Remove("ExecutiveArea");
            ModelState.Remove("BCKs");
            ModelState.Remove("BCK.BCKID_SN");
            ModelState.Remove("BCK.LastUpdate");
            ModelState.Remove("BCK.BCKCreation_SN");
            ModelState.Remove("BCK.BCKFinalization_SN");
            ModelState.Remove("BCK.Business");
            ModelState.Remove("StatusID");


            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return Json(new
                {
                    success = false,
                    message = "Erro de validação.",
                    errors = errors
                });
            }

            try
            {
                var response = await _downstreamApiHelper.PostAsync("api/ClientIntegration/submit-creation", client);
                var content = await response.Content.ReadAsStringAsync();

                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                var resultObj = new
                {
                    success = response.IsSuccessStatusCode,
                    data = root, 
                    statusCode = (int)response.StatusCode
                };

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



        public async Task<ActionResult<ClientWorkflowResultViewModel>> SubmitClientBCKCreation(ClientViewModel client)
        {
            ModelState.Remove("Description");
            ModelState.Remove("EntityDesignation");
            ModelState.Remove("ExecutiveOwner");
            ModelState.Remove("RegistrationCenterUserID");
            ModelState.Remove("RegistrationCenterUserName");
            ModelState.Remove("RegistrationCenterUserEmail");
            ModelState.Remove("ExecutiveUserID");
            ModelState.Remove("ExecutiveName");
            ModelState.Remove("ExecutiveEmail");
            ModelState.Remove("ExecutiveArea");
            ModelState.Remove("BCKs");
            ModelState.Remove("BCK.BCKID_SN");
            ModelState.Remove("BCK.LastUpdate");
            ModelState.Remove("BCK.BCKCreation_SN");
            ModelState.Remove("BCK.BCKFinalization_SN");
            ModelState.Remove("BCK.Business");
            ModelState.Remove("StatusID");


            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return Json(new
                {
                    success = false,
                    message = "Erro de validação.",
                    errors = errors
                });
            }

            try
            {
                var response = await _downstreamApiHelper.PostAsync("api/ClientIntegration/submit-creation-bck", client);
                var content = await response.Content.ReadAsStringAsync();

                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                var resultObj = new
                {
                    success = response.IsSuccessStatusCode,
                    data = root,
                    statusCode = (int)response.StatusCode
                };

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

        /// <summary>
        /// Retorna o responsável da Central de Cadastro pelo Cliente
        /// </summary>
        /// <param name="clientId">Id do cliente</param>
        /// <returns>DTO com informações do pessoal responsável e usuário</returns>
        public async Task<IntegrationControlViewModel> GetIntegrationControlWithError(int clientId)
        {
            var crp = await _api.CallApiForUserAsync<IntegrationControlViewModel>("MyApi", options =>
            {
                options.RelativePath = $"/api/IntegrationControl/GetLastByClientId/{clientId}/5";
                options.HttpMethod = "GET";
            });

            return crp ?? new IntegrationControlViewModel();
        }

        [Breadcrumb("Gerenciar Contas")]
        public async Task<IActionResult> Manage()
        {
            ViewBag.ClientStatusList = await LoadStatusListAsync();
            ViewBag.DocumentTypeList = await LoadDocumentTypeListAsync();
 
            var list = await _api.CallApiForUserAsync<List<ClientManageViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/client/GetClientManageList";
                if (_loggedUserHelper.ProfileId == UserProfileEnum.Executivo.GetHashCode())
                {
                    options.RelativePath += $"?executiveUserEmail={_loggedUserHelper.Email}";
                }
                options.HttpMethod = "GET";
            });

            // 🔹 ViewModel da modal BCK
            var bckFinalizeVm = new BCKFinalizeViewModel();
            bckFinalizeVm = await PopulateBCKFinalizeDropdownLists(bckFinalizeVm);

            // 🔹 Envia para a Partial
            ViewBag.BCKFinalizeViewModel = bckFinalizeVm;


            //if (_loggedUserHelper.ProfileId == UserProfileEnum.Administrador.GetHashCode())
            //{
            //    return View("ManageAdmin",list);
            //}
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Validate(string TaxId, int documentTypeId)
        {
            if (String.IsNullOrEmpty(TaxId))
            {
                return NotFound();
            }

            if (documentTypeId <= 0)
            {
                return NotFound();
            }

            string message = "";
            bool clientExists = false;
            List<ClientViewModel> clientsDraft = new();

            var httpResponse = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = $"api/client/validate-document?TaxID={TaxId}&documentTypeId={documentTypeId}";
                options.HttpMethod = "GET";
            });

            var json = await httpResponse.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            clientExists = root.GetProperty("exists").GetBoolean();

            if (clientExists)
            {
                message = root.GetProperty("message").GetString();

                var foundClients = DeserializeProperty<List<ClientViewModel>>(root, "foundClients");
                clientsDraft = foundClients?.Where(w => w.StatusID < ClientStatusEnum.Descartado.GetHashCode()).ToList() ?? new List<ClientViewModel>();
            }
            else
            {
                var list = await _api.CallApiForUserAsync<List<ClientViewModel>>("MyApi", options =>
                {
                    options.RelativePath = $"api/client/all-draft?TaxID={TaxId}";
                    options.HttpMethod = "GET";
                });

                if (list?.Any() == true)
                {
                    clientExists = true;
                    clientsDraft = list.Where(w => w.StatusID < 8).ToList();
                }
            }

            return Json(new
            {
                success = true,
                clientExists,
                clientsDraft = clientsDraft.LastOrDefault()?.ClientID,
                message
            });
        }




        [Breadcrumb("Edição de novo cliente")]
        public async Task<IActionResult> Edit(int clientId)
        {
            if (clientId <= 0)
            {
                return NotFound();
            }

            var json = await AllStepsData(clientId);
            var originalObj = JObject.Parse(json);

            var basicData = originalObj["basicData"] as JObject;
            var mergeTargets = new[] { "addressData", "backgroundCheckData" };

            foreach (var key in mergeTargets)
            {
                var data = originalObj[key] as JObject;
                if (data != null)
                {
                    basicData.Merge(data, new JsonMergeSettings
                    {
                        MergeArrayHandling = MergeArrayHandling.Union
                    });
                }
            }

            basicData["responsiblePersonnel"] = originalObj["responsiblePersonnelData"];
            var combinedJson = basicData.ToString();

            // Configuração de deserialização
            var settings = new JsonSerializerSettings
            {
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore,
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                }
            };

            var viewModel = JsonConvert.DeserializeObject<ClientViewModel>(combinedJson, settings);

            if (viewModel.ParentEntityID is > 0)
            {
                var parentEntity = await GetClientDataInfo(viewModel.ParentEntityID.Value);
                if (parentEntity != null)
                {
                    viewModel.ParentEntityName = $"{parentEntity.TaxID} - {parentEntity.EntityName}";
                    viewModel.IsGlobalController ??= false;
                }
                else
                {
                    viewModel.IsGlobalController ??= true;
                }
            }
            else
            {
                viewModel.IsGlobalController ??= true;
            }

            await PopulateDropdownLists(viewModel);

            ViewBag.IsOwner = true;
            if (_loggedUserHelper.ProfileId == UserProfileEnum.Executivo.GetHashCode() && !viewModel.ResponsiblePersonnel.Any(w => w.UserID == _loggedUserHelper.UserId))
            {
                ViewBag.IsOwner = false;
                TempData["ErrorMessage"] = "O cadastro desse cliente pertence a outro executivo.";
            }


            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            ViewBag.executiveList = DeserializeProperty<List<BCKPersonViewModel>>(root, "executivesData");
            ViewBag.responsiblePersonnelList = DeserializeProperty<List<ClientResponsiblePersonnelWithUserViewModel>>(root, "responsiblePersonnelData");
            ViewBag.LCSPUserName = "";
            ViewBag.LCSPUserEmail = "";
            viewModel.ClientManagements = DeserializeProperty<List<ClientManagementViewModel>>(root, "clientManagementData");

            if (viewModel.ClientManagements?.Any() == true)
            {
                if (viewModel.isFix == true)
                {
                    var fixReview = viewModel.ClientManagements
                       .FirstOrDefault(w => w.ActiveStatus && w.AcceptStatus == null);

                    TempData["SuccessMessage"] = $"Esse cliente foi solicitado AJUSTE pelo usuário {fixReview.UserEmail}. Ajuste solicitado: '{fixReview.Comment}'";
                }
                else
                {
                    var pendingReview = viewModel.ClientManagements
                        .FirstOrDefault(w => w.ActiveStatus && w.AcceptStatus == null);

                    var rejectReview = viewModel.ClientManagements
                        .FirstOrDefault(w => w.ActiveStatus && w.AcceptStatus == false);

                    if (pendingReview != null)
                    {
                        TempData["SuccessMessage"] = $"Esse cliente está EM REVISÃO pelo usuário {pendingReview.UserEmail}. Comentário adicionado pelo usuário: '{pendingReview.Comment}'";
                    }

                    if (rejectReview != null)
                    {
                        TempData["ErrorMessage"] = $"Esse cliente foi REPROVADO pela Central de Cadastro.{Environment.NewLine}" +
                                                    $"Comentário adicionado pelo usuário: '{rejectReview.Comment}'";
                    }
                }
            }

            var lcsp = viewModel.ResponsiblePersonnel?.FirstOrDefault(w => w.ResponsibilityTypeID == ResponsibleTypeEnum.LCSP.GetHashCode());
            if (lcsp != null)
            {
                var user = await _api.CallApiForUserAsync<UserViewModel>("MyApi", options =>
                {
                    options.RelativePath = $"/api/User/{lcsp.UserID}";
                    options.HttpMethod = "GET";
                });

                ViewBag.LCSPUserName = user.Name;
                ViewBag.LCSPUserEmail = user.Email;
            }

            var executive = viewModel.ResponsiblePersonnel?.FirstOrDefault(w => w.ResponsibilityTypeID == ResponsibleTypeEnum.Executive.GetHashCode());
            if (executive != null)
            {
                var executiveUser = await _api.CallApiForUserAsync<UserViewModel>("MyApi", options =>
                {
                    options.RelativePath = $"/api/User/{executive.UserID}";
                    options.HttpMethod = "GET";
                });

                ViewBag.ExecutiveUserName = executiveUser.Name;
                ViewBag.ExecutiveUserEmail = executiveUser.Email;
            }

            var registrationCentral = viewModel.ResponsiblePersonnel?.FirstOrDefault(w => w.ResponsibilityTypeID == ResponsibleTypeEnum.RegistrationCentral.GetHashCode());
            if (registrationCentral != null)
            {
                var registrationCentralUser = await _api.CallApiForUserAsync<UserViewModel>("MyApi", options =>
                {
                    options.RelativePath = $"/api/User/{registrationCentral.UserID}";
                    options.HttpMethod = "GET";
                });

                if (registrationCentralUser != null)
                {
                    viewModel.RegistrationCenterUserID = registrationCentralUser.UserID;
                    viewModel.RegistrationCenterUserName = registrationCentralUser.Name;
                    viewModel.RegistrationCenterUserEmail = registrationCentralUser.Email;
                }
            }

            ViewBag.isEditMode = true;
            ViewBag.State = viewModel.State;
            ViewBag.CountryID = viewModel.CountryID;
            ViewBag.ExecutivesList = await LoadExecutivesListAsync();

            TempData["TempExecutiveCPF"] = "";
            TempData["TempExecutiveName"] = "";
            TempData["TempExecutiveLastName"] = "";
            TempData["TempExecutiveCNPJ"] = "";
            TempData["TempCompanyName"] = "";


            var permitirCNPJAlfanumerico = _configuration.GetValue<bool>("FeatureOptions:PermitirCnpjAlfanumerico");

            var documentNumber = viewModel.TaxID ?? string.Empty;

            var documentNormalizado =
                permitirCNPJAlfanumerico
                    ? Regex.Replace(documentNumber, @"[^a-zA-Z0-9]", "").ToUpper()
                    : Regex.Replace(documentNumber, @"\D", "");

            if (viewModel.DocumentTypeID == 1)
            {

                var name = (viewModel.EntityName ?? string.Empty).Trim();
                var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                string firstName = string.Empty;
                string lastName = string.Empty;

                if (parts.Length > 0)
                {
                    firstName = parts[0];
                    if (parts.Length > 1)
                    {
                        // Junta tudo após o primeiro token
                        lastName = string.Join(' ', parts.Skip(1));
                    }
                }

                TempData["TempExecutiveCPF"] = Regex.Replace(viewModel.TaxID, @"\D", "");
                TempData["TempExecutiveName"] = firstName;
                TempData["TempExecutiveLastName"] = lastName;
            }
            else
            {
                string companyName = (viewModel.EntityName ?? string.Empty).Trim();

                TempData["TempExecutiveCNPJ"] = documentNormalizado;
                TempData["TempCompanyName"] = companyName;
            }

            if (viewModel.StatusID == 3)
            {
                IntegrationControlViewModel integrationControlViewModel = await GetIntegrationControlWithError(viewModel.ClientID);
                viewModel.IntegrationControlWithError = (integrationControlViewModel != null && string.IsNullOrEmpty(integrationControlViewModel.ExceptionsMsgs) == false);
                ViewBag.IntegrationControl = integrationControlViewModel;
            }

            return View("Create", viewModel);
        }

        #region Dados da entidade
        [Breadcrumb("Cadastro de Cliente")]
        [HttpGet]
        public async Task<IActionResult> Create(int? documentTypeId = null, string? documentNumber = null, string? entityName = null)
        {
            ClientViewModel clientViewModel = new ClientViewModel();
            clientViewModel = await PopulateDropdownLists(clientViewModel);

            // Pré-preenchimento vindo da etapa Dados Gerais da oportunidade (cliente não localizado).
            if (documentTypeId is >= 1 and <= 3) clientViewModel.DocumentTypeID = documentTypeId;
            if (!string.IsNullOrWhiteSpace(documentNumber)) clientViewModel.DocumentNumber = documentNumber.Trim();
            if (!string.IsNullOrWhiteSpace(entityName)) clientViewModel.EntityName = entityName.Trim();

            return View(clientViewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClientViewModel model)
        {
            if (model.IsGlobalController == null)
            {
                model.IsGlobalController = false;
            }

            ModelState.Remove("SellTo");
            ModelState.Remove("AccessType");
            ModelState.Remove("EntityRole");
            ModelState.Remove("AccountType");
            ModelState.Remove("ExtendedOwnership");
            ModelState.Remove("LocalLanguageName");
            ModelState.Remove("NumberOfEmployees");
            ModelState.Remove("OwnershipPercentage");
            ModelState.Remove("PrivateClientCategoryID");
            ModelState.Remove("IsPubliclyListedOrTraded");
            ModelState.Remove("ClassificationDescription");
            ModelState.Remove("HasHadOtherNamesInLastThreeYears");
            ModelState.Remove("Description");
            ModelState.Remove("EntityDesignation");
            ModelState.Remove("ControllerDescription");
            ModelState.Remove("ParentEntityName");
            ModelState.Remove("LCSPUserName");
            ModelState.Remove("LCSPEmail");
            ModelState.Remove("ExecutiveOwner");
            ModelState.Remove("RegistrationCenterUserID");
            ModelState.Remove("RegistrationCenterUserName");
            ModelState.Remove("RegistrationCenterUserEmail");
            ModelState.Remove("ExecutiveUserID");
            ModelState.Remove("ExecutiveName");
            ModelState.Remove("ExecutiveEmail");
            ModelState.Remove("ExecutiveArea");
            ModelState.Remove("BCKs");
            ModelState.Remove("BCK.BCKID_SN");
            ModelState.Remove("BCK.LastUpdate");
            ModelState.Remove("BCK.BCKCreation_SN");
            ModelState.Remove("BCK.BCKFinalization_SN");
            ModelState.Remove("BCK.Business");
            ModelState.Remove("StatusID");

            if (_loggedUserHelper.ProfileId == UserProfileEnum.Executivo.GetHashCode())
            {
                ModelState.Remove("ClientProgramName");
                ModelState.Remove("ClientProgramID");
            }


            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return Json(new
                {
                    success = false,
                    message = "Erro de validação.",
                    errors = errors
                });
            }

            try
            {
                

                if (model.IsGlobalController == true)
                {
                    model.ParentEntityID = 0;
                }
                model.PortalModifiedUserId = _loggedUserHelper.UserId;
                var response = await _downstreamApiHelper.PostAsync("api/Client/save-basic-data", model);
                var content = await response.Content.ReadAsStringAsync();

                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                var resultObj = new
                {
                    success = response.IsSuccessStatusCode,
                    data = root,
                    statusCode = (int)response.StatusCode
                };

                var newContent = System.Text.Json.JsonSerializer.Serialize(resultObj);

                TempData["TempExecutiveCPF"] = "";
                TempData["TempExecutiveName"] = "";
                TempData["TempExecutiveLastName"] = "";
                TempData["TempExecutiveCNPJ"] = "";
                TempData["TempCompanyName"] = "";

                var permitirCNPJAlfanumerico = _configuration.GetValue<bool>("FeatureOptions:PermitirCnpjAlfanumerico");

                var documentNumber = model.TaxID ?? string.Empty;

                var documentNormalizado =
                    permitirCNPJAlfanumerico
                        ? Regex.Replace(documentNumber, @"[^a-zA-Z0-9]", "").ToUpper()
                        : Regex.Replace(documentNumber, @"\D", "");

                if (model.DocumentTypeID == 1)
                {
                    var name = (model.EntityName ?? string.Empty).Trim();
                    var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    string firstName = string.Empty;
                    string lastName = string.Empty;

                    if (parts.Length > 0)
                    {
                        firstName = parts[0];
                        if (parts.Length > 1)
                        {
                            // Junta tudo após o primeiro token
                            lastName = string.Join(' ', parts.Skip(1));
                        }
                    }

                    TempData["TempExecutiveCPF"] = Regex.Replace(model.TaxID, @"\D", "");
                    TempData["TempExecutiveName"] = firstName;
                    TempData["TempExecutiveLastName"] = lastName;
                }
                else
                {
                    string companyName = (model.EntityName ?? string.Empty).Trim();

                    TempData["TempExecutiveCNPJ"] = documentNormalizado;
                    TempData["TempCompanyName"] = companyName;
                }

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

        public async Task<IActionResult> BackgroundCheckUpdate(ClientViewModel model)
        {
            ModelState.Remove("City");
            ModelState.Remove("State");
            ModelState.Remove("TaxID");
            ModelState.Remove("Address");
            ModelState.Remove("OrgName");
            ModelState.Remove("Segment");
            ModelState.Remove("EntityName");
            ModelState.Remove("PostalCode");
            ModelState.Remove("BusinessUnit");
            ModelState.Remove("LastUpdate");
            ModelState.Remove("OrgRegNumber");
            ModelState.Remove("PrimaryIndustry");
            ModelState.Remove("EntityDesignation");
            ModelState.Remove("Description");
            ModelState.Remove("AbbreviatedNames");
            ModelState.Remove("AccessType");
            ModelState.Remove("AccountType");
            ModelState.Remove("ClassificationDescription");
            ModelState.Remove("CountryName");
            ModelState.Remove("District");
            ModelState.Remove("EntityRole");
            ModelState.Remove("ExtendedOwnership");
            ModelState.Remove("GlobalSegment");
            ModelState.Remove("Group");
            ModelState.Remove("HasHadOtherNamesInLastThreeYears");
            ModelState.Remove("IsPubliclyListedOrTraded");
            ModelState.Remove("LocalLanguageName");
            ModelState.Remove("Number");
            ModelState.Remove("NumberOfEmployees");
            ModelState.Remove("OrgHierarchy");
            ModelState.Remove("OwnershipPercentage");
            ModelState.Remove("ParentEntityName");
            ModelState.Remove("PrimaryIndustryCode");
            ModelState.Remove("PrivateClientCategoryID");
            ModelState.Remove("Region");
            ModelState.Remove("Sector");
            ModelState.Remove("SellTo");
            ModelState.Remove("Situation");
            ModelState.Remove("SubSector");
            ModelState.Remove("ControllerDescription");
            ModelState.Remove("ParentEntityName");
            ModelState.Remove("CodigoCNAE");
            ModelState.Remove("LCSPUserName");
            ModelState.Remove("LCSPEmail");
            ModelState.Remove("ExecutiveOwner");
            ModelState.Remove("RegistrationCenterUserID");
            ModelState.Remove("RegistrationCenterUserName");
            ModelState.Remove("RegistrationCenterUserEmail");
            ModelState.Remove("StateName");
            ModelState.Remove("CountryPrefix");
            ModelState.Remove("ExecutiveUserID");
            ModelState.Remove("ExecutiveName");
            ModelState.Remove("ExecutiveEmail");
            ModelState.Remove("ExecutiveArea");
            ModelState.Remove("BCKs");
            ModelState.Remove("BCK.BCKPersons");

           if(model.StatusID != 6)
            {
                ModelState.Remove("BCK.BCKID_SN");
                ModelState.Remove("BCK.BCKCreation_SN");
                ModelState.Remove("BCK.BCKFinalization_SN");
                ModelState.Remove("BCK.LastUpdate");
                ModelState.Remove("BCK.Business");
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return Json(new
                {
                    success = false,
                    message = "Erro de validação.",
                    errors = errors
                });
            }

            try
            {
                var backgroundCheckData = new BackgroundCheckStepDataRequestDto();

                if (model.StatusID == 5)
                {
                    backgroundCheckData = new BackgroundCheckStepDataRequestDto
                    {
                        BCKID = model.CurrentBCKID == null ? 0 : model.CurrentBCKID,
                        BCKTypeId = model.BCK.BCKTypeId,
                        Business = model.BCK.Business,
                        ClientID = model.ClientID
                    };
                }
                else if(model.StatusID == 6)
                {
                    backgroundCheckData = new BackgroundCheckStepDataRequestDto
                    {
                        BCKID = model.CurrentBCKID,
                        BCKCreation_SN = model.BCK.BCKCreation_SN,
                        BCKFinalization_SN = model.BCK.BCKFinalization_SN,
                        BCKID_SN = model.BCK.BCKID_SN,
                        BCKTypeId = model.BCK.BCKTypeId,
                        Business = model.BCK.Business,
                        ClientID = model.ClientID,
                        LastUpdate = model.BCK.LastUpdate
                    };
                }

                var response = await _downstreamApiHelper.PostAsync($"api/Client/{model.ClientID}/background-check", backgroundCheckData);
                var content = await response.Content.ReadAsStringAsync();

                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                var resultObj = new
                {
                    success = response.IsSuccessStatusCode, 
                    data = root, 
                    statusCode = (int)response.StatusCode
                };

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
        public async Task<IActionResult> Update(ClientViewModel model)
        {
            if (model.IsGlobalController == null)
            {
                model.IsGlobalController = false;
            }
            ModelState.Remove("SellTo");
            ModelState.Remove("AccessType");
            ModelState.Remove("EntityRole");
            ModelState.Remove("AccountType");
            ModelState.Remove("ExtendedOwnership");
            ModelState.Remove("LocalLanguageName");
            ModelState.Remove("NumberOfEmployees");
            ModelState.Remove("OwnershipPercentage");
            ModelState.Remove("PrivateClientCategoryID");
            ModelState.Remove("IsPubliclyListedOrTraded");
            ModelState.Remove("ClassificationDescription");
            ModelState.Remove("HasHadOtherNamesInLastThreeYears");
            ModelState.Remove("Description");
            ModelState.Remove("EntityDesignation");
            ModelState.Remove("ControllerDescription");
            ModelState.Remove("ParentEntityName");
            ModelState.Remove("LCSPUserName");
            ModelState.Remove("LCSPEmail");
            ModelState.Remove("ExecutiveOwner");
            ModelState.Remove("RegistrationCenterUserID");
            ModelState.Remove("RegistrationCenterUserName");
            ModelState.Remove("RegistrationCenterUserEmail");
            ModelState.Remove("ExecutiveUserID");
            ModelState.Remove("ExecutiveName");
            ModelState.Remove("ExecutiveEmail");
            ModelState.Remove("ExecutiveArea");
            ModelState.Remove("BCKs");
            ModelState.Remove("BCK.BCKID_SN");
            ModelState.Remove("BCK.LastUpdate");
            ModelState.Remove("BCK.BCKCreation_SN");
            ModelState.Remove("BCK.BCKFinalization_SN");
            ModelState.Remove("BCK.Business");
            ModelState.Remove("StatusID");


            if (_loggedUserHelper.ProfileId == UserProfileEnum.Executivo.GetHashCode())
            {
                ModelState.Remove("ClientProgramName");
                ModelState.Remove("ClientProgramID");
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return Json(new
                {
                    success = false,
                    message = "Erro de validação.",
                    errors = errors
                });
            }

            try
            {
                if (model.IsGlobalController == true)
                {
                    model.ParentEntityID = 0;
                }

                model.PortalModifiedUserId = _loggedUserHelper.UserId;
                var response = await _downstreamApiHelper.PutAsync($"api/Client/{model.ClientID}/basic-data", model);
                var content = await response.Content.ReadAsStringAsync();

                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                var resultObj = new
                {
                    success = response.IsSuccessStatusCode, 
                    data = root,
                    statusCode = (int)response.StatusCode
                };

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

        #endregion


        #region Contatos

        [HttpGet]
        public async Task<IActionResult> RenderContactListPartial(int clientId)
        {
            ClientViewModel clientViewModel = await GetClientDataInfo(clientId);
            var list = await GetClientContactList(clientId);

            if (list == null)
            {
                list = new List<ClientContactViewModel>();
                list.Add(new ClientContactViewModel());
            }

            ViewBag.ContactTypes = await LoadContactTypeListAsync();
            if (clientViewModel.StatusID <= ClientStatusEnum.ValidadoCentralCadastro.GetHashCode())
            {
                list = list ?? new List<ClientContactViewModel>();
                if (list.Any(w => w.ContactsTypeID == 10) == false) // o 10 é PersonalContact
                {
                    SelectListItem itemType = ((List<SelectListItem>)ViewBag.ContactTypes).Where(w => w.Value == "10").FirstOrDefault();
                    list.Add(new ClientContactViewModel() { ContactsTypeID = Convert.ToInt32(itemType.Value), ClientID = clientId });
                }

            }

            return PartialView("~/Views/Client/_ClientContactPartial.cshtml", list);


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ContactUpdate(int clientID, List<ClientContactViewModel> ClientContacts)
        {

            var contatosBanco = await GetClientContactList(clientID);

            var bancoById = contatosBanco.ToDictionary(c => c.ClientContactID);
            var telaById = ClientContacts
                .Where(c => c.ClientContactID > 0)
                .ToDictionary(c => c.ClientContactID);

            var contatosParaInserir = new List<ClientContactViewModel>();
            var contatosParaAtualizar = new List<ClientContactViewModel>();
            var contatosParaExcluir = new List<ClientContactViewModel>();

            contatosParaInserir = ClientContacts
                .Where(c => c.ClientContactID == 0)
                .ToList();

            foreach (var contato in telaById.Values)
            {
                if (bancoById.TryGetValue(contato.ClientContactID, out var contatoBanco))
                {
                    if (
                        !string.Equals(contato.ContactValue?.Trim(), contatoBanco.ContactValue?.Trim(), StringComparison.OrdinalIgnoreCase) ||
                        contato.ContactsTypeID != contatoBanco.ContactsTypeID ||
                        contato.Description?.Trim() != contatoBanco.Description?.Trim() ||
                        contato.IsPrimary != contatoBanco.IsPrimary ||
                        contato.Name != contatoBanco.Name ||
                        contato.Email != contatoBanco.Email ||
                        contato.Phone != contatoBanco.Phone
                    )
                    {
                        contatosParaAtualizar.Add(contato);
                    }
                }
            }

            foreach (var contatoBanco in contatosBanco)
            {
                if (!telaById.ContainsKey(contatoBanco.ClientContactID))
                {
                    contatosParaExcluir.Add(contatoBanco);
                }
            }

            foreach (var c in contatosParaInserir)
            {
                c.ClientID = clientID;
                var response = await _downstreamApiHelper.PostAsync($"api/client/{clientID}/contacts", c);
            }

            foreach (var c in contatosParaAtualizar)
            {
                var response = await _downstreamApiHelper.PutAsync($"api/client/{clientID}/contacts/{c.ClientContactID}", c);
            }

            foreach (var c in contatosParaExcluir)
            {
                var response = await _downstreamApiHelper.DeleteAsync($"api/client/{clientID}/contacts/{c.ClientContactID}");
            }

            return Ok(new
            {
                Inseridos = contatosParaInserir.Count,
                Atualizados = contatosParaAtualizar.Count,
                Excluidos = contatosParaExcluir.Count
            });
        }

        #endregion


        #region Background check
        [HttpGet]
        public async Task<IActionResult> RenderBackgroundCheckPartial(int clientId)
        {
            var clientViewModel = await GetClientDataInfo(clientId);

            clientViewModel = await PopulateDropdownLists(clientViewModel);

            ClientViewModel parentEntity = null;
            if (clientViewModel.ParentEntityID.HasValue && clientViewModel.ParentEntityID.Value > 0)
            {
                parentEntity = await GetClientDataInfo(clientViewModel.ParentEntityID.Value);
            }
            //

            if (parentEntity != null)
            {
                clientViewModel.ParentEntityName = parentEntity.TaxID + " - " + parentEntity.EntityName;
            }
            else
            {
                clientViewModel.ParentEntityName = "O cliente é o próprio GUP";
            }

            return PartialView("~/Views/Client/_BackgroundCheckPartial.cshtml", clientViewModel);


        }


        [HttpGet]
        public async Task<IActionResult> Search(string identifier, string type, string number, string name)
        {

            var httpResponse = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = $"api/Client/search?orgRegNumber={identifier}&TaxID={number}&CompanyName={name}";
                options.HttpMethod = "GET";
            });

            var json = await httpResponse.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var clients = DeserializeProperty<List<ClientViewModel>>(root, "clients");

            return Json(clients);

        }


        #endregion


        #region Executives
        [HttpGet]
        public async Task<IActionResult> RenderExecutivesPartial(int clientId)
        {
            var list = await _api.CallApiForUserAsync<List<BCKPersonViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/client/{clientId}/executives";
                options.HttpMethod = "GET";
            });


            ViewBag.ContactTypes = await LoadContactTypeListAsync();

            ViewBag.DocumentTypeList = await LoadDocumentTypeListAsync();

            var httpResponseDrop = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = "api/client/dropdown-options";
                options.HttpMethod = "GET";
            });


            var jsoDrop = await httpResponseDrop.Content.ReadAsStringAsync();



            using (JsonDocument doc = JsonDocument.Parse(jsoDrop))
            {
                ViewBag.BCKPersonnelTypeList = doc.RootElement
                   .GetProperty("bckPersonnelTypeOptions")
                   .EnumerateArray()
                   .Select(item => new SelectListItem
                   {
                       Value = item.GetProperty("bckPersonnelTypeId").GetInt32().ToString(),
                       Text = item.GetProperty("name").GetString()
                   })
                   .OrderBy(o => o.Text).ToList();
            }
            var contactTypeLookup = (ViewBag.ContactTypes as IEnumerable<SelectListItem>)
    ?.ToDictionary(x => int.Parse(x.Value), x => x.Text);
            foreach (var executivo in list)
            {
                if (executivo.Contacts == null)
                    continue;

                foreach (var contato in executivo.Contacts)
                {
                    if (contactTypeLookup != null && contactTypeLookup.TryGetValue(contato.ContactsTypeID, out var tipoNome))
                    {
                        contato.ContactTypeName = tipoNome;
                    }
                    else
                    {
                        contato.ContactTypeName = "Tipo desconhecido";
                    }
                }
            }

            return PartialView("_ExecutivesPartial", list);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateExecutive(int clientId, [FromForm] BCKPersonViewModel model)
        {
            model.Contacts = model.Contacts
           .Where(c => !string.IsNullOrWhiteSpace(c.ContactValue))
           .ToList();

            foreach (var key in ModelState.Keys.Where(k => k.StartsWith("Contacts")).ToList())
            {
                ModelState[key].Errors.Clear();
            }

            ModelState.Remove("BCKPersonID");



            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Dados inválidos",
                    errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                HttpResponseMessage response;
                if (model.BCKPersonID == 0)
                {
                    response = await _downstreamApiHelper.PostAsync($"api/client/{clientId}/executives", model);
                }
                else
                {
                    response = await _downstreamApiHelper.PutAsync($"api/client/{clientId}/executives/{model.BCKPersonID}", model);
                }

                var content = await response.Content.ReadAsStringAsync();

                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                var resultObj = new
                {
                    success = response.IsSuccessStatusCode, 
                    data = root,
                    statusCode = (int)response.StatusCode
                };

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

        [HttpDelete]
        public async Task<IActionResult> DeleteExecutive(int clientId, int bckPersonId)
        {
            try
            {
                var response = await _downstreamApiHelper.DeleteAsync($"api/client/{clientId}/executives/{bckPersonId}");
                var content = await response.Content.ReadAsStringAsync();

                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                var resultObj = new
                {
                    success = response.IsSuccessStatusCode,
                    data = root,
                    statusCode = (int)response.StatusCode
                };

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



        #endregion


        #region Responsible users
        [HttpGet]
        public async Task<IActionResult> ResponsibleUserSearch(string name, string email, string area)
        {
            var _allUsers = await _api.CallApiForUserAsync<List<UserViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"/api/User/active";
                options.HttpMethod = "GET";
            });
            List<UserViewModel> result = _allUsers ?? new List<UserViewModel>();

            if (result != null && result.Any())
            {

                result = result.Where(u =>
                    (string.IsNullOrEmpty(name) || u.Name.Contains(name, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrEmpty(email) || u.Email.Contains(email, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrEmpty(area) || (string.IsNullOrEmpty(u.AreaName) == false && u.AreaName.Contains(area, StringComparison.OrdinalIgnoreCase)))
                ).ToList();
            }

            return Json(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResponsibleUserSelect(int clientId, int userId, int responsibilityTypeID)
        {
            try
            {
                var model = new
                {
                    clientID = clientId,
                    userID = userId,
                    responsibilityTypeID = responsibilityTypeID,
                    isActive = true,
                    changedByUserID = 0
                };

                var url = $"api/Client/{clientId}/responsible-personnel";

                var response = await _downstreamApiHelper.PostAsync(url, model);

                var content = await response.Content.ReadAsStringAsync();

                using var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                var resultObj = new
                {
                    success = response.IsSuccessStatusCode,
                    data = root,
                    statusCode = (int)response.StatusCode
                };

                var newContent = System.Text.Json.JsonSerializer.Serialize(resultObj);



                if (responsibilityTypeID == ResponsibleTypeEnum.LCSP.GetHashCode())
                {
                    ResponsibleUserAllLCSPRemove(clientId, userId);
                }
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



        [HttpDelete]
        public async Task<IActionResult> ResponsibleUserRemove(int clientId, int responsibleUserId)
        {

            try
            {
                var response = await _downstreamApiHelper.DeleteAsync($"api/client/{clientId}/responsible-personnel/{responsibleUserId}");
                var content = await response.Content.ReadAsStringAsync();

                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                var resultObj = new
                {
                    success = response.IsSuccessStatusCode, 
                    data = root,
                    statusCode = (int)response.StatusCode
                };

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

        [HttpGet]
        public async Task<IActionResult> ResponsibleUserRender(int clientId)
        {
            var json = await AllStepsData(clientId);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var users = DeserializeProperty<List<ClientResponsiblePersonnelWithUserViewModel>>(root, "responsiblePersonnelData");
            var clientViewModel = new ClientViewModel();
            await PopulateDropdownLists(clientViewModel);
            return PartialView("_ResponsibleUsersPartial", users);
        }

        #endregion


        #region Resumo 
        [HttpGet]
        public async Task<IActionResult> ResumeRender(int clientId, bool? isReadOnly = false)
        {
            if (clientId <= 0)
            {
                return NotFound();
            }

            var json = await AllStepsData(clientId);
            var originalObj = JObject.Parse(json);

            var basicData = originalObj["basicData"] as JObject;
            var mergeTargets = new[] { "addressData", "backgroundCheckData" };

            foreach (var key in mergeTargets)
            {
                var data = originalObj[key] as JObject;
                if (data != null)
                {
                    basicData.Merge(data, new JsonMergeSettings
                    {
                        MergeArrayHandling = MergeArrayHandling.Union
                    });
                }
            }

            var combinedJson = basicData.ToString();

            var root = JsonDocument.Parse(json).RootElement;

            ViewBag.responsiblePersonnelList = DeserializeProperty<List<ClientResponsiblePersonnelWithUserViewModel>>(root, "responsiblePersonnelData");
            ViewBag.contactList = DeserializeProperty<List<ClientContactViewModel>>(root, "contactsData");
            ViewBag.executiveList = DeserializeProperty<List<BCKPersonViewModel>>(root, "executivesData");
            ViewBag.BackgroundCheck = DeserializeProperty<BCKViewModel>(root, "backgroundCheckData");

            ViewBag.ExecutivesList = await LoadExecutivesListAsync();

            ViewBag.isReadOnly = isReadOnly;

            // Configuração de serialização para o ViewModel principal
            var settings = new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                }
            };

            var viewModel = JsonConvert.DeserializeObject<ClientViewModel>(combinedJson, settings);
            await PopulateDropdownLists(viewModel);

            // Verificação de entidade pai
            if (viewModel.ParentEntityID is > 0)
            {
                var parentEntity = await GetClientDataInfo(viewModel.ParentEntityID.Value);
                if (parentEntity != null)
                {
                    viewModel.ParentEntityName = $"{parentEntity.TaxID} - {parentEntity.EntityName}";
                }
            }

            var listCRP = DeserializeProperty<List<ClientResponsiblePersonnelWithUserViewModel>>(root, "responsiblePersonnelData");

            var registrationCentral = listCRP?.FirstOrDefault(w => w.ResponsibilityTypeID == ResponsibleTypeEnum.RegistrationCentral.GetHashCode());
            if (registrationCentral != null)
            {
                var registrationCentralUser = await _api.CallApiForUserAsync<UserViewModel>("MyApi", options =>
                {
                    options.RelativePath = $"/api/User/{registrationCentral.UserID}";
                    options.HttpMethod = "GET";
                });

                if (registrationCentralUser != null)
                {
                    viewModel.RegistrationCenterUserID = registrationCentralUser.UserID;
                    viewModel.RegistrationCenterUserName = registrationCentralUser.Name;
                    viewModel.RegistrationCenterUserEmail = registrationCentralUser.Email;
                }
            }

            return PartialView("_ResumePartial", viewModel);

        }
        #endregion


        #region Consulta Clientes

        [HttpGet]
        [Breadcrumb("Consultar Clientes")]
        public async Task<IActionResult> Index()
        {
            var model = new ClientSearchPageViewModel
            {
                Search = new ClientSearchViewModel(),
                Results = new List<ClientViewModel>()
            };

            ViewBag.ClientStatusList = await LoadStatusListAsync();
            ViewBag.ExecutivesList = await LoadExecutivesListAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ClientSearchPageViewModel pageSearchModel)
        {
            ViewBag.ClientStatusList = await LoadStatusListAsync();
            ViewBag.ExecutivesList = await LoadExecutivesListAsync();

            if (string.IsNullOrWhiteSpace(pageSearchModel.Search.OrgRegNumber)
                && string.IsNullOrWhiteSpace(pageSearchModel.Search.DocumentNumber)
                && string.IsNullOrWhiteSpace(pageSearchModel.Search.OrgName)
                && string.IsNullOrWhiteSpace(pageSearchModel.Search.EntityName)
                && (pageSearchModel.Search.StatusID == 0 || pageSearchModel.Search.StatusID == null)
                && string.IsNullOrWhiteSpace(pageSearchModel.Search.Address))
            {
                TempData["ValidationMessage"] = "Informe um dos campos para realizar a consulta";

                var emptyModel = new ClientSearchPageViewModel
                {
                    Search = pageSearchModel.Search,
                    Results = new List<ClientViewModel>()
                };

                return View(emptyModel);
            }

            var permitirCNPJAlfanumerico = _configuration.GetValue<bool>("FeatureOptions:PermitirCnpjAlfanumerico");

            var documentNumber = pageSearchModel.Search.DocumentNumber ?? string.Empty;

            var documentNormalizado =
                permitirCNPJAlfanumerico
                    ? Regex.Replace(documentNumber, @"[^a-zA-Z0-9]", "").ToUpper()
                    : Regex.Replace(documentNumber, @"\D", "");


            var httpResponse = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath =
                    $"api/Client/search_all_clients_no_rules" +
                        $"?orgRegNumber={pageSearchModel.Search.OrgRegNumber}" +
                        $"&TaxID={documentNormalizado}" +
                        $"&CompanyName={pageSearchModel.Search.OrgName}" +
                        $"&EntityName={pageSearchModel.Search.EntityName}" +
                        $"&StatusID={pageSearchModel.Search.StatusID}" +
                        $"&Address={pageSearchModel.Search.Address}" +
                        $"&UserID={_loggedUserHelper.UserId}";
                options.HttpMethod = "GET";
            });

            var json = await httpResponse.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement.GetProperty("clients");

            var clients = System.Text.Json.JsonSerializer.Deserialize<List<ClientViewModel>>(root.GetRawText(),
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<ClientViewModel>();

            var model = new ClientSearchPageViewModel
            {
                Search = pageSearchModel.Search,
                Results = clients
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExecutiveAssignAccount(int Id)
        {
            try
            {
                int executiveUserID = _loggedUserHelper.UserId;

                // Atribuindo o Executivo como Responsável pela conta do cliente
                var response = await _api.CallApiForUserAsync("MyApi", options =>
                {
                    options.RelativePath = $"api/Client/{Id}/executiveAssignAccount/{executiveUserID}"; // endpoint da API
                    options.HttpMethod = "POST";
                });

                if (!response.IsSuccessStatusCode)
                {
                    TempData["ErrorMessage"] = "Não foi possível tornar o Executivo Responsável pelo cliente.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Executivo Responsável pelo cliente atribuído com sucesso!";
                }

                // Alterando o status para Rascunho
                var responseChangeStatus = await _api.CallApiForUserAsync("MyApi", options =>
                {
                    options.RelativePath = $"api/Client/{Id}/change-status-to-draft";
                    options.HttpMethod = "POST";
                });

                if (!responseChangeStatus.IsSuccessStatusCode)
                {
                    TempData["ErrorMessage"] = "Não foi possível alterar o status do cliente para Rascunho";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Erro: {ex.Message}";
            }

            return RedirectToAction("Edit", new { ClientId = Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Inactivate(int Id)
        {
            try
            {
                var response = await _api.CallApiForUserAsync("MyApi", options =>
                {
                    options.RelativePath = $"api/Client/{Id}/inactivate";
                    options.HttpMethod = "POST";
                });

                if (!response.IsSuccessStatusCode)
                {
                    TempData["ErrorMessage"] = "Não foi possível inativar o cliente.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Cliente inativado com sucesso!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Erro: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatusToAnalysis(int Id, bool blockReplaceIfExists = false)
        {
            try
            {
                int registrationCentralUserId = _loggedUserHelper.UserId;

                var response = await _api.CallApiForUserAsync("MyApi", options =>
                {
                    options.RelativePath = $"api/Client/{Id}/changestatustoanalysis/{registrationCentralUserId}/{blockReplaceIfExists}"; // endpoint da API
                    options.HttpMethod = "POST";
                });

                if (!response.IsSuccessStatusCode)
                {
                    TempData["ErrorMessage"] = "Não foi possível alterar o status do cliente.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Cliente com status alterado com sucesso!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Erro: {ex.Message}";
            }

            return RedirectToAction("Edit", new { ClientId = Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatusToRiskAnalysis(int Id)
        {
            try
            {
                int registrationCentralUserId = _loggedUserHelper.UserId;

                var response = await _api.CallApiForUserAsync("MyApi", options =>
                {
                    options.RelativePath = $"api/Client/{Id}/changestatustoriskanalysis/{registrationCentralUserId}";
                    options.HttpMethod = "POST";
                });

                if (!response.IsSuccessStatusCode)
                {
                    TempData["ErrorMessage"] = "Não foi possível alterar o status do cliente.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Cliente com status alterado com sucesso!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Erro: {ex.Message}";
            }

            return RedirectToAction("Edit", new { ClientId = Id });
        }


        /// <summary>
        /// Retorna o responsável da Central de Cadastro pelo Cliente
        /// </summary>
        /// <param name="clientId">Id do cliente</param>
        /// <returns>DTO com informações do pessoal responsável e usuário</returns>
        public async Task<ClientResponsiblePersonnelWithUserViewModel> GetRegistrationCenterUser(int clientId)
        {
            var crp = await _api.CallApiForUserAsync<ClientResponsiblePersonnelWithUserViewModel>("MyApi", options =>
            {
                options.RelativePath = $"/api/Client/{clientId}/getRegistrationCenterUser/";
                options.HttpMethod = "GET";
            });

            return crp ?? new ClientResponsiblePersonnelWithUserViewModel();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignUserToClient(int clientId, int userId)
        {
            if (clientId <= 0 || userId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Parâmetros inválidos: clientId e userId devem ser maiores que zero."
                });
            }

            try
            {
                var response = await _api.CallApiForUserAsync("MyApi", options =>
                {
                    options.RelativePath = $"api/Client/{clientId}/assignUserToClient/{userId}";
                    options.HttpMethod = "POST";
                });

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Json(new
                    {
                        success = false,
                        message = $"Não foi possível atribuir o usuário ao cliente. Detalhes: {errorContent}"
                    });
                }

                return Json(new
                {
                    success = true,
                    message = "Usuário atribuído ao cliente com sucesso!"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Erro interno do servidor: {ex.Message}"
                });
            }
        }






        #endregion


        #region Finalização


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Finish(int ClientID, string btnAction = "default")
        {
            if (btnAction == "EditToAnalisys")
            {
                await ChangeStatusToAnalysis(ClientID, true);
                return RedirectToAction("Edit", new { ClientId = ClientID });
            }
            else if (btnAction == "EditToRiskAnalysis")
            {
                await ChangeStatusToRiskAnalysis(ClientID);
                return RedirectToAction("Edit", new { ClientId = ClientID });
            }
            else if (btnAction == "SendApproveListResearchers")
            {
                var json = await AllStepsData(ClientID);
                var originalObj = JObject.Parse(json);

                var basicData = originalObj["basicData"] as JObject;

                // Configuração de deserialização
                var settings = new JsonSerializerSettings
                {
                    MissingMemberHandling = MissingMemberHandling.Ignore,
                    NullValueHandling = NullValueHandling.Ignore,
                    ContractResolver = new DefaultContractResolver
                    {
                        NamingStrategy = new CamelCaseNamingStrategy()
                    }
                };

                var viewModel = JsonConvert.DeserializeObject<ClientViewModel>(basicData.ToString(), settings);

                // Disparo de E-mail para o Executivo
                await _api.CallApiForUserAsync<object>("MyApi", options =>
                {
                    var documentTypeDescription = ((DocumentTypeEnum)viewModel.DocumentTypeID).GetDescription();

                    options.RelativePath = $"api/notification/sendListResearchersForApproval" +
                                            $"?email={Uri.EscapeDataString(viewModel.ExecutiveEmail)}" +
                                            $"&documentType={Uri.EscapeDataString(documentTypeDescription)}" +
                                            $"&taxId={Uri.EscapeDataString(viewModel.TaxID)}" +
                                            $"&entityName={Uri.EscapeDataString(viewModel.EntityName)}";

                    options.HttpMethod = "GET";
                });

                var backgroundCheckData = originalObj["backgroundCheckData"] as JObject;

                // Configuração de deserialização
                var settingsBCK = new JsonSerializerSettings
                {
                    MissingMemberHandling = MissingMemberHandling.Ignore,
                    NullValueHandling = NullValueHandling.Ignore,
                    ContractResolver = new DefaultContractResolver
                    {
                        NamingStrategy = new CamelCaseNamingStrategy()
                    }
                };

                var bckDataViewModel = JsonConvert.DeserializeObject<BackgroundCheckStepDataViewModel>(backgroundCheckData.ToString(), settingsBCK);

                if(bckDataViewModel?.BCKs == null || !bckDataViewModel.BCKs.Any())
{
                    throw new InvalidOperationException("Nenhum BCK encontrado para o cliente.");
                }

                // Pegar o último BCK inserido
                var lastBck = bckDataViewModel.BCKs
                                .Where(b => b.BCKID_SN != "BCK Migrado")
                                .OrderByDescending(b => b.CreatedDate)
                                .First();

                // Monto o histórico de aprovação
                var bckApprovalHistory = new BCKApprovalHistory
                {
                    ApprovalStatusId = BCKApprovalStatusEnum.Pending.GetHashCode(),
                    CreatedDate = DateTime.Now,
                    UserId = _loggedUserHelper.UserId,
                    ClientId = viewModel.ClientID,
                    BCKId = lastBck.Id,
                    ReasonReject = ""
                };

                HttpResponseMessage response;
                response = await _downstreamApiHelper.PostAsync($"api/bckApprovalHistory", bckApprovalHistory);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new ApplicationException($"Erro ao criar BCKApprovalHistory: {error}");
                }

                return RedirectToAction(nameof(Manage));
            }
            else
            {
                var json = await AllStepsData(ClientID);
                var originalObj = JObject.Parse(json);

                // Merge dos dados básicos
                var basicData = originalObj["basicData"] as JObject;
                var mergeTargets = new[] { "addressData", "backgroundCheckData" };

                foreach (var key in mergeTargets)
                {
                    var data = originalObj[key] as JObject;
                    if (data != null)
                    {
                        basicData.Merge(data, new JsonMergeSettings
                        {
                            MergeArrayHandling = MergeArrayHandling.Union
                        });
                    }
                }

                var combinedJson = basicData.ToString();

                // Configuração de deserialização
                var settings = new JsonSerializerSettings
                {
                    ContractResolver = new DefaultContractResolver
                    {
                        NamingStrategy = new CamelCaseNamingStrategy()
                    }
                };

                var viewModel = JsonConvert.DeserializeObject<ClientViewModel>(combinedJson, settings);
                await PopulateDropdownLists(viewModel);

                if (viewModel.isFix == true)
                {
                    ClientViewModel client = new ClientViewModel();

                    // Pego o cadastro do cliente pelo clientId
                    client = await _api.CallApiForUserAsync<ClientViewModel>("MyApi", options =>
                    {
                        options.RelativePath = $"api/client/{viewModel.ClientID}";
                        options.HttpMethod = "GET";
                    });

                    // Seto a propriedade indicando que o cadastro do cliente entrou no ciclo "EM AJUSTE"
                    client.isFix = false;

                    // Atualizo o cadastro do cliente
                    var responseUpdateClient = await _downstreamApiHelper.PutAsync($"api/Client/{client.ClientID}", client);
                }

                // Verifica se o status permite manipulação de ClientManagement
                var statusPermitido = new List<int> { (int)ClientStatusEnum.Draft, (int)ClientStatusEnum.EmAnalise, (int)ClientStatusEnum.Cadastrado, (int)ClientStatusEnum.AnaliseDeRisco };

                if (viewModel.StatusID.HasValue && statusPermitido.Contains(viewModel.StatusID.Value))
                {
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement.GetProperty("clientManagementData");

                    viewModel.ClientManagements = System.Text.Json.JsonSerializer.Deserialize<List<ClientManagementViewModel>>(
                        root.GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    ) ?? new List<ClientManagementViewModel>();

                    var clientManagementViewModel = viewModel.ClientManagements
                        .FirstOrDefault(w => w.ActiveStatus && (w.AcceptStatus == null || w.AcceptStatus == false));

                    if (clientManagementViewModel != null)
                    {
                        bool isReject = clientManagementViewModel.AcceptStatus == false;

                        clientManagementViewModel.AcceptStatus = true;
                        clientManagementViewModel.ModifiedDate = DateTime.Now;
                        clientManagementViewModel.UserAcceptEmail = _loggedUserHelper.Email;

                        await UpdateClientManagement(clientManagementViewModel);

                        if (!isReject)
                        {
                            if(viewModel.StatusID == (int)ClientStatusEnum.EmAnalise)
                            {
                                await ChangeClientStatus(ClientID, ClientStatusEnum.ValidadoCentralCadastro.GetHashCode());

                                await SubmitClientCreation(viewModel);
                            }
                            else if (viewModel.StatusID.Value + 1 == ClientStatusEnum.AnaliseDeRisco.GetHashCode())
                            {
                                await SubmitClientBCKCreation(viewModel);
                            }
                            else
                            {
                                await ChangeClientStatus(ClientID, viewModel.StatusID.Value + 1);
                            }
                        }
                        else
                        {
                            await ChangeClientStatus(ClientID, ClientStatusEnum.PendingCentralCadastro.GetHashCode());
                        }
                    }
                    else
                    {
                        await ChangeClientStatus(ClientID, viewModel.StatusID.Value + 1);

                        if (viewModel.StatusID.Value + 1 == ClientStatusEnum.ValidadoCentralCadastro.GetHashCode())
                        {
                            await SubmitClientCreation(viewModel);
                        }
                        else if (viewModel.StatusID.Value + 1 == ClientStatusEnum.AnaliseDeRisco.GetHashCode())
                        {
                            await SubmitClientBCKCreation(viewModel);
                        }
                    }
                }

                this.SetSuccessMessage("Formulário enviado com sucesso!");

                return viewModel.StatusID == ClientStatusEnum.Cadastrado.GetHashCode()
                    ? await Edit(ClientID)
                    : RedirectToAction(nameof(Manage));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveResearchers(int clientId)
        {
            var json = await AllStepsData(clientId);
            var originalObj = JObject.Parse(json);

            var basicData = originalObj["basicData"] as JObject;

            // Configuração de deserialização
            var settings = new JsonSerializerSettings
            {
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore,
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                }
            };

            var viewModel = JsonConvert.DeserializeObject<ClientViewModel>(basicData.ToString(), settings);

            if (viewModel == null)
                return BadRequest("Dados básicos do cliente inválidos");

            // Disparo de E-mail para a Central de Cadastro
            await _api.CallApiForUserAsync<object>("MyApi", options =>
            {
                var documentTypeDescription = ((DocumentTypeEnum)viewModel.DocumentTypeID).GetDescription();

                options.RelativePath = $"api/notification/ListResearchersApproved" +
                                        $"?executiveName={Uri.EscapeDataString(viewModel.ExecutiveName)}" +
                                        $"&registrationCenterUserEmail={Uri.EscapeDataString(viewModel.RegistrationCenterUserEmail)}" +
                                        $"&documentType={Uri.EscapeDataString(documentTypeDescription)}" +
                                        $"&taxId={Uri.EscapeDataString(viewModel.TaxID)}" +
                                        $"&entityName={Uri.EscapeDataString(viewModel.EntityName)}";

                options.HttpMethod = "GET";
            });

            var backgroundCheckData = originalObj["backgroundCheckData"] as JObject;

            // Configuração de deserialização
            var settingsBCK = new JsonSerializerSettings
            {
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore,
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                }
            };

            var bckDataViewModel = JsonConvert.DeserializeObject<BackgroundCheckStepDataViewModel>(backgroundCheckData.ToString(), settingsBCK);

            if (_loggedUserHelper.UserId <= 0)
                return Unauthorized();

            if (bckDataViewModel?.BCKs == null || !bckDataViewModel.BCKs.Any())
            {
                throw new InvalidOperationException("Nenhum BCK encontrado para o cliente.");
            }

            // Pegar o último BCK inserido
            var lastBck = bckDataViewModel.BCKs
                            .Where(b => b.BCKID_SN != "BCK Migrado")
                            .OrderByDescending(b => b.CreatedDate)
                            .First();

            // Monto o histórico de aprovação
            BCKApprovalHistory bckApprovalHistory = new BCKApprovalHistory();
            bckApprovalHistory.ApprovalStatusId = BCKApprovalStatusEnum.Approved.GetHashCode();
            bckApprovalHistory.CreatedDate = DateTime.Now;
            bckApprovalHistory.UserId = _loggedUserHelper.UserId;
            bckApprovalHistory.ClientId = viewModel.ClientID;
            bckApprovalHistory.BCKId = lastBck.Id;
            bckApprovalHistory.ReasonReject = "";

            HttpResponseMessage response;
            response = await _downstreamApiHelper.PostAsync($"api/bckApprovalHistory", bckApprovalHistory);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erro ao salvar BCKApprovalHistory: {error}");
            }

            await SubmitClientBCKCreation(viewModel);

            await ChangeStatusToRiskAnalysis(clientId);

            return RedirectToAction(nameof(Manage));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectResearchers(int clientId, string RejectReasonResearchers)
        {
            var json = await AllStepsData(clientId);
            var originalObj = JObject.Parse(json);

            var basicData = originalObj["basicData"] as JObject;

            // Configuração de deserialização
            var settings = new JsonSerializerSettings
            {
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore,
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                }
            };

            var viewModel = JsonConvert.DeserializeObject<ClientViewModel>(basicData.ToString(), settings);

            // Disparo de E-mail para a Central de Cadastro
            await _api.CallApiForUserAsync<object>("MyApi", options =>
            {
                var documentTypeDescription = ((DocumentTypeEnum)viewModel.DocumentTypeID).GetDescription();

                options.RelativePath = $"api/notification/ListResearchersRejected" +
                                        $"?executiveName={Uri.EscapeDataString(viewModel.ExecutiveName)}" +
                                        $"&registrationCenterUserEmail={Uri.EscapeDataString(viewModel.RegistrationCenterUserEmail)}" +
                                        $"&documentType={Uri.EscapeDataString(documentTypeDescription)}" +
                                        $"&taxId={Uri.EscapeDataString(viewModel.TaxID)}" +
                                        $"&entityName={Uri.EscapeDataString(viewModel.EntityName)}" +
                                        $"&reasonRejected={Uri.EscapeDataString(RejectReasonResearchers)}";

                options.HttpMethod = "GET";
            });

            var backgroundCheckData = originalObj["backgroundCheckData"] as JObject;

            // Configuração de deserialização
            var settingsBCK = new JsonSerializerSettings
            {
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore,
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                }
            };

            var bckDataViewModel = JsonConvert.DeserializeObject<BackgroundCheckStepDataViewModel>(backgroundCheckData.ToString(), settingsBCK);

            //Pego o BCKApprovalHistory
            if (_loggedUserHelper.UserId <= 0)
                return Unauthorized();

            if (bckDataViewModel?.BCKs == null || !bckDataViewModel.BCKs.Any())
            {
                throw new InvalidOperationException("Nenhum BCK encontrado para o cliente.");
            }

            // Pegar o último BCK inserido
            var lastBck = bckDataViewModel.BCKs
                          .Where(b => b.BCKID_SN != "BCK Migrado")
                          .OrderByDescending(b => b.CreatedDate)
                          .First();

            // Monto o histórico de aprovação
            BCKApprovalHistory bckApprovalHistory = new BCKApprovalHistory();
            bckApprovalHistory.ApprovalStatusId = BCKApprovalStatusEnum.Rejected.GetHashCode();
            bckApprovalHistory.CreatedDate = DateTime.Now;
            bckApprovalHistory.UserId = _loggedUserHelper.UserId;
            bckApprovalHistory.ClientId = viewModel.ClientID;
            bckApprovalHistory.BCKId = lastBck.Id;
            bckApprovalHistory.ReasonReject = RejectReasonResearchers;

            HttpResponseMessage response;
            response = await _downstreamApiHelper.PostAsync($"api/bckApprovalHistory", bckApprovalHistory);

            return RedirectToAction(nameof(Manage));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int clientId, string RejectReason)
        {
            var json = await AllStepsData(clientId);
            var originalObj = JObject.Parse(json);

            var basicData = originalObj["basicData"] as JObject;

            // Configuração de deserialização
            var settings = new JsonSerializerSettings
            {
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore,
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                }
            };

            var viewModel = JsonConvert.DeserializeObject<ClientViewModel>(basicData.ToString(), settings);

            var clientManagementViewModel = new ClientManagementViewModel
            {
                ClientId = clientId,
                Comment = RejectReason,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now,
                ClientName = viewModel.EntityName,
                TaxId = viewModel.TaxID,
                ClientContentBefore = json,
                ClientContentAfter = "",
                UserEmail = _loggedUserHelper.Email,
                ActiveStatus = true,
                AcceptStatus = false
            };

            var response = await _downstreamApiHelper.PostAsync("api/ClientManagement", clientManagementViewModel);
            var content = await response.Content.ReadAsStringAsync();

            using var jsonDoc = JsonDocument.Parse(content);
            var root = jsonDoc.RootElement;

            var resultObj = new
            {
                success = response.IsSuccessStatusCode,
                data = root,
                statusCode = (int)response.StatusCode
            };

            var newContent = System.Text.Json.JsonSerializer.Serialize(resultObj);

            await ChangeClientStatus(clientId, ClientStatusEnum.Draft.GetHashCode());

            // Disparo de E-mail
            await _api.CallApiForUserAsync<object>("MyApi", options =>
            {
                var documentTypeDescription = ((DocumentTypeEnum)viewModel.DocumentTypeID).GetDescription();

                options.RelativePath = $"api/notification/sendrejectmail" +
                                        $"?email={Uri.EscapeDataString(viewModel.ExecutiveEmail)}" +
                                        $"&documentType={Uri.EscapeDataString(documentTypeDescription)}" +
                                        $"&taxId={Uri.EscapeDataString(viewModel.TaxID)}" +
                                        $"&entityName={Uri.EscapeDataString(viewModel.EntityName)}" +
                                        $"&reasonComments={Uri.EscapeDataString(RejectReason)}";

                options.HttpMethod = "GET";
            });

            return RedirectToAction(nameof(Manage));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reset(int clientId, string editReason, int editExecutiveId)
        {
            var json = await AllStepsData(clientId);
            var originalObj = JObject.Parse(json);

            var basicData = originalObj["basicData"] as JObject;

            // Configuração de deserialização
            var settings = new JsonSerializerSettings
            {
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore,
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                }
            };

            var viewModel = JsonConvert.DeserializeObject<ClientViewModel>(basicData.ToString(), settings);

            // 1 - Grava histórico da solicitação
            var clientManagementViewModel = new ClientManagementViewModel
            {
                ClientId = clientId,
                Comment = editReason,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now,
                ClientName = viewModel.EntityName,
                TaxId = viewModel.TaxID,
                ClientContentBefore = json,
                ClientContentAfter = "",
                UserEmail = _loggedUserHelper.Email,
                ActiveStatus = true
            };

            var response = await _downstreamApiHelper.PostAsync("api/ClientManagement", clientManagementViewModel);

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Não foi possível registrar o motivo da edição.";
                return RedirectToAction(nameof(Index));
            }

            var content = await response.Content.ReadAsStringAsync();

            using var jsonDoc = JsonDocument.Parse(content);
            var root = jsonDoc.RootElement;

            var resultObj = new
            {
                success = response.IsSuccessStatusCode,
                data = root,
                statusCode = (int)response.StatusCode
            };

            var newContent = System.Text.Json.JsonSerializer.Serialize(resultObj);

            // 2 - Associa o executivo solicitante
            await ReplaceExecutiveResponsibleAsync(clientId, editExecutiveId);

            // 3 - Retorna o status do cadastro do cliente para Rascunho
            await ChangeClientStatus(clientId, (int)ClientStatusEnum.Draft);

            // 4 - Redireciona para a página de edição
            return RedirectToAction("Edit", new { ClientId = clientId });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Fix(int clientId, string EditFixReason)
        {
            var executiveUserId = _loggedUserHelper.UserId;

            var json = await AllStepsData(clientId);
            var originalObj = JObject.Parse(json);

            var basicData = originalObj["basicData"] as JObject;

            // Configuração de deserialização
            var settings = new JsonSerializerSettings
            {
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore,
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                }
            };

            var viewModel = JsonConvert.DeserializeObject<ClientViewModel>(basicData.ToString(), settings);

            var clientManagementViewModel = new ClientManagementViewModel
            {
                ClientId = clientId,
                Comment = EditFixReason,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now,
                ClientName = viewModel.EntityName,
                TaxId = viewModel.TaxID,
                ClientContentBefore = json,
                ClientContentAfter = "",
                UserEmail = _loggedUserHelper.Email,
                ActiveStatus = true
            };

            var response = await _downstreamApiHelper.PostAsync("api/ClientManagement", clientManagementViewModel);
            var content = await response.Content.ReadAsStringAsync();

            using var jsonDoc = JsonDocument.Parse(content);
            var root = jsonDoc.RootElement;

            var resultObj = new
            {
                success = response.IsSuccessStatusCode,
                data = root,
                statusCode = (int)response.StatusCode
            };

            var newContent = System.Text.Json.JsonSerializer.Serialize(resultObj);

            ClientViewModel client = new ClientViewModel();

            // Pego o cadastro do cliente pelo clientId
            client = await _api.CallApiForUserAsync<ClientViewModel>("MyApi", options =>
            {
                options.RelativePath = $"api/client/{clientId}";
                options.HttpMethod = "GET";
            });

            // Seto a propriedade indicando que o cadastro do cliente entrou no ciclo "EM AJUSTE"
            client.isFix = true;

            // Atualizo o cadastro do cliente
            var responseUpdateClient = await _downstreamApiHelper.PutAsync($"api/Client/{client.ClientID}", client);

            var contentUpdateClient = await response.Content.ReadAsStringAsync();

            using var jsonDocUpdateClient = JsonDocument.Parse(content);
            var rootUpdateClient = jsonDocUpdateClient.RootElement;

            var resultObjUpdateClient = new
            {
                success = responseUpdateClient.IsSuccessStatusCode,
                data = rootUpdateClient,
                statusCode = (int)responseUpdateClient.StatusCode
            };

            await ReplaceExecutiveResponsibleAsync(clientId, executiveUserId);

            await ChangeClientStatus(clientId, 2);

            // Disparo de E-mail
            await _api.CallApiForUserAsync<object>("MyApi", options =>
            {
                var documentTypeDescription = ((DocumentTypeEnum)viewModel.DocumentTypeID).GetDescription();

                options.RelativePath = $"api/notification/sendfixmail?" +
                                        $"executiveName={Uri.EscapeDataString(viewModel.ExecutiveName)}" +
                                        $"&appSettingsKey={Uri.EscapeDataString("RegistrationCentral")}" +
                                        $"&documentType={Uri.EscapeDataString(documentTypeDescription)}" +
                                        $"&taxId={Uri.EscapeDataString(viewModel.TaxID)}" +
                                        $"&entityName={Uri.EscapeDataString(viewModel.EntityName)}" +
                                        $"&reasonComments={Uri.EscapeDataString(EditFixReason)}";

                options.HttpMethod = "GET";
            });

            return RedirectToAction(nameof(Manage));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateclientResponsiblePersonnelType([FromBody] JsonElement data)
        {
            int clientResponsiblePersonnelId = data.GetProperty("clientResponsiblePersonnelId").GetInt32();
            int newResponsibilityTypeId = data.GetProperty("newResponsibilityTypeId").GetInt32();

            try
            {

                var model = await _api.CallApiForUserAsync<ClientResponsiblePersonnelWithUserViewModel>("MyApi", options =>
                {
                    options.RelativePath = $"api/client/responsible-personnel/{clientResponsiblePersonnelId}";
                    options.HttpMethod = "GET";
                });

                model.ResponsibilityTypeID = newResponsibilityTypeId;

                var response = await _downstreamApiHelper.PutAsync($"api/client/{clientResponsiblePersonnelId}/responsible-personnel", model);
                var content = await response.Content.ReadAsStringAsync();

                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                var resultObj = new
                {
                    success = response.IsSuccessStatusCode,
                    data = root, 
                    statusCode = (int)response.StatusCode
                };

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

        #endregion


        #region Chamadas da API

        /// <summary>
        /// Carrega uma lista de objeto SelectListItem os status do cliente disponiveis 
        /// </summary>
        /// <returns>List<SelectListItem></returns>
        private async Task<List<SelectListItem>> LoadStatusListAsync()
        {
            var objHttpResponse = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = "api/Client/status-options"; 
                options.HttpMethod = "GET";
            });

            if (objHttpResponse.IsSuccessStatusCode)
            {
                string json = await objHttpResponse.Content.ReadAsStringAsync();
                
                List<StatusViewModel> statusList = System.Text.Json.JsonSerializer.Deserialize<List<StatusViewModel>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<StatusViewModel>();

                return statusList.Select(s => new SelectListItem
                {
                    Value = s.clientStatusID.ToString(),
                    Text = s.Name
                }).ToList();
            }

            return new List<SelectListItem>();
        }

        /// <summary>
        /// Carrega uma lista de SelectListItem os usuários que tem o perfil de Executivo
        /// </summary>
        /// <returns></returns>
        private async Task<IEnumerable<SelectListItem>> LoadExecutivesListAsync()
        {
            var users = await _api.CallApiForUserAsync<List<UserViewModel>>(
                "MyApi",
                options =>
                {
                    options.RelativePath =
                        $"api/User/GetAllByProfile/{(int)UserProfileEnum.Executivo}";
                    options.HttpMethod = "GET";
                })
                ?? new List<UserViewModel>();

            return users
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
            {
                Value = x.UserID.ToString(),
                Text = x.Name
            });
        }

        /// <summary>
        /// Carrega uma lista de objeto SelectListItem os tipos de documentos disponiveis
        /// </summary>
        /// <returns>List<SelectListItem></returns>
        private async Task<List<SelectListItem>> LoadDocumentTypeListAsync()
        {
            var objHttpResponse = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = "api/DocumentsType";
                options.HttpMethod = "GET";
            });

            if (objHttpResponse.IsSuccessStatusCode)
            {
                string json = await objHttpResponse.Content.ReadAsStringAsync();
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    var objSelectItemList = doc.RootElement
                      .EnumerateArray()
                      .Select(item => new SelectListItem
                      {
                          Value = item.GetProperty("documentTypeID").GetInt32().ToString(),
                          Text = item.GetProperty("name").GetString()
                      })
                      .ToList();

                    return objSelectItemList;

                }
            }

            return new List<SelectListItem>();
        }


        /// <summary>
        /// Carrega uma lista de objeto SelectListItem os tipos de documentos disponiveis
        /// </summary>
        /// <returns>List<SelectListItem></returns>
        private async Task<List<SelectListItem>> LoadContactTypeListAsync()
        {
            var objHttpResponse = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = "api/ContactsType/active";
                options.HttpMethod = "GET";
            });

            if (objHttpResponse.IsSuccessStatusCode)
            {
                string json = await objHttpResponse.Content.ReadAsStringAsync();
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    var objSelectItemList = doc.RootElement
                      .EnumerateArray()
                      .Select(item => new SelectListItem
                      {
                          Value = item.GetProperty("contactsTypeID").GetInt32().ToString(),
                          Text = item.GetProperty("name").GetString()
                      })
                      .OrderBy(o => o.Text).ToList();

                    return objSelectItemList;

                }
            }

            return new List<SelectListItem>();
        }

        /// <summary>
        /// Carrega uma lista de objeto SelectListItem os tipos de business
        /// </summary>
        /// <returns>List<SelectListItem></returns>
        private async Task<List<SelectListItem>> LoadBCKBusinessTypesListAsync()
        {
            var objHttpResponse = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = "api/BCKBusinessType";
                options.HttpMethod = "GET";
            });

            if (objHttpResponse.IsSuccessStatusCode)
            {
                string json = await objHttpResponse.Content.ReadAsStringAsync();
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    var objSelectItemList = doc.RootElement
                      .EnumerateArray()
                      .Select(item => new SelectListItem
                      {
                          Value = item.GetProperty("BCKBusinessTypeId").GetInt32().ToString(),
                          Text = item.GetProperty("name").GetString()
                      })
                      .ToList();

                    return objSelectItemList;

                }
            }

            return new List<SelectListItem>();
        }

        /// <summary>
        /// Carrega uma lista de objeto SelectListItem os tipos de business
        /// </summary>
        /// <returns>List<SelectListItem></returns>
        private async Task<List<SelectListItem>> LoadBCKTypesListAsync()
        {
            var objHttpResponse = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = "api/BCKType";
                options.HttpMethod = "GET";
            });

            if (objHttpResponse.IsSuccessStatusCode)
            {
                string json = await objHttpResponse.Content.ReadAsStringAsync();
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    var objSelectItemList = doc.RootElement
                      .EnumerateArray()
                      .Select(item => new SelectListItem
                      {
                          Value = item.GetProperty("BCKTypeId").GetInt32().ToString(),
                          Text = item.GetProperty("name").GetString()
                      })
                      .ToList();

                    return objSelectItemList;

                }
            }

            return new List<SelectListItem>();
        }

        private async Task<List<ClientContactViewModel>> GetClientContactList(int clientId)
        {
            var contactList = await _api.CallApiForUserAsync<List<ClientContactViewModel>>("MyApi", options =>
            {
                options.RelativePath = $"api/client/{clientId}/contacts";
                options.HttpMethod = "GET";
            });

            return contactList;

        }



        private async Task<ClientViewModel> GetClientDataInfo(int clientId)
        {
            ClientViewModel client = new ClientViewModel();
            try
            {
                client = await _api.CallApiForUserAsync<ClientViewModel>("MyApi", options =>
                {
                    options.RelativePath = $"api/client/{clientId}";
                    options.HttpMethod = "GET";
                });
            }
            catch (Exception ex)
            {
            }

            return client;
        }


        private async Task<string> AllStepsData(int clientId)
        {
            var httpResponse = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = $"/api/step/all-steps-data/{clientId}";
                options.HttpMethod = "GET";
            });

            return await httpResponse.Content.ReadAsStringAsync();

        }



        private async Task<ClientViewModel> PopulateDropdownLists(ClientViewModel clientViewModel)
        {

            var httpResponse = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = "api/client/dropdown-options";
                options.HttpMethod = "GET";
            });


            var json = await httpResponse.Content.ReadAsStringAsync();



            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                clientViewModel.CategoryList = GetSelectList(doc.RootElement, "categoryOptions");
                clientViewModel.OrganizationTypeList = GetSelectList(doc.RootElement, "organizationTypeOptions");
                clientViewModel.ClientProgramList = GetSelectList(doc.RootElement, "clientProgramOptions");
                clientViewModel.CountryList = GetSelectList(doc.RootElement, "localizationOptions");
                clientViewModel.ClientStatusList = GetSelectList(doc.RootElement, "clientStatusOptions", "clientStatusID");
                clientViewModel.BCKTypesList = GetSelectList(doc.RootElement, "bckTypeOptions");
                clientViewModel.PrivateClientCategoryList = GetSelectList(doc.RootElement, "privateClientCategoryOptions");
                clientViewModel.BCKBusinessTypesList = GetSelectList(doc.RootElement, "bckBusinessTypeOptions", valueKey: "name", textKey: "name");
                ViewBag.ResponsibilityTypeList = GetSelectList(doc.RootElement, "responsibilityTypeOptions", "responsibilityTypeID");


                string jsonString = @"
                {
                    ""segmentListOptions"": [
                        { ""id"": 1, ""name"": ""Adm. Direta"" },
                        { ""id"": 2, ""name"": ""Adm. Indireta"" },
                        { ""id"": 3, ""name"": ""Organismo Multilateral"" }
                    ]
                }";
                var docJson = JsonDocument.Parse(jsonString);
                clientViewModel.SegmentList = GetSelectList(docJson.RootElement, "segmentListOptions", "name", "name");

                jsonString = @"
                {
                    ""globalSegmentListOptions"": [
                        { ""id"": 1, ""name"": ""Local"" },
                        { ""id"": 2, ""name"": ""National"" },
                        { ""id"": 3, ""name"": ""Other"" },
                        { ""id"": 4, ""name"": ""Regional"" }
                    ]
                }";
                docJson = JsonDocument.Parse(jsonString);
                clientViewModel.GlobalSegmentList = GetSelectList(docJson.RootElement, "globalSegmentListOptions", "name", "name");

                jsonString = @"
                {
                    ""orgHierarchyListOptions"": [
                        { ""id"": 1, ""name"": ""Division"" },
                        { ""id"": 2, ""name"": ""Parent"" },
                        { ""id"": 3, ""name"": ""Subsidiary"" }
                    ]
                }";

                docJson = JsonDocument.Parse(jsonString);
                clientViewModel.OrgHierarchyList = GetSelectList(docJson.RootElement, "orgHierarchyListOptions", "name", "name");

                clientViewModel.DocumentTypeList = await LoadDocumentTypeListAsync();
                ViewBag.ContactTypes = await LoadContactTypeListAsync();

                return clientViewModel;

            }
        }

        private async Task<BCKFinalizeViewModel> PopulateBCKFinalizeDropdownLists(BCKFinalizeViewModel model)
        {
            var httpResponse = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = "api/client/dropdown-options";
                options.HttpMethod = "GET";
            });


            var json = await httpResponse.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);

            model.BCKTypesList = GetSelectList(doc.RootElement, "bckTypeOptions");

            model.BCKBusinessTypesList = GetSelectList(doc.RootElement, "bckBusinessTypeOptions", valueKey: "name", textKey: "name");

            return model;
        }

        private async void ResponsibleUserAllLCSPRemove(int clientId, int lcspUserExceptId)
        {

            try
            {
                var response = await _downstreamApiHelper.DeleteAsync($"api/client/{clientId}/responsible-personnel-lcsp/{lcspUserExceptId}");
                var content = await response.Content.ReadAsStringAsync();

                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                var resultObj = new
                {
                    success = response.IsSuccessStatusCode,
                    data = root,
                    statusCode = (int)response.StatusCode
                };

                var newContent = System.Text.Json.JsonSerializer.Serialize(resultObj);
            }
            catch (Exception ex)
            {

            }

        }


        private async Task<IActionResult> ChangeClientStatus(int clientId, int status)
        {
            var response = await _downstreamApiHelper.PutAsync($"api/Client/{clientId}/status/change-client-status?newStatusId={status}", new { });
            var content = await response.Content.ReadAsStringAsync();

            var jsonDoc = JsonDocument.Parse(content);
            var root = jsonDoc.RootElement;

            var resultObj = new
            {
                success = response.IsSuccessStatusCode,
                data = root,
                statusCode = (int)response.StatusCode
            };

            var newContent = System.Text.Json.JsonSerializer.Serialize(resultObj);

            return new ContentResult
            {
                Content = newContent,
                ContentType = "application/json",
                StatusCode = (int)response.StatusCode
            };
        }



        private async Task<IActionResult> UpdateClientManagement(ClientManagementViewModel clientManagementViewModel)
        {
            var response = await _downstreamApiHelper.PutAsync($"api/ClientManagement/{clientManagementViewModel.ClientManagementId}", clientManagementViewModel);

            var resultObj = new
            {
                success = true,
                statusCode = (int)response.StatusCode
            };

            var newContent = System.Text.Json.JsonSerializer.Serialize(resultObj);

            return new ContentResult
            {
                Content = newContent,
                ContentType = "application/json",
                StatusCode = (int)response.StatusCode
            };
        }


        private async Task<bool> AddResponsibleUserAsync(int clientId, int userId, int responsibilityTypeId)
        {
            var model = new
            {
                clientID = clientId,
                userID = userId,
                responsibilityTypeID = responsibilityTypeId,
                isActive = true,
                changedByUserID = userId
            };

            var url = $"api/Client/{clientId}/responsible-personnel";

            var response = await _downstreamApiHelper.PostAsync(url, model);

            return response.IsSuccessStatusCode;
        }

        private async Task<bool> ReplaceExecutiveResponsibleAsync(int clientId, int userId)
        {
            // Busca apenas o responsável do tipo Executivo
            var executiveResponsible = await _api.CallApiForUserAsync<ClientResponsiblePersonnelWithUserViewModel>("MyApi",
                options =>
                {
                    options.RelativePath = $"api/Client/{clientId}/executive-responsible";
                    options.HttpMethod = "GET";
                });

            // 2 - Se não existe, inclui
            if (executiveResponsible == null)
            {
                return await AddResponsibleUserAsync(
                    clientId,
                    userId,
                    (int)ResponsibleTypeEnum.Executive);
            }

            // 3 - Se já é o mesmo usuário, não faz nada
            if (executiveResponsible.UserID == userId)
            {
                return true;
            }

            // 4 - Atualiza o existente
            var model = new
            {
                clientID = clientId,
                userID = userId,
                responsibilityTypeID = (int)ResponsibleTypeEnum.Executive,
                isActive = true,
                changedByUserID = _loggedUserHelper.UserId
            };

            var response = await _downstreamApiHelper.PutAsync($"api/Client/{executiveResponsible.ClientResponsiblePersonnelID}/responsible-personnel", model);

            return response.IsSuccessStatusCode;
        }

        #endregion


        public IActionResult ClientStatusError()
        {
            return View();
        }




        public async Task<int> RegisterInCVECount()
        {
            var registerInCVECount = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = "api/Client/RegisterInCVECount";
                options.HttpMethod = "GET";
            });

            var registerInCVECountJson = await registerInCVECount.Content.ReadAsStringAsync();

            int newRegistrations = int.Parse(registerInCVECountJson);

            return newRegistrations;
        }


        public async Task<IEnumerable<ClientChartReportExportViewModel>> RegisterInCVECountExport()
        {
            var result = await _api.CallApiForUserAsync<List<ClientChartReportExportViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/Client/RegisterInCVECountExport";
                options.HttpMethod = "GET";
            });

            return result;
        }


        public async Task<int> EditInCVECount()
        {
            var editInCVECount = await _api.CallApiForUserAsync("MyApi", options =>
            {
                options.RelativePath = "api/Client/EditInCVECount";
                options.HttpMethod = "GET";
            });

            var editInCVECountJson = await editInCVECount.Content.ReadAsStringAsync();

            int profileChanges = int.Parse(editInCVECountJson);

            return profileChanges;
        }

        public async Task<IEnumerable<ClientChartReportExportViewModel>> EditInCVECountExport()
        {
            var result = await _api.CallApiForUserAsync<List<ClientChartReportExportViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/Client/EditInCVECountExport";
                options.HttpMethod = "GET";
            });

            return result;
        }


        public async Task<List<MonthlyClientActivityViewModel>> GetMonthlyClientActivities()
        {

            List<MonthlyClientActivityViewModel> MonthlyClientActivities = await _api.CallApiForUserAsync<List<MonthlyClientActivityViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/Client/GetMonthlyClientActivities";
                options.HttpMethod = "GET";
            });

            return MonthlyClientActivities;
        }



        public async Task<List<ClientStatusReportViewModel>> GetClientStatusReport()
        {

            var clientStatusReport = await _api.CallApiForUserAsync<List<ClientStatusReportViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/Client/GetClientStatusReport";
                options.HttpMethod = "GET";
            });

            return clientStatusReport;

        }


        public async Task<IEnumerable<ClientChartReportExportViewModel>> GetClientStatusReportExport()
        {
            var result = await _api.CallApiForUserAsync<List<ClientChartReportExportViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/Client/GetClientStatusReportExport";
                options.HttpMethod = "GET";
            });

            return result;
        }




        public async Task<List<ClientFinishedRangeViewModel>> GetClientFinishedRange()
        {


            var clientFinishedRange = await _api.CallApiForUserAsync<List<ClientFinishedRangeViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/Client/GetClientFinishedRange";
                options.HttpMethod = "GET";
            });

            return clientFinishedRange;

        }


        public async Task<IEnumerable<ClientChartReportExportViewModel>> GetClientFinishedRangeExport()
        {
            var result = await _api.CallApiForUserAsync<List<ClientChartReportExportViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/Client/GetClientFinishedRangeExport";
                options.HttpMethod = "GET";
            });

            return result;
        }



        public async Task<List<ClientFinishedRangeViewModel>> GetClientStatusRange()
        {


            var clientFinishedRange = await _api.CallApiForUserAsync<List<ClientFinishedRangeViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/Client/GetClientStatusRange";
                options.HttpMethod = "GET";
            });

            return clientFinishedRange;

        }


        public async Task<IEnumerable<ClientChartReportExportViewModel>> GetClientStatusRangeExport()
        {
            var result = await _api.CallApiForUserAsync<List<ClientChartReportExportViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/Client/GetClientStatusRangeExport";
                options.HttpMethod = "GET";
            });

            return result;
        }



        public async Task<IEnumerable<ClientDashboardByCCViewModel>> GetClientDashboardByCC()
        {
            var result = await _api.CallApiForUserAsync<List<ClientDashboardByCCViewModel>>("MyApi", options =>
            {
                options.RelativePath = "api/Client/GetClientDashboardByCC";
                options.HttpMethod = "GET";
            });

            return result;
        }





        //[AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ReportDashboard()
        {

            int newRegistrations = await RegisterInCVECount();
            int profileChanges = await EditInCVECount();
            List<MonthlyClientActivityViewModel> MonthlyClientActivities = await GetMonthlyClientActivities();

           // months vindo direto do banco
           var months = (MonthlyClientActivities ?? new List<MonthlyClientActivityViewModel>())
                //.Where(w => w.EditTotal > 0)
                .OrderBy(x => x.YearMonth)
                .Select(x => x.YearMonth)   // DateTime
                .ToArray();

            // labels correspondentes
            var monthLabels = months
                .Select(m => m.ToString("MMM/yyyy", new CultureInfo("pt-BR")))
                .ToList();

            var monthly = (MonthlyClientActivities ?? new List<MonthlyClientActivityViewModel>())
                // Garante ordenação cronológica por YearMonth (yyyy-MM)
                //.Where(w => w.EditTotal > 0)
                .OrderBy(x => x.YearMonth)
                .ToList();

            // 3) Monta os arrays para o gráfico

            // Se você já tem "months" (labels) definido em outro lugar e quer alinhar,
            // use a abordagem A (alinhando por YearMonth existente).
            // Se você quer derivar as labels direto da resposta, use a abordagem B.

            // --- Abordagem A: alinhar em cima de "months" já existente ---
            // Supondo: months é uma lista de strings em "yyyy-MM" (ou exibição "Jan/2025")
            // e você quer garantir counts na mesma ordem desses months.
            
            var dict = monthly.ToDictionary(m => m.YearMonth, m => m);

            var changesA = months
                .Select(m => dict.TryGetValue(m, out var row) ? row.EditSmartnetCount : 0)
                .ToList();

            var changesB = months
                .Select(m => dict.TryGetValue(m, out var row) ? row.EditCVECount : 0)
                .ToList();

            var changesTotal = months
                .Select(m => dict.TryGetValue(m, out var row) ? row.EditTotal : 0)
                .ToList();

            var newSignups = months
                .Select(m => dict.TryGetValue(m, out var row) ? row.NewCount : 0)
                .ToList();
 



            //// 2) Alterações por mês (dois tipos + total)
            //var changesA = months.Select(_ => rnd.Next(20, 65)).ToList(); // "Dados Pessoais"
            //var changesB = months.Select(_ => rnd.Next(15, 50)).ToList(); // "Endereço/Contato"
            //var changesTotal = changesA.Zip(changesB, (a, b) => a + b).ToList();

            // 3) Novos por mês (dois tipos + total)
            var newA = newSignups; // "Cadastro Web"
                                   //var newB = newSignups; // "Cadastro Importado"
                                   //var newTotal = newSignups;

            // 4) Status
            // 1) Pizza
            var clientStatusReport = await GetClientStatusReport();

            var clientFinishedRange = await GetClientFinishedRange();

            var clientStatusRange = await GetClientStatusRange();


            var rangeFinishedLabels = clientFinishedRange.Select(s => s.Range).ToList();

            var rangeFinishedCounts = clientFinishedRange
                .Select(s => s.Total)
                .ToList();



            var rangeStatusLabels = clientStatusRange.Select(s => s.Range).ToList();

            var rangeStatusCounts = clientStatusRange
                .Select(s => s.Total)
                .ToList();


            var statusLabels = clientStatusReport.Select(s => s.StatusName).ToList();

            var statusCounts = clientStatusReport
                .Select(s => s.ClientCount)
                .ToList();


            var vm = new ClientDashboardViewModel
            {
                Title = "Cadastro de Clientes - Visão",
                GeneratedAt = DateTime.Now,
                NewRegistrations = newRegistrations,
                ProfileChanges = profileChanges,

                Months = monthLabels,
                ChangesTypeA = changesA,
                ChangesTypeB = changesB,
                ChangesTotal = changesTotal,

                NewTypeA = newA,
                //NewTypeB = newB,
                //NewTotal = newTotal,

                RangeFinishedLabels = rangeFinishedLabels,
                RangeFinishedCounts = rangeFinishedCounts,


                RangeStatusLabels = rangeStatusLabels,
                RangeStatusCounts = rangeStatusCounts,

                StatusLabels = statusLabels,
                StatusCounts = statusCounts
            };

            return View(vm);

        }


        //[AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> GenerateReport(string Type)
        {

            //// EPPlus 4.x NÃO precisa de LicenseContext

            //using (var package = new ExcelPackage())
            //{
            //    var ws = package.Workbook.Worksheets.Add("Contratos");

            //    ws.Cells[1, 1].Value = "ID";
            //    ws.Cells[1, 2].Value = "Cliente";
            //    ws.Cells[1, 3].Value = "Status";
            //    ws.Cells[1, 4].Value = "Valor";
            //    ws.Cells[1, 5].Value = "Data";

            //    using (var range = ws.Cells[1, 1, 1, 5])
            //    {
            //        range.Style.Font.Bold = true;
            //        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            //        range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
            //    }

            //    var rows = new List<object[]>
            //    {
            //        new object[] { 101, "Cliente A", "Negociação", 25000, DateTime.Today.AddDays(-5) },
            //        new object[] { 102, "Cliente B", "Proposta",    31000, DateTime.Today.AddDays(-3) },
            //        new object[] { 103, "Cliente C", "Assinado",    42000, DateTime.Today.AddDays(-1) },
            //    };

            //    int r = 2;
            //    foreach (var row in rows)
            //    {
            //        ws.Cells[r, 1].Value = row[0];
            //        ws.Cells[r, 2].Value = row[1];
            //        ws.Cells[r, 3].Value = row[2];
            //        ws.Cells[r, 4].Value = row[3];
            //        ws.Cells[r, 5].Value = ((DateTime)row[4]).ToString("dd/MM/yyyy");
            //        r++;
            //    }


            //    ws.Cells.AutoFitColumns();

            //    var bytes = package.GetAsByteArray();

            //    return File(bytes,
            //        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            //        "Contratos.xlsx");


           
            

            string logoPath = Path.Combine(_env.WebRootPath, "img", "email-template-deloitte-logo.png");
            byte[] logoBytes = System.IO.File.ReadAllBytes(logoPath);

            Dictionary<string, IEnumerable<object>> sheets = new Dictionary<string, IEnumerable<object>>();

            //        Dictionary<string, IEnumerable<object>> sheets = new Dictionary<string, IEnumerable<object>>
            //{
            //    { "Novos Cadastros", registerInCVECountExport },
            //    { "Alterações em cadastros", editInCVECountExport },
            //    { "Status", getClientStatusReportExport },
            //    { "Finalizados", getClientFinishedRangeExport }

            //};

            if (Type == "NewVsChanges")
            {
                var registerInCVECountExport = await RegisterInCVECountExport();
                var editInCVECountExport = await EditInCVECountExport();

                sheets = new Dictionary<string, IEnumerable<object>>
    {
        { "Novos Cadastros", registerInCVECountExport },
        { "Alterações em cadastros", editInCVECountExport },
    };

            }
            else if (Type == "ChangesByMonth")
            {

                var editInCVECountExport = await EditInCVECountExport();
                sheets = new Dictionary<string, IEnumerable<object>>
    {
        { "Alterações em cadastros", editInCVECountExport }
    };
            }
            else if (Type == "FinishedRange")
            {

                var getClientFinishedRangeExport = await GetClientFinishedRangeExport();
                sheets = new Dictionary<string, IEnumerable<object>>
    {
                    { "Finalizados", getClientFinishedRangeExport }
                };
            }
            else if (Type == "StatusRange")
            {

                var getClientStatusRangeExport = await GetClientStatusRangeExport();
                sheets = new Dictionary<string, IEnumerable<object>>
    {
                    { "Média em cada status", getClientStatusRangeExport }
                };
            }
            else if (Type == "NewByMonth")
            {
                var registerInCVECountExport = await RegisterInCVECountExport();
      
                sheets = new Dictionary<string, IEnumerable<object>>
    {
        { "Novos Cadastros", registerInCVECountExport }
    };
            }
            else if (Type == "Status")
            {
                var getClientStatusReportExport = await GetClientStatusReportExport();

                sheets = new Dictionary<string, IEnumerable<object>>
    {
        { "Status", getClientStatusReportExport }
    };
            }

            var bytes = ExcelExporter.ExportListsToExcel(
                    sheets,
                    logoBytes,
                    "Relatório Consolidado",
                    "Portal de Clientes"
                );






            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var fileName = $"relatorio_portal_clientes_{Type}_{timestamp}.xlsx";


            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"{fileName}");
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        //[AllowAnonymous]
        public async Task<IActionResult> ManageStatus(int clientId)
        {
           return await ChangeClientStatus(clientId, ClientStatusEnum.Cadastrado.GetHashCode());
           
        }



        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ClientDashboardByCC()
        {
            //var model = new List<ClientDashboardByCCViewModel>
            //{
            //    new() { UserName = "João",   StatusId = 2, StatusName = "Em Análise",      Count = 5 },
            //    new() { UserName = "João",   StatusId = 3, StatusName = "Documentação",   Count = 8 },
            //    new() { UserName = "João",   StatusId = 4, StatusName = "Validação",      Count = 2 },

            //    new() { UserName = "Maria",  StatusId = 2, StatusName = "Em Análise",      Count = 3 },
            //    new() { UserName = "Maria",  StatusId = 5, StatusName = "Ajustes",         Count = 6 },

            //    new() { UserName = "Carlos", StatusId = 3, StatusName = "Documentação",   Count = 4 },
            //    new() { UserName = "Carlos", StatusId = 6, StatusName = "Aprovação",       Count = 7 }
            //};

            var model = await GetClientDashboardByCC();
            ClientDashboardViewModel clientDashboard = new ClientDashboardViewModel();
            clientDashboard.ClientDashboardByCC = model;

            return View(clientDashboard);
        }


        [HttpGet]
        public async Task<IActionResult> GetCurrentBckByClient(int clientId)
        {
            if (clientId <= 0)
                return BadRequest("ClientId inválido.");

            var currentBCK = await _api.CallApiForUserAsync<CurrentBckResponseViewModel>("MyApi", options =>
            {
                options.RelativePath = $"api/client/current-bck-client?clientId={clientId}";
                options.HttpMethod = "GET";
            });
                

            if (currentBCK == null || !currentBCK.Exists)
            {
                return Json(new { exists = false, bckId = 0 });
            }

            return Json(currentBCK);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FinalizeBck([FromBody] FinalizeBckRequestViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {

                await _api.CallApiForUserAsync<FinalizeBckRequestViewModel, object>("MyApi", model, options =>
                {
                    options.RelativePath = $"api/client/finalize-bck"; 
                    options.HttpMethod = "POST";
                });

                return Json(new
                {
                    success = true,
                    message = "BCK finalizado com sucesso."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao finalizar BCK");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Erro ao finalizar o BCK.",
                    detail = ex.Message
                });
            }
        }


    }
}
