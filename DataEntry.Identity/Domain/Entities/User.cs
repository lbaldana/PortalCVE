using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Identity.Domain.Entities
{
    /// <summary>
    /// Usuários internos da Deloitte organizados por área
    /// Referenciados no ClientResponsiblePersonnel
    /// Assumem papéis (LCSP, Partner, etc.)
    /// </summary>
    [Table("User", Schema = "Identity")]
    public class User
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do usuário
        /// </summary>
        [Key]
        public int UserID { get; set; }
        
        #endregion

        #region Identificadores Externos
        
        /// <summary>
        /// ID do usuário no sistema Smartnet
        /// </summary>
        [StringLength(100)]
        public string? UserSmartnetId { get; set; }
        
        /// <summary>
        /// ID do usuário no sistema Jupiter
        /// </summary>
        [StringLength(100)]
        public string? UserJupiterId { get; set; }
        
        /// <summary>
        /// int único do usuário
        /// </summary>
        [StringLength(100)]
        public string? UserGuid { get; set; }
        
        /// <summary>
        /// Código global do funcionário
        /// </summary>
        [StringLength(100)]
        public string? GlobalEmployeeCode { get; set; }
        
        #endregion

        #region Informações Pessoais
        
        /// <summary>
        /// Email do usuário
        /// </summary>
        [Required]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;
        
        /// <summary>
        /// Nome do usuário
        /// </summary>
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        #endregion

        #region Relacionamento com Área e Função
        
        /// <summary>
        /// Identificador da área do usuário
        /// </summary>
        public int? AreaID { get; set; }
        
        /// <summary>
        /// Função/cargo do usuário
        /// </summary>
        [StringLength(100)]
        public string? Function { get; set; }
        
        #endregion

        #region Status e Auditoria
        
        /// <summary>
        /// Data de criação do registro
        /// </summary>
        [Required]
        public DateTime CreatedAt { get; set; }
        
        /// <summary>
        /// Data do último login
        /// </summary>
        public DateTime? LastLoginAt { get; set; }
        
        /// <summary>
        /// Indica se o usuário está ativo
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        #endregion

        #region Propriedades de Navegação
        
        /// <summary>
        /// Área do usuário
        /// </summary>
        public virtual Area? Area { get; set; }

        /// <summary>
        /// Perfil do usuário
        /// </summary>
        public ICollection<UserSystemProfile> UserSystemProfiles { get; set; } = new List<UserSystemProfile>();

        #endregion
    }
} 