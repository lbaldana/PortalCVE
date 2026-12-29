using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Contatos específicos do pessoal responsável pelo cliente
    /// Contato específico por usuário e cliente
    /// Tipos padronizados
    /// Status ativo/inativo
    /// </summary>
    [Table("ClientResponsiblePersonnelContacts", Schema = "Client")]
    public class ClientResponsiblePersonnelContacts
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do contato do pessoal responsável pelo cliente
        /// </summary>
        [Key]
        public int ClientResponsiblePersonnelContactID { get; set; }
        
        #endregion

        #region Chaves Estrangeiras
        
        /// <summary>
        /// Identificador do ClientResponsiblePersonnel relacionado
        /// </summary>
        public int ClientResponsiblePersonnelID { get; set; }
        
        /// <summary>
        /// Identificador do tipo de contato (Website, Telefone, WhatsApp, Email, LinkedIn, etc.)
        /// </summary>
        public int ContactsTypeID { get; set; }
        
        #endregion

        #region Informações de Contato Específicas
        
        /// <summary>
        /// Valor específico do contato para este cliente (número de telefone, email, URL, etc.)
        /// </summary>
        [StringLength(500)]
        public string ContactValue { get; set; } = string.Empty;
        
        /// <summary>
        /// Descrição adicional do contato para este cliente específico
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
        #endregion

        #region Status e Auditoria
        
        /// <summary>
        /// Indica se o contato está ativo
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        /// <summary>
        /// Data de criação do registro
        /// </summary>
        public DateTime CreatedDate { get; set; }
        
        /// <summary>
        /// Data da última modificação
        /// </summary>
        public DateTime ModifiedDate { get; set; }
        
        #endregion

        #region Propriedades de Navegação
        
        /// <summary>
        /// ClientResponsiblePersonnel relacionado
        /// </summary>
        public virtual ClientResponsiblePersonnel? ClientResponsiblePersonnel { get; set; }
        
        #endregion
    }
} 