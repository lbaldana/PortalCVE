using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Status do cliente no sistema
    /// Controla o fluxo de aprovação e validação dos dados
    /// </summary>
    [Table("ClientStatus", Schema = "Client")]
    public class ClientStatus
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do status
        /// </summary>
        [Key]
        public int ClientStatusID { get; set; }
        
        #endregion

        #region Informações do Status
        
        /// <summary>
        /// Nome do status
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Código do status (DRAFT, PENDENTE_CENTRAL_CADASTRO, EM_REVISÃO, CANCELADO)
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;
        
        /// <summary>
        /// Descrição detalhada do status
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
        /// <summary>
        /// Cor do status para interface (hexadecimal)
        /// </summary>
        [StringLength(7)]
        public string? Color { get; set; }
        
        /// <summary>
        /// Ícone do status para interface
        /// </summary>
        [StringLength(50)]
        public string? Icon { get; set; }
        
        #endregion

        #region Configurações do Status
        
        /// <summary>
        /// Indica se o status permite edição
        /// </summary>
        public bool AllowEdit { get; set; }
        
        /// <summary>
        /// Indica se o status permite exclusão
        /// </summary>
        public bool AllowDelete { get; set; }
        
        /// <summary>
        /// Indica se o status é final (não permite transições)
        /// </summary>
        public bool IsFinal { get; set; }
        
        /// <summary>
        /// Ordem de exibição do status
        /// </summary>
        public int SortOrder { get; set; }
        
        #endregion

        #region Status
        
        /// <summary>
        /// Indica se o status está ativo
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
        /// Clientes com este status
        /// </summary>
        public virtual ICollection<ClientInfo> Clients { get; set; } = new List<ClientInfo>();
        
        #endregion
    }
}
