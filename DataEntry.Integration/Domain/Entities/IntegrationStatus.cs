using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace DataEntry.Integration.Domain.Entities
{
    /// <summary>
    /// Status possíveis de integração (ex: Accepted, Conflict, Not_Accepted, Pending, Under_Review)
    /// </summary>
    [Table("IntegrationStatus", Schema = "Integration")]
    public class IntegrationStatus
    {
        [Key]
        public int StatusID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsSuccess { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        // Navegação
        public virtual ICollection<IntegrationControl> SendStatusControls { get; set; } = new List<IntegrationControl>();
        public virtual ICollection<IntegrationControl> ReturnStatusControls { get; set; } = new List<IntegrationControl>();
    }
} 