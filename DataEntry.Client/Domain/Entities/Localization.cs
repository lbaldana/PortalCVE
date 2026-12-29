using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Localização - Países e regiões
    /// América do Sul
    /// América do Norte
    /// Europa, Ásia
    /// Códigos ISO
    /// </summary>
    [Table("Localization", Schema = "Client")]
    public class Localization
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único da localização (auto-increment)
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LocalizationID { get; set; }
        
        /// <summary>
        /// ID da região (chave auxiliar para relacionamentos)
        /// </summary>
        public int RegionID { get; set; }
        
        #endregion

        #region Informações da Localização
        
        /// <summary>
        /// Nome da localização/país
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Código ISO do país (ex: BR, AR, CL)
        /// </summary>
        [StringLength(10)]
        public string? IsoCode { get; set; }

        /// <summary>
        /// Código da região (América do Sul, América do Norte, etc.)
        /// </summary>
        [StringLength(50)]
        public string? RegionCode { get; set; }
        
        #endregion

        #region Status e Auditoria
        
        /// <summary>
        /// Indica se a localização está ativa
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