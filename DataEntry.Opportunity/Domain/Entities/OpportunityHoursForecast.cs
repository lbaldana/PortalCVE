
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;
//namespace DataEntry.Opportunity.Domain.Entities
//{
//    [Table("OpportunityHoursForecast", Schema = "Opportunity")]
//    public class OpportunityHoursForecast
//    {
//        [Key]
//        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
//        public int Id { get; set; }


//        public int OpportunityId { get; set; }

//        public string TotalHours { get; set; }
//        public string NonRecurringHours { get; set; }
//        public string NonRecurringContingency { get; set; }
//        public string RecurringHours { get; set; }
//        public string RecurringContingency { get; set; }

//        [ForeignKey("OpportunityId")]
//        public virtual Opportunity? Opportunity { get; set; }
//    }

//}