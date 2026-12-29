using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class OpportunityViewModel
    {

        public int? OpportunityId { get; set; }

        [Display(Name = "DocumentTypeID", Description = "DocumentTypeIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int? DocumentTypeId { get; set; }

        [Display(Name = "DocumentNumber", Description = "DocumentNumberDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? DocumentNumber { get; set; }


        // Identificadores principais
        [Display(Name = "OppID", Description = "ID da Oportunidade no Smartnet", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int? OppID { get; set; }

        [Display(Name = "OpportunityIDJupiter", Description = "Código da Oportunidade no Jupiter", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? OpportunityIDJupiter { get; set; }

        [Display(Name = "OpportunityGUID", Description = "GUID da Oportunidade", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? OpportunityGUID { get; set; }

        // Dados gerais
        [Display(Name = "OppDesc", Description = "Nome da Oportunidade", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? OppDesc { get; set; }

        [Display(Name = "OppLongDesc", Description = "Descrição da Oportunidade", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? OppLongDesc { get; set; }

        [Display(Name = "OppStatusDate", Description = "Data do Status", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public DateTime? OppStatusDate { get; set; }

        [Display(Name = "OppSourceID", Description = "Código da Origem", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public byte? OppSourceID { get; set; }

        [Display(Name = "OppStatusID", Description = "Código do Status", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public byte? OppStatusID { get; set; }

        [Display(Name = "OppStatusDesc", Description = "Descrição do Status", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? OppStatusDesc { get; set; }

        [Display(Name = "CreatedDate", Description = "Data de Criação", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public DateTime? CreatedDate { get; set; }

        [Display(Name = "ModifiedDate", Description = "Data de Modificação", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public DateTime? ModifiedDate { get; set; }

        [Display(Name = "PercentageComplete", Description = "Percentual de Completude", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public byte? PercentageComplete { get; set; }

        [Display(Name = "OppChanceID", Description = "Chance de Fechamento", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public byte? OppChanceID { get; set; }
        public List<SelectListItem> OppChanceList { get; set; } = new();

        [Display(Name = "SLSectorID", Description = "Código do Setor", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public short? SLSectorID { get; set; }

        [Display(Name = "SLSectorDesc", Description = "Descrição do Setor", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? SLSectorDesc { get; set; }

        [Display(Name = "CompanyTypeID", Description = "Tipo da Empresa", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public byte? CompanyTypeID { get; set; }

        [Display(Name = "CompanyTypeDesc", Description = "Descrição da Empresa", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? CompanyTypeDesc { get; set; }

        [Display(Name = "Confidential", Description = "Indicador de Confidencialidade", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public byte? Confidential { get; set; }

        [Display(Name = "CurrencyID", Description = "Moeda", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int? CurrencyID { get; set; }
        public List<SelectListItem> CurrencyList { get; set; } = new();

        [Display(Name = "OppStatusReason", Description = "Informações sobre o Status", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? OppStatusReason { get; set; }

        [Display(Name = "OppDeadlineDate", Description = "Data de Deadline", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public DateTime? OppDeadlineDate { get; set; }

        [Display(Name = "OppStatusDropDownReason", Description = "Motivo da Perda/Ganho", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int? OppStatusDropDownReason { get; set; }

        [Display(Name = "OppExpectedRisk", Description = "Tipo de Risco Esperado", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public byte? OppExpectedRisk { get; set; }

        [Display(Name = "OppEvaluationType", Description = "Tipo de Avaliação", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public byte? OppEvaluationType { get; set; }

        [Display(Name = "OppBIDNumber", Description = "Número da Proposta", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? OppBIDNumber { get; set; }

        [Display(Name = "OppModalityID", Description = "Modalidade da Oportunidade", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public byte? OppModalityID { get; set; }
        public List<SelectListItem> OppModalityList { get; set; } = new();

        [Display(Name = "OppModalityTypeID", Description = "Tipo da Modalidade", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public byte? OppModalityTypeID { get; set; }

        [Display(Name = "ParentOppID", Description = "Oportunidade Pai", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int? ParentOppID { get; set; }

        // Framework
        [Display(Name = "MSAIsFrameworkAgreement", Description = "Usa Acordo de Framework?", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public bool? MSAIsFrameworkAgreement { get; set; }

        [Display(Name = "MSAType", Description = "Tipo de Framework", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? MSAType { get; set; }

        [Display(Name = "MSAAmount", Description = "Valor do Framework", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public decimal? MSAAmount { get; set; }

        [Display(Name = "MSAStartDate", Description = "Data de Início do Framework", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public DateTime? MSAStartDate { get; set; }

        [Display(Name = "MSACloseDate", Description = "Data de Fim do Framework", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public DateTime? MSACloseDate { get; set; }

        // Dados do Cliente
        [Display(Name = "OrgID", Description = "Número do Cliente", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int? OrgID { get; set; }

        [Display(Name = "OrgName", Description = "Nome do Cliente", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? OrgName { get; set; }

        [Display(Name = "ContactID", Description = "Código do Contato", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int? ContactID { get; set; }

        [Display(Name = "ContactName", Description = "Nome do Contato", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? ContactName { get; set; }

        // Dados de Gestão
        [Display(Name = "ReferralUserId", Description = "Código da Pessoa de Referência", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int? ReferralUserId { get; set; }

        [Display(Name = "ReferralUserName", Description = "Pessoa de Referência", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? ReferralUserName { get; set; }

        [Display(Name = "ReferralUserSurname", Description = "Sobrenome da Referência", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? ReferralUserSurname { get; set; }



        public string? Engagement { get; set; }

        public string? EngagementProjectName { get; set; }
    }
}
