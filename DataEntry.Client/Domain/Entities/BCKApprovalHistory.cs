using DataEntry.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Historico de Aprovação do BCK
    /// </summary>
    [Table("BCKApprovalHistory", Schema = "Client")]
    public  class BCKApprovalHistory
    {
        [Key]
        public int BCKApprovalHistoryId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        public int? BCKId { get; set; }

        [Required]
        public int ApprovalStatusId { get; set; }

        [StringLength(800)]
        public string? ReasonReject { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        #region Propriedades de Navegação
        /// <summary>
        /// User relacionado
        /// </summary>
        public virtual User? User { get; set; }

        #endregion
    }
}
