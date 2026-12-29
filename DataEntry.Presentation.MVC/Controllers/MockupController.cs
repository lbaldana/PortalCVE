using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using DataEntry.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class MockupController : Controller
    {
        private readonly IStringLocalizer<SharedResources> _localizer;

        private readonly IWebHostEnvironment _env;


        public MockupController(IStringLocalizer<SharedResources> localizer, IWebHostEnvironment env)
        {
            _localizer = localizer;
            _env = env;
        }

        public IActionResult Index()
        {
            var message = _localizer["WelcomeMessage"];
            ViewData["Message"] = message;
            return View();
        }

        [AllowAnonymous]
        public IActionResult Resumo()
        {
            // Simula o JSON vindo do backend (você vai substituir por seu JSON real)
            string json = @"
        {
          'basicData': {
            'orgName': 'Empresa XYZ',
            'entityName': 'XYZ Ltda.',
            'taxID': '12.345.678/0001-90',
            'documentNumber': '1234567890',
            'organizationTypeName': 'Sociedade Limitada',
            'categoryName': 'Cliente Premium',
            'clientStatus': 1,
            'city': 'São Paulo',
            'state': 'SP',
            'postalCode': '01000-000',
            'address': 'Rua das Flores, 123'
          },
          'contactsData': [
            {
              'contactTypeName': 'Email',
              'contactValue': 'contato@xyz.com',
              'description': 'Principal',
              'isPrimary': true
            },
            {
              'contactTypeName': 'Telefone',
              'contactValue': '(11) 99999-9999',
              'description': 'Comercial',
              'isPrimary': false
            }
          ],
          'executivesData': [
            {
              'firstName': 'João',
              'lastName': 'Silva',
              'description': 'Diretor',
              'contacts': [
                {
                  'contactTypeName': 'Email',
                  'contactValue': 'joao.silva@xyz.com'
                },
                {
                  'contactTypeName': 'Telefone',
                  'contactValue': '(11) 98888-8888'
                }
              ]
            }
          ],
          'responsiblePersonnelData': [
            {
              'userName': 'Maria Souza',
              'userEmail': 'maria.souza@xyz.com',
              'userFunction': 'Gerente de Contas',
              'userArea': 'Comercial'
            }
          ]
        }";

            // Desserializa para JObject
            JObject model = JObject.Parse(json);

            // Passa JObject para View
            return View(model);
        }





        // GET: /Opportunities/ParentBoard/{parentAccountId}
        [HttpGet]
        public IActionResult ParentBoard(Guid? parentAccountId, Guid? opportunityId, OpportunityStage? stageFilter, OpportunityStatus? statusFilter)
        {
            var mock = BuildMockData();

            if (!parentAccountId.HasValue && opportunityId.HasValue)
            {
                var opp = mock.FirstOrDefault(o => o.OpportunityId == opportunityId.Value);
                if (opp != null) parentAccountId = opp.ParentAccountId;
            }
            if (!parentAccountId.HasValue)
                return BadRequest("Missing parentAccountId or opportunityId");

            var groupItems = mock.Where(o => o.ParentAccountId == parentAccountId.Value).ToList();
            if (!groupItems.Any())
                return NotFound("No opportunities for the given parent account");

            var vm = new OpportunityBoardVm
            {
                Group = new OpportunityGroupVm
                {
                    ParentAccountId = parentAccountId.Value,
                    ParentAccountName = groupItems.First().ParentAccountName,
                    Opportunities = groupItems
                },
                StageFilter = stageFilter,
                StatusFilter = statusFilter
            };

            return View("ParentBoard", vm);
        }

        // GET: /Opportunities/DetailsWithSidebar/{id}
        [HttpGet]
        public IActionResult DetailsWithSidebar(Guid id)
        {
            var mock = BuildMockData();
            var selected = mock.FirstOrDefault(o => o.OpportunityId == id);
            if (selected == null) return NotFound();

            var parentId = selected.ParentAccountId;
            var parentOpp = mock.FirstOrDefault(o => o.ParentAccountId == parentId && !o.IsChild);
            if (parentOpp == null)
            {
                // Fallback synthetic parent summary if no explicit parent opportunity exists
                parentOpp = new OpportunityItemVm
                {
                    OpportunityId = Guid.NewGuid(),
                    Title = "Parent Summary",
                    Amount = mock.Where(o => o.ParentAccountId == parentId).Sum(o => o.Amount),
                    ProbabilityPercent = 0,
                    Stage = OpportunityStage.Qualification,
                    Status = OpportunityStatus.Open,
                    AccountId = parentId,
                    AccountName = selected.ParentAccountName,
                    IsChild = false,
                    ParentAccountId = parentId,
                    ParentAccountName = selected.ParentAccountName
                };
            }

            var children = mock.Where(o => o.ParentAccountId == parentId && o.IsChild).ToList();

            var vm = new DetailsWithSidebarVm
            {
                SelectedOpportunityId = id,
                Parent = parentOpp,
                Children = children
            };

            return View("DetailsWithSidebar", vm);
        }

        // AJAX: partial for details
        [HttpGet]
        public IActionResult DetailsPartial(Guid id)
        {
            var mock = BuildMockData();
            var opp = mock.FirstOrDefault(o => o.OpportunityId == id);
            if (opp == null) return NotFound("Opportunity not found");
            return PartialView("_OpportunityDetailsPartial", opp);
        }

        // --------------------------------------------------------------
        // Mock data block (replace with your data source in production)
        // --------------------------------------------------------------
        private List<OpportunityItemVm> BuildMockData()
        {
            var parentId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var childAId = Guid.Parse("22222222-2222-2222-2222-222222222222");
            var childBId = Guid.Parse("33333333-3333-3333-3333-333333333333");

            return new List<OpportunityItemVm>
            {
                // explicit parent-level opportunity
                new OpportunityItemVm {
                    OpportunityId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"),
                    Title = "Suporte Premium (Pai)",
                    Amount = 90000m,
                    ProbabilityPercent = 100,
                    CloseDate = DateTime.Today.AddDays(-5),
                    Stage = OpportunityStage.Won,
                    Status = OpportunityStatus.ClosedWon,
                    AccountId = parentId,
                    AccountName = "Cliente Pai XPTO",
                    IsChild = false,
                    ParentAccountId = parentId,
                    ParentAccountName = "Cliente Pai XPTO"
                },
                new OpportunityItemVm {
                    OpportunityId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2"),
                    Title = "Infra Upgrade FY25",
                    Amount = 350000m,
                    ProbabilityPercent = 60,
                    CloseDate = DateTime.Today.AddDays(30),
                    Stage = OpportunityStage.Negotiation,
                    Status = OpportunityStatus.Open,
                    AccountId = childAId,
                    AccountName = "Cliente Filho A",
                    IsChild = true,
                    ParentAccountId = parentId,
                    ParentAccountName = "Cliente Pai XPTO"
                },
                new OpportunityItemVm {
                    OpportunityId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3"),
                    Title = "Licenças M365 E5",
                    Amount = 180000m,
                    ProbabilityPercent = 80,
                    CloseDate = DateTime.Today.AddDays(10),
                    Stage = OpportunityStage.Proposal,
                    Status = OpportunityStatus.Open,
                    AccountId = childAId,
                    AccountName = "Cliente Filho A",
                    IsChild = true,
                    ParentAccountId = parentId,
                    ParentAccountName = "Cliente Pai XPTO"
                },
                new OpportunityItemVm {
                    OpportunityId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa4"),
                    Title = "Serviços Gerenciados",
                    Amount = 420000m,
                    ProbabilityPercent = 45,
                    CloseDate = DateTime.Today.AddDays(60),
                    Stage = OpportunityStage.Qualification,
                    Status = OpportunityStatus.OnHold,
                    AccountId = childBId,
                    AccountName = "Cliente Filho B",
                    IsChild = true,
                    ParentAccountId = parentId,
                    ParentAccountName = "Cliente Pai XPTO"
                },
                new OpportunityItemVm {
                    OpportunityId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa5"),
                    Title = "Projeto de Migração",
                    Amount = 150000m,
                    ProbabilityPercent = 0,
                    CloseDate = DateTime.Today.AddDays(-15),
                    Stage = OpportunityStage.Lost,
                    Status = OpportunityStatus.ClosedLost,
                    AccountId = childBId,
                    AccountName = "Cliente Filho B",
                    IsChild = true,
                    ParentAccountId = parentId,
                    ParentAccountName = "Cliente Pai XPTO"
                }
            };
        }



        [AllowAnonymous]
        [HttpGet]
        public IActionResult ClientDashboard()
        {
            //// Mocked domain base
            //// Status: "Lead", "Qualificado", "Proposta", "Negociação", "Aguardando Assinatura", "Assinado", "Perdido"
            //var rnd = new Random(42);

            //// Mock status distribution (counts)
            //var statusLabels = new[] {
            //    "Lead", "Qualificado", "Proposta", "Negociação", "Aguardando Assinatura", "Assinado", "Perdido"
            //};
            //var statusCounts = new List<int> { 40, 32, 22, 15, 8, 18, 10 };

            //// KPIs calculation
            //int openContracts = 0;
            //// Open statuses considered in pipeline
            //var openStatus = new HashSet<string>(new[] { "Lead", "Qualificado", "Proposta", "Negociação", "Aguardando Assinatura" });
            //for (int i = 0; i < statusLabels.Length; i++)
            //{
            //    if (openStatus.Contains(statusLabels[i])) openContracts += statusCounts[i];
            //}
            //int wonContracts = statusCounts[Array.IndexOf(statusLabels, "Assinado")];
            //int lostContracts = statusCounts[Array.IndexOf(statusLabels, "Perdido")];

            //// Mock values
            //decimal pipelineValue = 0m;
            //// gera um valor médio por status aberto
            //var avgByStatus = new Dictionary<string, decimal>
            //{
            //    ["Lead"] = 12000m,
            //    ["Qualificado"] = 18000m,
            //    ["Proposta"] = 25000m,
            //    ["Negociação"] = 30000m,
            //    ["Aguardando Assinatura"] = 35000m
            //};
            //for (int i = 0; i < statusLabels.Length; i++)
            //{
            //    if (openStatus.Contains(statusLabels[i]))
            //        pipelineValue += statusCounts[i] * avgByStatus[statusLabels[i]];
            //}

            //// Avg ticket (won)
            //// mock: suponha 18 contratos assinados com média 28k
            //decimal avgTicket = 28000m;

            //// Win rate
            //decimal winRate = 0m;
            //if ((wonContracts + lostContracts) > 0)
            //    winRate = (decimal)wonContracts / (wonContracts + lostContracts) * 100m;

            //// Owners (bar) - soma de valores em aberto por vendedor
            //var owners = new[] { "Ana", "Bruno", "Carla", "Diego", "Elisa" };
            //var ownerOpenValues = new List<decimal>();
            //foreach (var _ in owners)
            //{
            //    // mock: cada vendedor carrega entre 120k e 420k em aberto
            //    ownerOpenValues.Add(rnd.Next(120, 420) * 1000m);
            //}

            //// Monthly series (last 6 months)
            //var months = Enumerable.Range(0, 6)
            //                       .Select(i => DateTime.Now.AddMonths(-5 + i))
            //                       .ToArray();

            //var monthlyLabels = months.Select(m => m.ToString("MMM", new CultureInfo("pt-BR")))
            //                          .ToList();

            //// mock: ganhos por mês 80k–180k; abertos 100k–220k
            //var monthlyWon = months.Select(_ => (decimal)rnd.Next(80, 180) * 1000m).ToList();
            //var monthlyOpen = months.Select(_ => (decimal)rnd.Next(100, 220) * 1000m).ToList();

            //// Funnel (counts por etapa)
            //var stageLabels = new[] { "Lead", "Qualificado", "Proposta", "Negociação", "Fechado" };
            //var stageCounts = new List<int> { 120, 84, 52, 30, 18 }; // decrescente (efeito funnel)

            //var vm = new MockupContractsDashboardViewModel
            //{
            //    Title = "Dashboard de Contratações (Serviços)",
            //    GeneratedAt = DateTime.Now,

            //    OpenContracts = openContracts,
            //    WonContracts = wonContracts,
            //    LostContracts = lostContracts,
            //    PipelineValue = pipelineValue,
            //    AvgTicket = avgTicket,
            //    WinRate = Math.Round(winRate, 1),

            //    StatusLabels = statusLabels.ToList(),
            //    StatusCounts = statusCounts,

            //    OwnerLabels = owners.ToList(),
            //    OwnerOpenValues = ownerOpenValues,

            //    MonthlyLabels = monthlyLabels,
            //    MonthlyWonValues = monthlyWon,
            //    MonthlyOpenValues = monthlyOpen,

            //    StageLabels = stageLabels.ToList(),
            //    StageCounts = stageCounts
            //};

            //return View(vm);




            var rnd = new Random(42);

            // Últimos 6 meses (rótulos em pt-BR)
            var months = Enumerable.Range(0, 6)
                .Select(i => DateTime.Now.AddMonths(-5 + i))
                .ToArray();

            var monthLabels = months
                .Select(m => m.ToString("MMM", new CultureInfo("pt-BR")))
                .ToList();

            // 1) Pizza
            int newRegistrations = 320;
            int profileChanges = 210;

            // 2) Alterações por mês (dois tipos + total)
            var changesA = months.Select(_ => rnd.Next(20, 65)).ToList(); // "Dados Pessoais"
            var changesB = months.Select(_ => rnd.Next(15, 50)).ToList(); // "Endereço/Contato"
            var changesTotal = changesA.Zip(changesB, (a, b) => a + b).ToList();

            // 3) Novos por mês (dois tipos + total)
            var newA = months.Select(_ => rnd.Next(30, 80)).ToList(); // "Cadastro Web"
            var newB = months.Select(_ => rnd.Next(10, 40)).ToList(); // "Cadastro Importado"
            var newTotal = newA.Zip(newB, (a, b) => a + b).ToList();

            // 4) Status
            var statusLabels = new[] { "Ativo", "Pendente", "Incompleto", "Bloqueado" }.ToList();
            var statusCounts = new List<int> { 540, 120, 60, 25 };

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
                NewTypeB = newB,
                NewTotal = newTotal,

                StatusLabels = statusLabels,
                StatusCounts = statusCounts
            };

            return View(vm);

        }

        public class Pedido
        {
            public int Id { get; set; }
            public string Cliente { get; set; }
            public DateTime Data { get; set; }
            public decimal Total { get; set; }
        }

        public class Cliente
        {
            public string Nome { get; set; }
            public string Email { get; set; }
            public DateTime? Cadastro { get; set; }
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult GenerateExcel()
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



            var pedidos = new List<Pedido>
    {
        new Pedido{ Id = 1, Cliente = "ACME", Data = DateTime.Now.AddDays(-2), Total = 1234.56m },
        new Pedido{ Id = 2, Cliente = "Globex", Data = DateTime.Now.AddDays(-1), Total = 987.65m }
    };

            var clientes = new List<Cliente>
    {
        new Cliente{ Nome = "Maria", Email = "maria@dominio.com", Cadastro = DateTime.Now.AddMonths(-3) },
        new Cliente{ Nome = "João",  Email = "joao@dominio.com",  Cadastro = null }
    };

            string logoPath = Path.Combine(_env.WebRootPath, "img", "email-template-deloitte-logo.png");
            byte[] logoBytes = System.IO.File.ReadAllBytes(logoPath);


            var sheets = new Dictionary<string, IEnumerable<object>>
    {
        { "Pedidos", pedidos },
        { "Clientes", clientes }
    };

            var bytes = ExcelExporter.ExportListsToExcel(
                sheets,
                logoBytes,
                "Relatório Consolidado",
                "Portal de Clientes"
            );

            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Contratos.xlsx");
        }
    }
}




