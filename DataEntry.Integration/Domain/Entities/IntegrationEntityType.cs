using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace DataEntry.Integration.Domain.Entities
{
    /// <summary>
    /// Tipos de entidades que podem ter integração (ex: Cliente, Oportunidade, BCK)
    /// </summary>
    [Table("IntegrationEntityType", Schema = "Integration")]
    public class IntegrationEntityType
    {
        [Key]
        public int EntityTypeID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(100)]
        public string? TableName { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        // Navegação
        public virtual ICollection<IntegrationControl> IntegrationControls { get; set; } = new List<IntegrationControl>();
    }
} 