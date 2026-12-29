using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Shared;
using Humanizer.Localisation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace DataEntry.Presentation.MVC.ViewModels
{

    public class ClientViewModel
    {

        #region nao usados
        [Display(Name = "GupClientGroup", Description = "GupClientGroupDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(200)]
        public string? GupClientGroup { get; set; }



        [Display(Name = "GlobalID", Description = "GlobalIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(50)]
        public string? GlobalID { get; set; }


        [Display(Name = "DGMFId", Description = "DGMFId", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? DGMFId { get; set; }

        [Display(Name = "LocalID", Description = "LocalIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(50)]
        public string? LocalID { get; set; }

        [Display(Name = "MemberFirmClientId", Description = "MemberFirmClientIdDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int? MemberFirmClientId { get; set; }

        [Display(Name = "SwiftClientId", Description = "SwiftClientIdDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(50)]
        public string? SwiftClientId { get; set; }

        [Display(Name = "SicName", Description = "SicNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(200)]
        public string? SicName { get; set; }

        public int? CountryID { get; set; }

        [Display(Name = "OtherNamesLastYears", Description = "OtherNamesLastYearsDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(1000)]
        public string? OtherNamesLastYears { get; set; }

        [Display(Name = "PubliclyListedOrTraded", Description = "PubliclyListedOrTradedDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(500)]
        public string? PubliclyListedOrTraded { get; set; }
        public string? Phone { get; set; }

        public string? Fax { get; set; }

        public string? WebSite { get; set; }

        [Display(Name = "Street2", Description = "Street2Description", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? Street2 { get; set; }
        #endregion

        public int? CurrentBCKID { get; set; }

        public BCKViewModel? CurrentBCK { get; set; }

        public BCKViewModel? BCK { get; set; } = new();

        public List<BCKViewModel> BCKs { get; set; }

        #region DropDown Or Set Values
        [Display(Name = "OrgID", Description = "OrgIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int? OrgID { get; set; }


        [Display(Name = "ClientID", Description = "ClientIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int ClientID { get; set; }

        //[Display(Name = "BCKId", Description = "BCKIdDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        //public int? BCKId { get; set; }


        [Display(Name = "OrganizationTypeID", Description = "OrganizationTypeIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public int? OrganizationTypeID { get; set; }

        [Display(Name = "ParentEntityID", Description = "ParentEntityIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int? ParentEntityID { get; set; }

        [Display(Name = "IsActive", Description = "IsActiveDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public bool IsActive { get; set; }

        [Display(Name = "IsOriginal", Description = "IsOriginalDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public bool IsOriginal { get; set; }



        [Display(Name = "StatusID", Description = "StatusIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int? StatusID { get; set; }

        [Display(Name = "CreatedDate", Description = "CreatedDateDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "ModifiedDate", Description = "ModifiedDateDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public DateTime ModifiedDate { get; set; }



        #endregion




        [Display(Name = "DocumentNumber", Description = "DocumentNumberDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(20)]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? DocumentNumber { get; set; }

        // SOMENTE LEITURA - Só formata os documentos que estão vindo do BD para exibir na consulta
        public string DocumentNumberFormatted
        {
            get
            {
                
                if (string.IsNullOrWhiteSpace(DocumentNumber))
                    return string.Empty;

                if (DocumentTypeID == 3)
                {
                    return DocumentNumber;
                }

                //// 🔹 Remove qualquer coisa que não seja número
                //var digitsOnly = Regex.Replace(DocumentNumber, @"[^\d]", "");

                //if (digitsOnly.Length == 11) // CPF
                //    return Convert.ToUInt64(digitsOnly).ToString(@"000\.000\.000\-00");

                //if (digitsOnly.Length == 14) // CNPJ
                //    return Convert.ToUInt64(digitsOnly).ToString(@"00\.000\.000\/0000\-00");

                //return digitsOnly; // fallback, caso não seja 11 ou 14 dígitos


                // 🔹 Remove apenas caracteres que não sejam letras ou números
                var normalized = Regex.Replace(DocumentNumber.ToUpper(), @"[^A-Z0-9]", "");

                // CPF (somente numérico)
                if (Regex.IsMatch(normalized, @"^\d{11}$"))
                    return Convert.ToUInt64(normalized).ToString(@"000\.000\.000\-00");

                // CNPJ numérico
                if (Regex.IsMatch(normalized, @"^\d{14}$"))
                    return Convert.ToUInt64(normalized).ToString(@"00\.000\.000\/0000\-00");

                // 🔹 CNPJ alfanumérico (14 chars base36)
                if (Regex.IsMatch(normalized, @"^[A-Z0-9]{14}$"))
                    return Regex.Replace(normalized, @"^(.{2})(.{3})(.{3})(.{4})(.{2})$", "$1.$2.$3/$4-$5");

                return normalized;

            }
        }

        [Display(Name = "DocumentTypeID", Description = "DocumentTypeIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public int? DocumentTypeID { get; set; }

        [Display(Name = "TaxID", Description = "TaxIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        [StringLength(20)]
        public string TaxID { get; set; } = string.Empty;

        [Display(Name = "EntityName", Description = "EntityNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(500)]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? EntityName { get; set; }




        [Display(Name = "OrgName", Description = "OrgNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(500)]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? OrgName { get; set; }

        [Display(Name = "AbbreviatedNames", Description = "AbbreviatedNamesDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(500)]
        //[Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? AbbreviatedNames { get; set; }

       

        [Display(Name = "Sector", Description = "SectorDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(200)]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? Sector { get; set; }



        [Display(Name = "CategoryID", Description = "CategoryIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public int? CategoryID { get; set; }

        [Display(Name = "PostalCode", Description = "PostalCodeDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(20)]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? PostalCode { get; set; }

        [Display(Name = "Address", Description = "AddressDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(500)]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? Address { get; set; }

        [Display(Name = "City", Description = "CityDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(100)]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? City { get; set; }

        [Display(Name = "State", Description = "State", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(100)]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? State { get; set; }

        [Display(Name = "StateName", Description = "StateNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? StateName { get; set; }

        [Display(Name = "CodigoCNAE", Description = "CodigoCNAEDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? CodigoCNAE { get; set; }

        [Display(Name = "PrimaryIndustry", Description = "PrimaryIndustryDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(100)]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? PrimaryIndustry { get; set; }

        [Display(Name = "ClientProgramID", Description = "ClientProgramIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public int? ClientProgramID { get; set; }

        [Display(Name = "OrgRegNumber", Description = "OrgRegNumberDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(50)]
        //[Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? OrgRegNumber { get; set; }

        [Display(Name = "PrivateClientCategoryID", Description = "PrivateClientCategoryIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public int? PrivateClientCategoryID { get; set; }

        [Display(Name = "SellTo", Description = "SellToDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        //[Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        [StringLength(200)]
        public string? SellTo { get; set; }

        [Display(Name = "AccessType", Description = "AccessTypeDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(100)]
        //[Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? AccessType { get; set; }

        [Display(Name = "AccountType", Description = "AccountTypeDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        //[Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        [StringLength(100)]
        public string? AccountType { get; set; }

        [Display(Name = "SubSector", Description = "SubSectorDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(200)]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? SubSector { get; set; }

        [Display(Name = "EntityDesignation", Description = "EntityDesignationDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(200)]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? EntityDesignation { get; set; }

        [Display(Name = "Description", Description = "DescriptionDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(2000)]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? Description { get; set; }

        [Display(Name = "ClassificationDescription", Description = "ClassificationDescriptionDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(500)]
        //[Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? ClassificationDescription { get; set; }

        [Display(Name = "HasHadOtherNamesInLastThreeYears", Description = "HasHadOtherNamesInLastThreeYearsDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public bool? HasHadOtherNamesInLastThreeYears { get; set; }

        [Display(Name = "IsPubliclyListedOrTraded", Description = "IsPubliclyListedOrTradedDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public bool? IsPubliclyListedOrTraded { get; set; }

        [Display(Name = "LocalLanguageName", Description = "LocalLanguageNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(500)]
        //[Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? LocalLanguageName { get; set; }

        [Display(Name = "OwnershipPercentage", Description = "OwnershipPercentageDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Column(TypeName = "decimal(5,2)")]
        //[Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public decimal? OwnershipPercentage { get; set; }

        [Display(Name = "ExtendedOwnership", Description = "ExtendedOwnershipDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(500)]
        //[Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? ExtendedOwnership { get; set; }

        [Display(Name = "EntityRole", Description = "EntityRoleDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(200)]
        //[Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? EntityRole { get; set; }

        [Display(Name = "NumberOfEmployees", Description = "NumberOfEmployeesDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        //[Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public int? NumberOfEmployees { get; set; }

        [Display(Name = "IsGlobalController", Description = "IsGlobalControllerDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public bool? IsGlobalController { get; set; }

        [StringLength(500)]
        [Display(Name = "ControllerDescription", Description = "ControllerDescriptionDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? ControllerDescription { get; set; }


        [Display(Name = "BusinessUnit", Description = "BusinessUnitDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string BusinessUnit { get; set; }

        [Display(Name = "CategoryName", Description = "CategoryNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string CategoryName { get; set; }


        [Display(Name = "ClientProgramName", Description = "ClientProgramNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string ClientProgramName { get; set; }

        [Display(Name = "OrganizationTypeName", Description = "OrganizationTypeNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string OrganizationTypeName { get; set; }

        [Display(Name = "ParentEntityName", Description = "ParentEntityNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? ParentEntityName { get; set; }


        #region Novos campos

        [Display(Name = "CompanyGroup", Description = "CompanyGroupDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? Group { get; set; }

        public int? GroupID { get; set; }

        [Display(Name = "Number", Description = "NumberDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? Number { get; set; }

        [Display(Name = "District", Description = "DistrictDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? District { get; set; }

        [Display(Name = "CountryPrefix", Description = "CountryPrefixDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? CountryPrefix { get; set; }

        [Display(Name = "CountryName", Description = "CountryNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? CountryName { get; set; }

        [Display(Name = "Region", Description = "RegionDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? Region { get; set; }

        [Display(Name = "Segment", Description = "SegmentDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? Segment { get; set; }


        [Display(Name = "GlobalSegment", Description = "GlobalSegmentDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? GlobalSegment { get; set; }


     

        [Display(Name = "OrgHierarchy", Description = "OrgHierarchyDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string OrgHierarchy { get; set; }
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        [Display(Name = "Situation", Description = "SituationDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]

        public string? Situation { get; set; }

        [Display(Name = "DeloittePrivateClientIndicator", Description = "DeloittePrivateClientIndicatorDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public  bool? DeloittePrivateClientIndicator { get; set; }

        //public int? ChangedByUserId { get; set; }
        //public string? ChangedByUserName { get; set; }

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
        /// Indica se a conta do cliente está EM AJUSTE
        /// </summary>
        public bool? isFix { get; set; }

        public int? ExecutiveUserID { get; set; }

        [Display(Name = "ExecutiveName", Description = "ExecutiveNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? ExecutiveName { get; set; }

        [Display(Name = "ExecutiveEmail", Description = "ExecutiveEmailDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? ExecutiveEmail { get; set; }

        [Display(Name = "ExecutiveArea", Description = "ExecutiveAreaDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? ExecutiveArea { get; set; }

        #endregion




       

        [JsonIgnore]
        public ClientStatusViewModel? ClientStatus { get; set; }

        // Listas de apoio não precisam de Display
        public List<SelectListItem> DocumentTypeList { get; set; } = new();
        public List<SelectListItem> OrganizationTypeList { get; set; } = new();
        public List<SelectListItem> SegmentList { get; set; } = new();
        public List<SelectListItem> GlobalSegmentList { get; set; } = new();
        public List<SelectListItem> CategoryList { get; set; } = new();
        public List<SelectListItem> RegionList { get; set; } = new();
        public List<SelectListItem> CountryList { get; set; } = new();
        public List<SelectListItem> OrgHierarchyList { get; set; } = new();
        public List<SelectListItem> SituationList { get; set; } = new();
        public List<SelectListItem> BCKTypesList { get; set; } = new();
        public List<SelectListItem> ClientProgramList { get; set; } = new();
        public List<SelectListItem> PrivateClientCategoryList { get; set; } = new();
        public List<SelectListItem> ClientStatusList { get; set; } = new();

        public int? SelectedBCKBusinessTypeId { get; set; }
        public List<SelectListItem> BCKBusinessTypesList { get; set; } = new();

        public string FullAddress => $"{Address} - {City} - {State}";

     

        // ===== PESSOAS RESPONSÁVEIS PELO CLIENTE =====
        public List<ClientResponsiblePersonnelDto> ResponsiblePersonnel { get; set; } = new();

        public IEnumerable<UserViewModel>? LCSPUserList { get; set; }

        [Display(Name = "LCSP", Description = "LCSPDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required(ErrorMessageResourceType = typeof(DataEntry.Shared.Resources.SharedResources), ErrorMessageResourceName = "ValidationRequired")]
        public string? LCSPUserName { get; set; }

        public string? LCSPEmail { get; set; }

        public IEnumerable<ClientManagementViewModel>? ClientManagements { get; set; }
        public bool? IntegrationControlWithError { get; set; }

        public string? FlagJaExisteJupiter { get; set; }

        [Display(Name = "UrgentBilling", Description = "UrgentBillingDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public bool? UrgentBilling { get; set; }


        [Display(Name = "PortalRequestDate", Description = "PortalRequestDateDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public DateTime? PortalRequestDate { get; set; }


        [Display(Name = "PortalModifiedDate", Description = "PortalModifiedDateDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public DateTime? PortalModifiedDate { get; set; }

        
        public int? PortalModifiedUserId { get; set; }


        [RegularExpression(
              @"^$|^G\d{9}$",
              ErrorMessage = "GMDM_IDA inválido. Use o formato G + 9 números. Ex: G311957734"
          )]

        public string? GMDM_ID { get; set; }
    }
}
