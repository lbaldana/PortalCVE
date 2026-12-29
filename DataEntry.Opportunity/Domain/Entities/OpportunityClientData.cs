
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace DataEntry.Opportunity.Domain.Entities
//{
//    [Table("OpportunityClientData", Schema = "Opportunity")]
//    public class OpportunityClientData
//    {
//        [Key]
//        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
//        public int Id { get; set; }

//        public int OpportunityId { get; set; }

//        public int DocumentTypeId { get; set; }

//        public string DocumentNumber { get; set; }

//        public string OrgName { get; set; }

//        public string ClientName { get; set; }

//        public string OrgRegNumber { get; set; }


        

//        public string ParentOrganization { get; set; }
//        public string MainClientContract { get; set; }
//        public string ClientContractRole { get; set; }

//        [ForeignKey("OpportunityId")]
//        public virtual Opportunity? Opportunity { get; set; }

//    }

//}