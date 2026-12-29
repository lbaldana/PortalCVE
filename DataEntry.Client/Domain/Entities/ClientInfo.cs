using DataEntry.Client.Application.DTOs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Entidade principal do sistema - Armazena dados básicos do cliente
    /// Tabela central que centraliza todos os dados do cliente
    /// Seguindo Clean Architecture e DDD com Bounded Contexts
    /// </summary>
    [Table("Client", Schema = "Client")]
    public class ClientInfo
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do cliente (auto-increment)
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClientID { get; set; }
        
        /// <summary>
        /// ID da organização (OrgID) - Pode ser inserido manualmente
        /// </summary>
        public int? OrgID { get; set; }
        
        #endregion

        #region Dados Básicos do Cliente
        
        /// <summary>
        /// Nome da organização
        /// </summary>
        [StringLength(500)]
        public string? OrgName { get; set; }
        
        /// <summary>
        /// Nome da entidade
        /// </summary>
        [StringLength(500)]
        public string? EntityName { get; set; }
        
        /// <summary>
        /// CNPJ/CPF do cliente
        /// </summary>
        [Required]
        [StringLength(20)]
        public string TaxID { get; set; } = string.Empty;
        
        /// <summary>
        /// Número do documento
        /// </summary>
        [StringLength(20)]
        public string? DocumentNumber { get; set; }
        
        /// <summary>
        /// ID do tipo de documento (CPF, CNPJ, NIF)
        /// </summary>
        public int? DocumentTypeID { get; set; }
        
        /// <summary>
        /// Número de registro da organização
        /// </summary>
        [StringLength(50)]
        public string? OrgRegNumber { get; set; }
        
        /// <summary>
        /// ID do cliente na Member Firm
        /// </summary>
        public int? MemberFirmClientId { get; set; }
        
        /// <summary>
        /// Indústria principal
        /// </summary>
        [StringLength(200)]
        public string? PrimaryIndustry { get; set; }
        
        #endregion

        #region Endereço
        
        /// <summary>
        /// Endereço completo
        /// </summary>
        [StringLength(500)]
        public string? Address { get; set; }
        
        /// <summary>
        /// Cidade
        /// </summary>
        [StringLength(100)]
        public string? City { get; set; }
        
        /// <summary>
        /// Sigla do Estado/Província
        /// </summary>
        [StringLength(100)]
        public string? State { get; set; }

        /// <summary>
        /// CEP/Código Postal
        /// </summary>
        [StringLength(20)]
        public string? PostalCode { get; set; }

        /// <summary>
        /// Sigla do Pais
        /// </summary>
        [StringLength(2)]
        public string? CountryPrefix { get; set; }

        /// <summary>
        /// Descrição do País
        /// </summary>
        [StringLength(255)]
        public string? CountryName { get; set; }

        /// <summary>
        /// Descrição do Estado/Província
        /// </summary>
        [StringLength(100)]
        public string? StateName { get; set; }

        #endregion

        #region Status e Identificadores

        /// <summary>
        /// Status ativo/inativo do cliente
        /// </summary>
        public bool IsActive { get; set; }
        
        /// <summary>
        /// Indica se é o registro original vindo do Redshift
        /// true = registro original (fonte de dados)
        /// false = versão modificada/local
        /// </summary>
        public bool IsOriginal { get; set; }
        
        /// <summary>
        /// ID do DGMF (Deloitte Global Member Firm)
        /// </summary>
        public string? DGMFId { get; set; }
        
        /// <summary>
        /// ID local do cliente no Smartnet
        /// </summary>
        [StringLength(50)]
        public string? LocalID { get; set; }
        
        /// <summary>
        /// ID global do cliente no Jupiter
        /// </summary>
        [StringLength(50)]
        public string? GlobalID { get; set; }
        
        #endregion

        #region Informações Básicas (Movidas do PortalData)
        
        /// <summary>
        /// Nomes abreviados da empresa
        /// </summary>
        [StringLength(500)]
        public string? AbbreviatedNames { get; set; }
        
        /// <summary>
        /// Papel da entidade no negócio
        /// </summary>
        [StringLength(200)]
        public string? EntityRole { get; set; }
        
        /// <summary>
        /// Número de funcionários da empresa
        /// </summary>
        public int? NumberOfEmployees { get; set; }
        
        #endregion

        #region Informações de Controle (Movidas do PortalData)
        
        /// <summary>
        /// Indica se é controladora global
        /// </summary>
        public bool? IsGlobalController { get; set; }
        
        /// <summary>
        /// Descrição da controladora
        /// </summary>
        [StringLength(500)]
        public string? ControllerDescription { get; set; }
        
        #endregion

        #region Taxonomia (Movida do PortalData)
        
        /// <summary>
        /// ID Swift do cliente
        /// </summary>
        [StringLength(50)]
        public string? SwiftClientId { get; set; }
        
        /// <summary>
        /// ID da entidade pai
        /// </summary>
        public int? ParentEntityID { get; set; }
        
        /// <summary>
        /// Propriedade estendida
        /// </summary>
        [StringLength(500)]
        public string? ExtendedOwnership { get; set; }
        
        #endregion

        #region Classificação e Setor (Movidas do PortalData)
        
        /// <summary>
        /// Setor da empresa
        /// </summary>
        [StringLength(200)]
        public string? Sector { get; set; }
        
        /// <summary>
        /// Subsetor da empresa
        /// </summary>
        [StringLength(200)]
        public string? SubSector { get; set; }
        
        /// <summary>
        /// Nome SIC (Standard Industrial Classification)
        /// </summary>
        [StringLength(200)]
        public string? SicName { get; set; }
        
        /// <summary>
        /// Grupo de clientes GUP
        /// </summary>
        [StringLength(200)]
        public string? GupClientGroup { get; set; }
        
        /// <summary>
        /// Descrição da classificação
        /// </summary>
        [StringLength(500)]
        public string? ClassificationDescription { get; set; }
        
        /// <summary>
        /// Tipo de acesso
        /// </summary>
        [StringLength(100)]
        public string? AccessType { get; set; }
        
        /// <summary>
        /// Tipo de conta
        /// </summary>
        [StringLength(100)]
        public string? AccountType { get; set; }
        
        /// <summary>
        /// Descrição detalhada do cliente
        /// </summary>
        [StringLength(2000)]
        public string? Description { get; set; }
        
        #endregion

        #region Comercial (Movido do PortalData)
        
        /// <summary>
        /// Vender para
        /// </summary>
        [StringLength(200)]
        public string? SellTo { get; set; }
        
        #endregion

        #region Dados Específicos do Portal (Movidos do PortalData)
        
        /// <summary>
        /// Indica se a entidade teve outros nomes nos últimos 3 anos
        /// </summary>
        public bool? HasHadOtherNamesInLastThreeYears { get; set; }
        
        /// <summary>
        /// Outros nomes da entidade nos últimos anos
        /// </summary>
        [StringLength(1000)]
        public string? OtherNamesLastYears { get; set; }
        
        /// <summary>
        /// Indica se a entidade é listada publicamente ou cotada em bolsa
        /// </summary>
        public bool? IsPubliclyListedOrTraded { get; set; }
        
        /// <summary>
        /// Informações sobre listagem pública ou cotação em bolsa
        /// </summary>
        [StringLength(500)]
        public string? PubliclyListedOrTraded { get; set; }
        
        /// <summary>
        /// Designação da entidade
        /// </summary>
        [StringLength(200)]
        public string? EntityDesignation { get; set; }
        
        /// <summary>
        /// Nome no idioma local
        /// </summary>
        [StringLength(500)]
        public string? LocalLanguageName { get; set; }
        
        /// <summary>
        /// Porcentagem de propriedade da entidade
        /// </summary>
        [Column(TypeName = "decimal(5,2)")]
        public decimal? OwnershipPercentage { get; set; }
        
        #endregion

        #region Chaves Estrangeiras - Categorização
        
        /// <summary>
        /// ID do programa do cliente
        /// </summary>
        public int? ClientProgramID { get; set; }
        
        /// <summary>
        /// ID da categoria de cliente privado
        /// </summary>
        public int? PrivateClientCategoryID { get; set; }
        
        /// <summary>
        /// ID do país/localização
        /// </summary>
        public int? CountryID { get; set; }
        
        /// <summary>
        /// ID do tipo de organização
        /// </summary>
        public int? OrganizationTypeID { get; set; }


        //[NotMapped]
        //public string OrganizationTypeName => OrganizationType?.Name;


        //[NotMapped]
        //public string CategoryName => Category?.Name;

        //[NotMapped]
        //public string ClientProgramName => ClientProgram?.Name;

        [NotMapped]
        public string? LCSPName { get; set; }

        [NotMapped]
        public string? LCSPEmail { get; set; }


        [NotMapped]
        public string? ClientStatusDescription => Status?.Description;

        /// <summary>
        /// ID da categoria
        /// </summary>
        public int? CategoryID { get; set; }
        
        /// <summary>
        /// ID do status do cliente
        /// </summary>
        public int? StatusID { get; set; }
        
        #endregion

        #region Chaves Estrangeiras - Dados Específicos
        
        #endregion

        #region Auditoria
        
        /// <summary>
        /// Data de criação do registro
        /// </summary>
        [Required]
        public DateTime CreatedDate { get; set; }
        
        /// <summary>
        /// Data da última modificação
        /// </summary>
        [Required]
        public DateTime ModifiedDate { get; set; }
        
        #endregion

        #region Propriedades de Navegação - Categorização
        
        /// <summary>
        /// Programa do cliente
        /// </summary>
        public virtual ClientProgram? ClientProgram { get; set; }
        
        /// <summary>
        /// Categoria de cliente privado
        /// </summary>
        public virtual PrivateClientCategory? PrivateClientCategory { get; set; }
        
        /// <summary>
        /// País
        /// </summary>
        public virtual CountrySAP? Country { get; set; }

        /// <summary>
        /// Tipo de organização
        /// </summary>
        public virtual OrganizationType? OrganizationType { get; set; }
        
        /// <summary>
        /// Categoria
        /// </summary>
        public virtual Category? Category { get; set; }
        
        /// <summary>
        /// Status do cliente
        /// </summary>
        public virtual ClientStatus? Status { get; set; }
        
        // Navegação para DocumentsType será configurada no DataEntry.Infrastructure
        // através das configurações do Entity Framework (cross-context)
        
        #endregion

        #region Propriedades de Navegação - Dados Específicos
        
        #endregion

        #region Propriedades de Navegação - Relacionamentos 1:N (Contexto Interno)
        
        /// <summary>
        /// BCKs associadas a este cliente
        /// </summary>
        public virtual ICollection<BCK> BCKs { get; set; } = new List<BCK>();
        
        /// <summary>
        /// Contatos do cliente
        /// </summary>
        public virtual ICollection<ClientContacts> ClientContacts { get; set; } = new List<ClientContacts>();

        #endregion

        /// <summary>
        /// Responsáveis pelo cliente
        /// </summary>
        //public virtual ICollection<ClientResponsiblePersonnel> ClientResponsiblePersonnels { get; set; } = new List<ClientResponsiblePersonnel>();






        public string? BusinessUnit { get; set; }
        public string? CategoryName { get; set; }
        public string? ClientProgramName { get; set; }
        public bool? DeloittePrivateClientIndicator { get; set; }  // ← BIT nullable
        public string? District { get; set; }
        //public string? Fax { get; set; }
        public string? GlobalSegment { get; set; }
        public string? Group { get; set; }
        public string? Number { get; set; }                            // ← INT nullable
        public string? OrganizationTypeName { get; set; }
        public string? OrgHierarchy { get; set; }
       // public string? Phone { get; set; }
        public string? PrimaryIndustryCode { get; set; }
        public string? Region { get; set; }
        public string? Situation { get; set; }
        public string? Street2 { get; set; }
        //public string? WebSite { get; set; }

        public string? Segment { get; set; }

        public string? CodigoCNAE { get; set; }

        public int? GroupID { get; set; }

        [NotMapped]
        public IEnumerable<DataEntry.Identity.Domain.Entities.User>? LCSPUserList { get; set; }


        public IEnumerable<ClientManagement>? ClientManagements { get; set; }

        [NotMapped]
        /// <summary>
        /// Indica se a conta do cliente é do Executivo
        /// </summary>
        public bool? ExecutiveOwner { get; set; }

        [NotMapped]
        /// <summary>
        /// Indica o ID do usuário da Central de Cadastro que está Responsável pela conta
        /// </summary>
        public int? RegistrationCenterUserID { get; set; }

        [NotMapped]
        /// <summary>
        /// Indica o Nome do usuário da Central de Cadastro que está Responsável pela conta
        /// </summary>
        public string? RegistrationCenterUserName { get; set; }

        [NotMapped]
        /// <summary>
        /// Indica o Email do usuário da Central de Cadastro que está Responsável pela conta
        /// </summary>
        public string? RegistrationCenterUserEmail { get; set; }

        /// <summary>
        /// Indica se a conta do cliente está EM AJUSTe
        /// </summary>
        public bool? isFix { get; set; }

        [NotMapped]
        public int? ExecutiveUserID { get; set; }

        [NotMapped]
        public string? ExecutiveName { get; set; }

        [NotMapped]
        public string? ExecutiveEmail { get; set; }

        [NotMapped]
        public string? ExecutiveArea { get; set; }

        [NotMapped]
        public int? CurrentBCKID { get; set; }

        [NotMapped]
        public BCKDto? CurrentBCK { get; set; }

        [NotMapped]
        public BCKDto? BCK { get; set; }

        public string? FlagJaExisteJupiter { get; set; }

        public string? GMDM_ID { get; set; }

        public bool? UrgentBilling { get; set; }

        public DateTime? PortalRequestDate { get; set; }

        public DateTime? PortalModifiedDate { get; set; }

        public int? PortalModifiedUserId { get; set; }

    }
}
