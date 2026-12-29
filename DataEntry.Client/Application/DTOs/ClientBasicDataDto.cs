using System.ComponentModel.DataAnnotations;
using DataEntry.Client.Domain.Enums;

namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para criação de cliente com dados básicos essenciais
    /// </summary>
    public class ClientBasicDataDto
    {
        /// <summary>
        /// ID do cliente (apenas para retorno)
        /// </summary>
        public int? ClientID { get; set; }

        /// <summary>
        /// Nome da organização
        /// </summary>
        [Required(ErrorMessage = "Nome da organização é obrigatório")]
        [StringLength(200, ErrorMessage = "Nome da organização deve ter no máximo 200 caracteres")]
        public string OrgName { get; set; } = string.Empty;

        /// <summary>
        /// Nome da entidade
        /// </summary>
        [StringLength(200, ErrorMessage = "Nome da entidade deve ter no máximo 200 caracteres")]
        public string? EntityName { get; set; }

        /// <summary>
        /// TaxID (CNPJ/CPF)
        /// </summary>
        [Required(ErrorMessage = "TaxID é obrigatório")]
        [StringLength(18, ErrorMessage = "TaxID deve ter no máximo 18 caracteres")]
        public string TaxID { get; set; } = string.Empty;

        /// <summary>
        /// Número do documento
        /// </summary>
        [StringLength(50, ErrorMessage = "Número do documento deve ter no máximo 50 caracteres")]
        public string? DocumentNumber { get; set; }

        /// <summary>
        /// Tipo de documento (CNPJ, CPF, etc.)
        /// </summary>
        public int DocumentTypeID { get; set; }

        /// <summary>
        /// Número de registro da organização
        /// </summary>
        public string? OrgRegNumber { get; set; }


        /// <summary>
        /// Indústria primária
        /// </summary>
        [StringLength(100, ErrorMessage = "Indústria primária deve ter no máximo 100 caracteres")]
        public string? PrimaryIndustry { get; set; }

        /// <summary>
        /// Endereço
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Cidade
        /// </summary>
        public string? City { get; set; }

        /// <summary>
        /// Estado
        /// </summary>
        public string? State { get; set; }

        public string? StateName { get; set; }

        /// <summary>
        /// Código postal
        /// </summary>
        public string? PostalCode { get; set; }

        

        /// <summary>
        /// Nomes abreviados
        /// </summary>
        public string? AbbreviatedNames { get; set; }

        

        
        /// <summary>
        /// Descrição da organização
        /// </summary>
        [StringLength(500, ErrorMessage = "Descrição deve ter no máximo 500 caracteres")]
        public string? Description { get; set; }


        /// <summary>
        /// Designação da entidade
        /// </summary>
        [StringLength(100, ErrorMessage = "Designação da entidade deve ter no máximo 100 caracteres")]
        public string? EntityDesignation { get; set; }

        
        /// <summary>
        /// Tipo de Organização
        /// </summary>
        public int? OrganizationTypeID { get; set; }


        public string OrganizationTypeName { get; set; }

        /// <summary>
        /// Categoria de cliente
        /// </summary>
        public int? CategoryID { get; set; }


        public string CategoryName { get; set; }

        public string? ClientProgramName { get; set; }

        public string? LCSPName { get; set; }

        public string? LCSPEmail { get; set; }

        public int? ExecutiveUserID { get; set; }

        public string? ExecutiveName { get; set; }

        public string? ExecutiveEmail { get; set; }

        public string? ExecutiveArea { get; set; }

        /// <summary>
        /// Status do cliente
        /// </summary>
        public int? StatusID { get; set; }


        public string BusinessUnit { get; set; }

        public string? Segment { get; set; }

        public string GlobalSegment { get; set; }


        
        /// <summary>
        /// Status do cliente (apenas para retorno)
        /// </summary>
        public ClientStatusEnum? ClientStatus { get; set; }
        public string? Group { get;  set; }

        public int? GroupID { get; set; }
        public string? Number { get;  set; }
        public string? Street2 { get;  set; }
        public string? District { get;  set; }
        public string? Region { get;  set; }
        //public string? Phone { get;  set; }
        //public string? Fax { get;  set; }
        //public string? PrimaryIndustryCode { get;  set; }

        public string? CodigoCNAE { get; set; }

        //public string? WebSite { get;  set; }
        public string? OrgHierarchy { get;  set; }
        public string? Situation { get;  set; }
        public bool? DeloittePrivateClientIndicator { get;  set; }

        public int? CountryID { get; set; }
        public string? CountryName { get; set; }
        public string? CountryPrefix { get; set; }

        public string? Sector { get; set; }
        public string? SubSector { get; set; }
        public int? ClientProgramID { get; set; }
        public string? ControllerDescription { get; set; }

        public int? ParentEntityID { get; set; }

        public bool? IsGlobalController { get; set; }
        public int? PrivateClientCategoryID { get; set; }

        public string? OrgId { get; set; }

        /// <summary>
        /// Indica o ID do usuário da Central de Cadastro que está Responsável pela conta
        /// </summary>
        public int? RegistrationCenterUserID { get; set; }

        /// <summary>
        /// Indica o Nome do usuário da Central de Cadastro que está Responsável pela conta
        /// </summary>
        public string? RegistrationCenterUserName { get; set; }

        /// <summary>
        /// Indica o Email do usuário da Central de Cadastro que está Responsável pela conta
        /// </summary>
        public string? RegistrationCenterUserEmail { get; set; }

        /// <summary>
        /// Indica se a conta do cliente está em ajuste
        /// </summary>
        public bool? isFix { get; set; }


        public string? FlagJaExisteJupiter { get; set; }

        public string? GMDM_ID { get; set; }

        public bool? UrgentBilling { get; set; }

        public DateTime? PortalRequestDate { get; set; }

        public DateTime? PortalModifiedDate { get; set; }

        public int? PortalModifiedUserId { get; set; }

    }
}
