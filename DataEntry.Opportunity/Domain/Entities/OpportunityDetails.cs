
//using System;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;
//namespace DataEntry.Opportunity.Domain.Entities
//{
//    [Table("OpportunityDetails", Schema = "Opportunity")]
//    public class OpportunityDetails
//    {
//        [Key]
//        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
//        public int Id { get; set; }

//        public int OpportunityId { get; set; }

//        public string OpportunitySource { get; set; }
//        public string OpportunityIdentifier { get; set; }
//        public bool IsFrameworkAgreement { get; set; }
//        public string MsaType { get; set; }
//        public string ExpectedAmount { get; set; }
//        public string? Confidentiality { get; set; }
//        public DateTime? StartDate { get; set; }
//        public DateTime? EndDate { get; set; }
//        public bool IsInnovationService { get; set; }
//        public bool IsNonTraditionalBusinessModel { get; set; }
//        public bool WillDevelopInnovation { get; set; }
//        public bool IsRelatedToAlliances { get; set; }
//        public string Category { get; set; }
//        public bool? IsOperate { get; set; }

//        [ForeignKey("OpportunityId")]
//        public virtual Opportunity? Opportunity { get; set; }
//    }

//}