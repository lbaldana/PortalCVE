using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Integration.Domain.Entities
{
    /// <summary>
    /// Controle agnóstico de integração - Modelo vertical flexível
    /// Controla status de qualquer entidade (Client, Opportunity, BCK, etc.)
    /// Seguindo Clean Architecture e DDD com Bounded Contexts
    /// </summary>
    [Table("IntegrationControl", Schema = "Integration")]
    public class IntegrationControl
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do controle de integração
        /// </summary>
        [Key]
        public int IntegrationControlID { get; set; }
        
        #endregion

        #region Identificação da Entidade
        
        /// <summary>
        /// ID do tipo de entidade (FK para IntegrationEntityType)
        /// </summary>
        public int EntityTypeID { get; set; }
        
        /// <summary>
        /// Nome descritivo da entidade (ex: "Votorantin", "Oportunidade XPTO")
        /// </summary>
        [Required]
        [StringLength(500)]
        public string EntityName { get; set; } = string.Empty;
        
        /// <summary>
        /// Chave da entidade pai (Client.OrgID, Opportunity.OpportunityID, etc.)
        /// </summary>
        public int SourceEntityID { get; set; }
        
        #endregion

        #region Sequência e Tipo de Integração
        
        /// <summary>
        /// Sequência de integração (1, 2, 3...)
        /// </summary>
        public int IntegrationSequence { get; set; }
        
        /// <summary>
        /// ID do tipo de integração (FK para IntegrationType - DRMS, DCCS, DESC, etc.)
        /// </summary>
        public int IntegrationTypeID { get; set; }
        
        #endregion

        #region Chave Externa e Evento
        
        /// <summary>
        /// Chave no sistema externo (ex: "5400", "XPTO01")
        /// </summary>
        [StringLength(255)]
        public string? ExternalKey { get; set; }
        
        /// <summary>
        /// ID do evento de integração (FK para IntegrationEvent - Cadastrar, Atualizar, etc.)
        /// </summary>
        public int IntegrationEventID { get; set; }
        
        #endregion

        #region Status de Envio
        
        /// <summary>
        /// ID do status de envio (FK para IntegrationStatus)
        /// </summary>
        public int? SendStatusID { get; set; }
        
        /// <summary>
        /// Data do status de envio
        /// </summary>
        public DateTime? SendStatusDate { get; set; }
        
        /// <summary>
        /// Mensagem do status de envio
        /// </summary>
        [StringLength(1000)]
        public string? SendStatusMessage { get; set; }
        
        #endregion

        #region Status de Retorno
        
        /// <summary>
        /// ID do status de retorno (FK para IntegrationStatus)
        /// </summary>
        public int? ReturnStatusID { get; set; }
        
        /// <summary>
        /// Data do status de retorno
        /// </summary>
        public DateTime? ReturnStatusDate { get; set; }
        
        /// <summary>
        /// Mensagem do status de retorno
        /// </summary>
        [StringLength(1000)]
        public string? ReturnStatusMessage { get; set; }
        
        #endregion

        #region Dados Adicionais
        
        /// <summary>
        /// Dados extras em formato JSON ou texto estruturado
        /// Exemplo: "EntityName: [Votorantin] | TaxID: [123456789] | Changes: [Name updated]"
        /// Usado para staging, auditoria e relatórios de integração
        /// </summary>
        [Column(TypeName = "nvarchar(max)")]
        public string? Data { get; set; }
        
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

        #region Propriedades de Navegação
        
        /// <summary>
        /// Tipo de entidade que pode ter integração
        /// </summary>
        public virtual IntegrationEntityType? EntityType { get; set; }
        
        /// <summary>
        /// Tipo de integração/sistema
        /// </summary>
        public virtual IntegrationType? IntegrationType { get; set; }
        
        /// <summary>
        /// Evento de integração
        /// </summary>
        public virtual IntegrationEvent? IntegrationEvent { get; set; }
        
        /// <summary>
        /// Status de envio
        /// </summary>
        public virtual IntegrationStatus? SendStatus { get; set; }
        
        /// <summary>
        /// Status de retorno
        /// </summary>
        public virtual IntegrationStatus? ReturnStatus { get; set; }

        #endregion



        public string? StatusJupiter { get; set; }

        public string? ExceptionsMsgs { get; set; }
    }
} 