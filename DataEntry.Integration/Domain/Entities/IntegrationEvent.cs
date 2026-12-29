using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace DataEntry.Integration.Domain.Entities
{
    /// <summary>
    /// Eventos de integração (ex: Cadastrar, Atualizar, Excluir, Validar)
    /// </summary>
    [Table("IntegrationEvent", Schema = "Integration")]
    public class IntegrationEvent
    {
        [Key]
        public int IntegrationEventID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        // Navegação
        public virtual ICollection<IntegrationControl> IntegrationControls { get; set; } = new List<IntegrationControl>();
    }
} 