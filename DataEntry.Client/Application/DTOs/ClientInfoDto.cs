using DataEntry.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.ValueObjects;

namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO simplificado para dados do cliente - apenas campos essenciais
    /// </summary>
    public class ClientInfoDto
    {
        // ===== CHAVE PRIMÁRIA =====
        public int ClientID { get; set; }
        public int? OrgID { get; set; }

        // ===== DADOS BÁSICOS DO CLIENTE =====
        public string OrgName { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string TaxID { get; set; } = string.Empty;
        public string DocumentNumber { get; set; } = string.Empty;
        public string? OrgRegNumber { get; set; } = string.Empty;
        public string PrimaryIndustry { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsOriginal { get; set; }
               

        // ===== DADOS ADICIONAIS =====
        public string? Description { get; set; } = string.Empty;
        public string? EntityDesignation { get; set; } = string.Empty;
        public int? NumberOfEmployees { get; set; }

        // ===== ENDEREÇO =====
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string StateName { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;

        // ===== STATUS =====
        public int? StatusID { get; set; }
        public ClientStatusDto? ClientStatus { get; set; }

        // ===== IDENTIFICADORES =====
        public string? DGMFId { get; set; } = string.Empty;
        public string? LocalID { get; set; } = string.Empty;
        public string? GlobalID { get; set; } = string.Empty;

        //// ===== BCKs =====
        public List<BCKDto>? BCKs { get; set; } = new();

        public int? CurrentBCKID { get; set; }

        public BCKDto? CurrentBCK { get; set; }

        public BCKDto? BCK { get; set; } = new();

        // ===== CONTATOS =====
        public List<ClientContactDto> Contacts { get; set; } = new();

        // ===== PESSOAS DO BCK =====
        public List<BCKPersonDto> BCKPeople { get; set; } = new();

        // ===== ENTIDADES AUXILIARES =====
        /// <summary>
        /// Programa do cliente
        /// </summary>
        public ClientProgramDto? ClientProgram { get; set; }

        /// <summary>
        /// Categoria de cliente privado
        /// </summary>
        public PrivateClientCategoryDto? PrivateClientCategory { get; set; }

        ///// <summary>
        ///// País/localização
        ///// </summary>
        public CountrySAPDto? Country { get; set; }

        /// <summary>
        /// Tipo de organização
        /// </summary>
        public OrganizationTypeDto? OrganizationType { get; set; }

        /// <summary>
        /// Categoria
        /// </summary>
        public CategoryDto? Category { get; set; }

        // ===== AUDITORIA =====
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        // ===== CAMPOS COMPUTADOS =====
        public int DocumentTypeID { get; set; }
        public string SmartNetID { get; set; } = string.Empty;
        public string JupiterID { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        // ===== INFORMAÇÕES DE MODIFICAÇÃO DO USUÁRIO =====
        /// <summary>
        /// ID do usuário que modificou o cliente
        /// </summary>
        public int? ChangedByUserID { get; set; }

        /// <summary>
        /// Nome do usuário que modificou o cliente
        /// </summary>
        public string? ChangedByUserName { get; set; }

        /// <summary>
        /// Email do usuário que modificou o cliente
        /// </summary>
        public string? ChangedByUserEmail { get; set; }

        /// <summary>
        /// Data da última modificação pelo usuário
        /// </summary>
        public DateTime? LastModifiedByUser { get; set; }

        // ===== PESSOAS RESPONSÁVEIS PELO CLIENTE =====
        /// <summary>
        /// Lista de pessoas responsáveis pelo cliente (LCSP, Partner, Ownership, etc.)
        /// </summary>
        public List<ClientResponsiblePersonnelDto> ResponsiblePersonnel { get; set; } = new();


        public string? AbbreviatedNames { get; set; }
        public string? AccessType { get; set; }
        public string? AccountType { get; set; }
        public int? CategoryID { get; set; }
        public string? ClassificationDescription { get; set; }
        public int? ClientProgramID { get; set; }
        public string? ControllerDescription { get; set; }
        public int? CountryID { get; set; }
        public string? EntityRole { get; set; }
        public string? ExtendedOwnership { get; set; }
        public string? GupClientGroup { get; set; }
        public bool? HasHadOtherNamesInLastThreeYears { get; set; }
        public bool? IsGlobalController { get; set; }
        public bool? IsPubliclyListedOrTraded { get; set; }
        public string? LCSPName { get; set; }
        public string? LCSPEmail { get; set; }
        public int? ExecutiveUserID { get; set; }
        public string? ExecutiveName { get; set; }
        public string? ExecutiveEmail { get; set; }
        public string? ExecutiveArea { get; set; }

        public string? LocalLanguageName { get; set; }
        public int? MemberFirmClientId { get; set; }
        public int? OrganizationTypeID { get; set; }
        public string? OtherNamesLastYears { get; set; }
        public decimal? OwnershipPercentage { get; set; }
        public int? ParentEntityID { get; set; }
        public int? PrivateClientCategoryID { get; set; }
        public string? PubliclyListedOrTraded { get; set; }
        public string? Sector { get; set; }
        public string? SellTo { get; set; }
        public string? SicName { get; set; }
        public string? SubSector { get; set; }
        public string? SwiftClientId { get; set; }

        public string? BusinessUnit { get; set; }
        public string? CategoryName { get; set; }
        public string? ClientProgramName { get; set; }
        public string? CountryName { get; set; }
        public string? CountryPrefix { get; set; }
        public bool? DeloittePrivateClientIndicator { get; set; }  // ← BIT nullable
        public string? District { get; set; }
        //public string? Fax { get; set; }
        public string? GlobalSegment { get; set; }
        public string? Group { get; set; }
        public string? Number { get; set; }                            // ← INT nullable
        public string? OrganizationTypeName { get; set; }
        public string? OrgHierarchy { get; set; }
        //public string? Phone { get; set; }
        public string? PrimaryIndustryCode { get; set; }
        public string? Region { get; set; }
        public string? Situation { get; set; }
        public string? Street2 { get; set; }
        //public string? WebSite { get; set; }
        public string? Segment { get;  set; }

        public string? CodigoCNAE { get; set; }

        public int? GroupID { get; set; }

        public string? TaxonomyCNAECode { get; set; }

        public IEnumerable<UserDto>? LCSPUserList { get; set; }

        public IEnumerable<ClientManagementDto>? ClientManagements { get; set; }

        /// <summary>
        /// Indica se a conta do cliente é do Executivo
        /// </summary>
        public bool? ExecutiveOwner { get; set; }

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