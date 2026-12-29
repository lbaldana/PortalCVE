using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{

    /// <summary>
    /// Tipos de BCK (Business Continuity & Key Personnel)
    /// Valores: Auditoria e Não Auditoria
    /// </summary>
    [Table("BCKBusinessTypes", Schema = "Client")]
    public class BCKBusinessTypes
    {
        #region Chave Primária

        /// <summary>
        /// Identificador único do tipo de Business de BCK
        /// </summary>
        [Key]
        public int BCKBusinessTypeId { get; set; }

        #endregion

        #region Informações Básicas

        /// <summary>
        /// Nome do tipo de Business do BCK
        /// </summary>
        [Required]
        [StringLength(200)]
        public string Business { get; set; } = string.Empty;

        /// <summary>
        /// Código do tipo de Business do BCK 
        /// </summary>
        [Required]
        public int Code { get; set; }

        #endregion

        #region Auditoria

        /// <summary>
        /// Data de criação do registro
        /// </summary>
        public DateTime CreatedDate { get; set; }

        #endregion
    }
}
