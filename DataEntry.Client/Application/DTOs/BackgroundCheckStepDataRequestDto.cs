using System.ComponentModel.DataAnnotations;

namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para dados de background check do step de background check
    /// </summary>
    public class BackgroundCheckStepDataRequestDto
    {
        /// <summary>
        /// ID do BCK (apenas para retorno)
        /// </summary>
        public int? BCKID { get; set; }

        /// <summary>
        /// ID do cliente
        /// </summary>
        public int ClientID { get; set; }

        // Lista de BCKs do Cliente
        public List<BCKDto>? BCKs { get; set; } = new();

        public int? CurrentBCKID { get; set; }

        public BCKDto? CurrentBCK { get; set; }

        public BCKDto? BCK { get; set; } = new();

        public DateTime? LastUpdate { get; set; }

        public string? BCKID_SN { get; set; }
        public DateTime? BCKCreation_SN { get; set; }
        public DateTime? BCKFinalization_SN { get; set; }

        /// <summary>
        /// Nome do negócio
        /// </summary>
        [Required(ErrorMessage = "Nome do negócio é obrigatório")]
        [StringLength(200, ErrorMessage = "Nome do negócio deve ter no máximo 200 caracteres")]
        public string Business
        {
            get
            {
                return BCK?.Business;
            }
            set
            {
                BCK.Business = value;
            }
        }

        /// <summary>
        /// ID do tipo de BCK
        /// </summary>
        [Required(ErrorMessage = "Tipo de BCK é obrigatório")]
        public int? BCKTypeId
        {
            get
            {
                return BCK?.BCKTypeId.Value;
            }
            set
            {
                BCK.BCKTypeId = value;
            }
        }


        /// <summary>
        /// Dados do tipo de BCK (apenas para retorno)
        /// </summary>
        public BCKTypesDto? BCKType { get; set; }

        /// <summary>
        /// Categoria de cliente privado
        /// </summary>
        public int? PrivateClientCategoryID { get; set; }

        /// <summary>
        /// Nome da categoria de cliente privado (apenas para retorno)
        /// </summary>
        public string? PrivateClientCategoryName { get; set; }

        /// <summary>
        /// Tipo de Organização
        /// </summary>
        public int? OrganizationTypeID { get; set; }

        /// <summary>
        /// Nome do tipo de organização (apenas para retorno)
        /// </summary>
        public string? OrganizationTypeName { get; set; }

        /// <summary>
        /// Categoria de cliente
        /// </summary>
        public int? CategoryID { get; set; }

        /// <summary>
        /// Nome da categoria (apenas para retorno)
        /// </summary>
        public string? CategoryName { get; set; }

        /// <summary>
        /// Programa do cliente
        /// </summary>
        public int? ClientProgramID { get; set; }

        /// <summary>
        /// Nome do programa (apenas para retorno)
        /// </summary>
        public string? ClientProgramName { get; set; }

        /// <summary>
        /// Dados Comerciais
        /// </summary>

        /// <summary>
        /// Vender para
        /// </summary>
        public string? SellTo { get; set; }

        /// <summary>
        /// Tipo de acesso
        /// </summary>
        public string? AccessType { get; set; }

        /// <summary>
        /// Tipo de conta
        /// </summary>
        public string? AccountType { get; set; }

        /// <summary>
        /// Grupo de clientes GUP
        /// </summary>
        public string? GupClientGroup { get; set; }

        /// <summary>
        /// Setor da empresa
        /// </summary>
        public string? Sector { get; set; }

        /// <summary>
        /// Subsetor da empresa
        /// </summary>
        public string? SubSector { get; set; }

        /// <summary>
        /// Nome SIC (Standard Industrial Classification)
        /// </summary>
        public string? SicName { get; set; }

        /// <summary>
        /// Designação da entidade
        /// </summary>
        public string? EntityDesignation { get; set; }

        /// <summary>
        /// Descrição detalhada do cliente
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Dados de Taxonomia
        /// </summary>
        public string? ClassificationDescription { get; set; }
        public bool? HasHadOtherNamesInLastThreeYears { get; set; }
        public string? OtherNamesLastYears { get; set; }
        public bool? IsPubliclyListedOrTraded { get; set; }
        public string? PubliclyListedOrTraded { get; set; }
        public string? LocalLanguageName { get; set; }
        /// <summary>
        /// Percentual de propriedade
        /// </summary>
        public decimal? OwnerShipPercentage { get; set; }

        /// <summary>
        /// Propriedade estendida
        /// </summary>
        public string? ExtendedOwnership { get; set; }

        /// <summary>
        /// Nomes abreviados
        /// </summary>
        public string? AbbreviatedNames { get; set; }

        /// <summary>
        /// É uma controladora global
        /// </summary>
        public bool? IsGlobalController { get; set; }

        /// <summary>
        /// Descrição da controladora
        /// </summary>
        public string? ControllerDescription { get; set; }

        /// <summary>
        /// ID da entidade pai
        /// </summary>
        public int? ParentEntityID { get; set; }

        /// <summary>
        /// Nome da entidade pai
        /// </summary>
        public string? ParentEntityName { get; set; }

        /// <summary>
        /// Papel da entidade
        /// </summary>
        public string? EntityRole { get; set; }

        /// <summary>
        /// Número de funcionários
        /// </summary>
        public int? NumberOfEmployees { get; set; }

        /// <summary>
        /// Indica se o BCK está ativo
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Data de criação (apenas para retorno)
        /// </summary>
        public DateTime? CreatedDate { get; set; }

        /// <summary>
        /// Data de modificação (apenas para retorno)
        /// </summary>
        public DateTime? ModifiedDate { get; set; }


    }
}
