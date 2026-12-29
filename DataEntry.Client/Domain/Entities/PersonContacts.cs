using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Contatos específicos da pessoa
    /// Referência à tabela ContactsTypes para tipos padronizados
    /// </summary>
    [Table("PersonContacts", Schema = "Client")]
    public class PersonContacts
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do contato da pessoa
        /// </summary>
        [Key]
        public int PersonContactID { get; set; }
        
        #endregion

        #region Chaves Estrangeiras
        
        /// <summary>
        /// Identificador da pessoa
        /// </summary>
        public int PersonID { get; set; }
        
        /// <summary>
        /// Identificador do tipo de contato (Website, Telefone, WhatsApp, Email, LinkedIn)
        /// </summary>
        public int ContactsTypeID { get; set; }
        
        #endregion

        #region Informações de Contato
        
        /// <summary>
        /// Valor do contato (ex: "joao@email.com", "+5511999999999")
        /// </summary>
        [Required]
        [StringLength(200)]
        public string ContactValue { get; set; } = string.Empty;
        
        /// <summary>
        /// Descrição adicional do contato (ex: "Contato principal", "WhatsApp pessoal")
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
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
        /// Pessoa relacionada
        /// </summary>
        public virtual Person? Person { get; set; }
        
        // Navegação para ContactsTypes será configurada no DataEntry.Infrastructure
        // através das configurações do Entity Framework
        
        #endregion
    }
} 