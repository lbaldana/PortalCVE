
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Opportunity.Domain.Entities
{
    [Table("OpportunitySecurityAccess", Schema = "Opportunity")]
    public class OpportunitySecurityAccess
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [ForeignKey("OpportunityId")]
        public int OpportunityId { get; set; }
        public string OppEngagementFolderName { get; set; }
        public string ServiceProjectName { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string FunctionDesc { get; set; }
        public string OfficeDesc { get; set; }
        public long UserID_SmartNet { get; set; }
        public string TipoAcesso { get; set; }

    }

}