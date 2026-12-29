using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Identity.Domain.Entities
{
    /// <summary>
    /// Tipos de contato padronizados (Website, Telefone, WhatsApp, Email, LinkedIn, etc.)
    /// Tabela de domínio compartilhada para categorização de contatos
    /// </summary>
    [Table("ContactsTypes", Schema = "Identity")]
    public class ContactsType
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do tipo de contato
        /// </summary>
        [Key]
        public int ContactsTypeID { get; set; }
        
        #endregion

        #region Informações do Tipo de Contato
        
        /// <summary>
        /// Nome do tipo de contato (Website, Telefone, Email, WhatsApp, LinkedIn, etc.)
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Código do tipo de contato (WEBSITE, PHONE, EMAIL, WHATSAPP, LINKEDIN, etc.)
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;
        
        /// <summary>
        /// Descrição detalhada do tipo de contato
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
        #endregion

        #region Status e Auditoria
        
        /// <summary>
        /// Indica se o tipo de contato está ativo
        /// </summary>
        public bool IsActive { get; set; } = true;
        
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
    }
} 