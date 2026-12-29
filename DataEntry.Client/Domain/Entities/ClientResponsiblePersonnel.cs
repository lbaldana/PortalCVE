using DataEntry.Identity.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Pessoal interno da Deloitte responsável pelo cliente - Aprovadores internos
    /// LCSP, Partner, Ownership 1,2,3, etc.
    /// Referência direta aos User internos da Deloitte
    /// </summary>
    [Table("ClientResponsiblePersonnel", Schema = "Client")]
    public class ClientResponsiblePersonnel
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do pessoal responsável pelo cliente
        /// </summary>
        [Key]
        public int ClientResponsiblePersonnelID { get; set; }
        
        #endregion

        #region Chaves Estrangeiras
        
        /// <summary>
        /// Identificador do Cliente relacionado
        /// </summary>
        public int ClientID { get; set; }
        
        /// <summary>
        /// Identificador do usuário interno da Deloitte
        /// Dados pessoais e função vêm do User (Smartnet/Jupiter)
        /// </summary>
        public int UserID { get; set; }
        
        #endregion

        #region Tipo de Responsabilidade
        
        /// <summary>
        /// Identificador do tipo de responsabilidade
        /// </summary>
        public int ResponsibilityTypeID { get; set; }
        
        #endregion

        #region Status
        
        /// <summary>
        /// Status ativo/inativo do pessoal responsável
        /// </summary>
        public bool IsActive { get; set; }
        
        #endregion

        #region Rastreamento de Mudanças
        
        /// <summary>
        /// ID do usuário que fez a última modificação no cliente
        /// </summary>
        public int? ChangedByUserID { get; set; }
        
        /// <summary>
        /// Data da última modificação
        /// </summary>
        public DateTime? LastModifiedDate { get; set; }
        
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
        /// Cliente relacionado
        /// </summary>
        public virtual ClientInfo? Client { get; set; }
        
        /// <summary>
        /// Tipo de responsabilidade do pessoal
        /// </summary>
        public virtual ResponsibilityType? ResponsibilityType { get; set; }
        
        /// <summary>
        /// Contatos específicos do pessoal responsável para este cliente
        /// </summary>
        public virtual ICollection<ClientResponsiblePersonnelContacts> ClientResponsiblePersonnelContacts { get; set; } = new List<ClientResponsiblePersonnelContacts>();

        //public virtual User? User { get; set; }

        #endregion
    }
} 