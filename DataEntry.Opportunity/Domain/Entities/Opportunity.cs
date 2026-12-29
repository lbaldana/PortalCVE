
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DataEntry.Opportunity.Domain.Entities
{
    [Table("Opportunity", Schema = "Opportunity")]
    public class Opportunity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? OpportunityId { get; set; }

        public int? DocumentTypeId { get; set; }
        public string? DocumentNumber { get; set; }

        public int? OppID { get; set; } // ID da Oportunidade no Smartnet
        public string? OppDesc { get; set; } // Nome da oportunidade
        public string? OppLongDesc { get; set; } // Descrição da Oportunidade
        public int? OrgID { get; set; } // Numero do Cliente no Smarnet
        public string? OrgName { get; set; } // Nome do Cliente no Smarnet
        public int? ContactID { get; set; } // Codigo do Contato da Oportunidade
        public string? ContactName { get; set; } // Nome do Contato da Oportunidade
        public int? ReferralUserId { get; set; } // Codigo da Pessoa de Referencia da Oportunidade
        public string? ReferralUserName { get; set; } // Nome da Pessoa de Referencia da Oportunidade
        public string? ReferralUserSurname { get; set; } // Sobrenome da Pessoa de Referencia da Oportunidade
        public DateTime? OppStatusDate { get; set; } // Data do Status da Oportunidade
        public int? OppSourceID { get; set; } // Codigo da Origem da Oportunidade
        public int? IMOID { get; set; } // NÃO EXIBIR (desuso)
        public string? IMODesc { get; set; } // NÃO EXIBIR (desuso)
        public int? OppStatusID { get; set; } // Codigo do Status da Oportunidade
        public string? OppStatusDesc { get; set; } // Descrição do Status da Oportunidade
        public DateTime? CreatedDate { get; set; } // Data da Criação da Oportunidade
        public DateTime? ModifiedDate { get; set; } // Data da Modificação da Oportunidade
        public int? PercentageComplete { get; set; } // Percentual de Completude
        public int? OppChanceID { get; set; } // Codigo da Chance da Oportunidade
        public int? SLSectorID { get; set; } // Codigo do Setor
        public string? SLSectorDesc { get; set; } // Descrição do Setor
        public int? OppCode { get; set; } // NÃO EXIBIR (desuso)
        public int? CompanyTypeID { get; set; } // Tipo da Empresa
        public string? CompanyTypeDesc { get; set; } // Descrição da Empresa
        public int? OrgKeyAccountTypeID { get; set; } // NÃO EXIBIR (desuso)
        public int? Confidential { get; set; } // Indicador de confidencialidade
        public int? CurrencyID { get; set; } // Moeda da Oportunidade
        public string? OppStatusReason { get; set; } // Informações sobre o Status
        public DateTime? OppDeadlineDate { get; set; } // Data de Deadline
        public int? OppStatusDropDownReason { get; set; } // Motivo da Perda/Ganho
        public decimal? OppHoursDays { get; set; } // NÃO EXIBIR (desuso)
        public string? GlobalID { get; set; } // NÃO EXIBIR (desuso)
        public string? LocalID { get; set; } // NÃO EXIBIR (desuso)
        public int? CampaignID { get; set; } // NÃO EXIBIR (desuso)
        public bool? IsSensitiveOppFee { get; set; } // NÃO EXIBIR (desuso)
        public bool? IsSensitiveOppName { get; set; } // NÃO EXIBIR (desuso)
        public bool? IsSensitiveOppDesc { get; set; } // NÃO EXIBIR (desuso)
        public bool? IsSensitiveReasonWLA { get; set; } // NÃO EXIBIR (desuso)
        public bool? IsSensitivePrimaryClientContact { get; set; } // NÃO EXIBIR (desuso)
        public bool? IsSensitivePrimaryClientContactPosition { get; set; } // NÃO EXIBIR (desuso)
        public bool? IsSensitiveServiceLine { get; set; } // NÃO EXIBIR (desuso)
        public int? OppExpectedRisk { get; set; } // Tipo de Risco esperado
        public int? OppEvaluationType { get; set; } // Tipo de Avaliação
        public string? OppBIDNumber { get; set; } // Numero da Proposta
        public int? OppModalityID { get; set; } // Modalidade da Oportunidade
        public int? mi { get; set; } // Tipo da Modalidade
        public int? ParentOppID { get; set; } // Identificador da Oportunidade Pai
        public string? OppClientDepartment { get; set; } // NÃO EXIBIR (desuso)
        public string? OppExecutionSite { get; set; } // NÃO EXIBIR (desuso)
        public bool? MSAIsFrameworkAgreement { get; set; } // Identificador de uso de Acordo de Framework
        public string? MSAType { get; set; } // Tipo de Framework
        public decimal? MSAAmount { get; set; } // Total de Framework
        public DateTime? MSAStartDate { get; set; } // Data de Inicio Framework
        public DateTime? MSACloseDate { get; set; } // Data de fim Framework
        public string? OpportunityIDJupiter { get; set; } // Codigo da Oportunidade no Jupiter
        public string? OpportunityGUID { get; set; } // Codigo GUID da Oportunidade no Jupiter

        public string? Engagement { get; set; }

        public string? EngagementProjectName { get; set; }


        //public int? Id { get; set; }

        //public string? OpportunityName { get; set; }
        //public string? OpportunityDescription { get; set; }
        //public string? OpportunityCRMId { get; set; }
        //public string? BidNumber { get; set; }
        //public string? Modality { get; set; }
        //public string? OpportunityStatus { get; set; }
        //public string? CompletionPercentage { get; set; }
        //public DateTime? EstimatedStartDate { get; set; }
        //public string? OpportunityScope { get; set; }
        //public string? FlowManager { get; set; }
        //public string? ParentOpportunityCRMId { get; set; }
        //public string? Currency { get; set; }
        //public string? Type { get; set; }
        //public string? ClosingChance { get; set; }
        //public DateTime? ExpectedClosingDate { get; set; }
        //public DateTime? PlannedCompletionDate { get; set; }

        //public virtual OpportunityClientData? ClientData { get; set; }

        //public virtual OpportunityDetails? Details { get; set; }

        //public virtual OpportunityHoursForecast? HoursForecast { get; set; }

        //public virtual OpportunityManagementData? ManagementData { get; set; }

        //public virtual OpportunityScope? Scope { get; set; }

    }

}