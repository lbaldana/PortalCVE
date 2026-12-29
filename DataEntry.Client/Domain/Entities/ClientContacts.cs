using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Contatos específicos do cliente
    /// Referência à tabela ContactsTypes para tipos padronizados
    /// </summary>
    [Table("ClientContacts", Schema = "Client")]
    public class ClientContacts
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do contato do cliente
        /// </summary>
        [Key]
        public int ClientContactID { get; set; }
        
        #endregion

        #region Chaves Estrangeiras
        
        /// <summary>
        /// Identificador do cliente
        /// </summary>
        public int ClientID { get; set; }
        
        /// <summary>
        /// Identificador do tipo de contato (Website, Telefone, WhatsApp, Email, LinkedIn)
        /// </summary>
        public int ContactsTypeID { get; set; }
        
        #endregion

        #region Informações de Contato
        
        /// <summary>
        /// Valor do contato (ex: "contato@techcorp.com", "+5511999999999")
        /// </summary>
        [Required]
        [StringLength(200)]
        public string ContactValue { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Name { get; set; }

        [StringLength(255)]
        public string? Phone { get; set; }

        [StringLength(255)]
        public string? Email { get; set; }

        /// <summary>
        /// Descrição adicional do contato (ex: "Contato principal", "WhatsApp comercial")
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
        /// <summary>
        /// Indica se é o contato principal do cliente
        /// </summary>
        public bool IsPrimary { get; set; }
        
        #endregion

        #region Status
        
        /// <summary>
        /// Indica se o contato está ativo
        /// </summary>
        public bool IsActive { get; set; }
        
        #endregion

        #region Auditoria
        
        /// <summary>
        /// Data de criação do registro
        /// </summary>
        public DateTime CreatedDate { get; set; }
        
        /// <summary>
        /// Data da última modificação
        /// </summary>
        public DateTime ModifiedDate { get; set; }
        
        #endregion

        #region Navegação
        
        /// <summary>
        /// Cliente relacionado
        /// </summary>
        public virtual ClientInfo? Client { get; set; }
        
        // Navegação para ContactsTypes será configurada no DataEntry.Infrastructure
        // através das configurações do Entity Framework
        
        #endregion
    }
}
