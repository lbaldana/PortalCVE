using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Entities
{

    [Table("ClientManagement", Schema = "Client")]
    public class ClientManagement
    {
        [Key]
        public int ClientManagementId { get; set; }

        public int? ClientId { get; set; }

        [Required]
        [StringLength(128)]
        public string TaxId { get; set; }

        [Required]
        [StringLength(255)]
        public string ClientName { get; set; }

        [Required]
        [StringLength(255)]
        public string UserEmail { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public DateTime ModifiedDate { get; set; }

        public string? ClientContentBefore { get; set; }

        [Required]
        public string ClientContentAfter { get; set; }

        [StringLength(255)]
        public string? UserAcceptEmail { get; set; }

        public DateTime? UserAcceptDate { get; set; }

        public string? Comment { get; set; }

        public bool? AcceptStatus { get; set; }

        [Required]
        public bool ActiveStatus { get; set; }
    }


}
