using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace DataEntry.Integration.Domain.Entities
{
    /// <summary>
    /// Tipos de integração/sistemas (ex: DRMS, DCCS, DESC, BCK, LG, SAP)
    /// </summary>
    [Table("IntegrationType", Schema = "Integration")]
    public class IntegrationType
    {
        [Key]
        public int IntegrationTypeID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(255)]
        public string? Endpoint { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        // Navegação
        public virtual ICollection<IntegrationControl> IntegrationControls { get; set; } = new List<IntegrationControl>();
    }
} 