
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;
//namespace DataEntry.Opportunity.Domain.Entities
//{
//    [Table("OpportunityManagementData", Schema = "Opportunity")]
//    public class OpportunityManagementData
//    {
//        [Key]
//        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
//        public int Id { get; set; }

//        public int OpportunityId { get; set; }

//        public string OpportunityOwner { get; set; }
//        public string? OpportunityDirector { get; set; }
//        public string BusinessLine { get; set; }
//        public string ServiceLine { get; set; }
//        public string OpportunityPartner { get; set; }
//        public string Office { get; set; }
//        public string Department { get; set; }
//        public string SGO { get; set; }

//        [ForeignKey("OpportunityId")]
//        public virtual Opportunity? Opportunity { get; set; }
//    }

//}