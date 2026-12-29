using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Executivos do cliente que precisam de BCK
    /// CEO, CFO, CIO, COO, Sócio, Administrador, Presidente, Conselheiro
    /// </summary>
    [Table("BCKPerson", Schema = "Client")]
    public class BCKPerson
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do pessoal BCK
        /// </summary>
        [Key]
        public int BCKPersonID { get; set; }
        
        #endregion

        #region Chaves Estrangeiras
        
        /// <summary>
        /// Identificador da pessoa (dados pessoais únicos)
        /// </summary>
        public int PersonID { get; set; }
        
        /// <summary>
        /// Identificador do cliente (qual empresa)
        /// </summary>
        public int ClientID { get; set; }
        
        /// <summary>
        /// Identificador do tipo de pessoal (CEO, CFO, etc.)
        /// </summary>
        public int BCKPersonnelTypeId { get; set; }

        /// <summary>
        /// Descrição do que essa pessoa representa no cliente
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
        /// <summary>
        /// Identificador do BCK (qual BCK foi realizado)
        /// </summary>
        public int BCKId { get; set; }
        
        #endregion

        #region Status
        
        /// <summary>
        /// Indica se o pessoal está ativo
        /// </summary>
        public bool IsActive { get; set; }

        #endregion

        #region BCK Validade

        public DateTime? Date_Expiration_BCK_Normal { get; set; }
        public DateTime? Date_Expiration_BCK_Adicional { get; set; }
        public DateTime? Date_Expiration_BCK_Sancoes { get; set; }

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
        /// Dados pessoais da pessoa
        /// </summary>
        public virtual Person? Person { get; set; }
        
        /// <summary>
        /// Cliente relacionado
        /// </summary>
        public virtual ClientInfo? Client { get; set; }
        
        /// <summary>
        /// Tipo de pessoal (CEO, CFO, etc.)
        /// </summary>
        public virtual BCKPersonnelTypes? BCKPersonnelType { get; set; }
        
        /// <summary>
        /// BCK relacionado
        /// </summary>
        public virtual BCK? BCK { get; set; }
        
        #endregion
    }
} 