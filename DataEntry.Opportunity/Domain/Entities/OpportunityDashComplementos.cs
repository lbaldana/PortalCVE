
//using System;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;
//namespace DataEntry.Opportunity.Domain.Entities
//{

//    [Table("OpportunityDashComplementos", Schema = "Opportunity")]
//    public class OpportunityDashComplementos
//    {
//        [Key]
//        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
//        public int OpportunityDashComplementosId { get; set; }

//        public int? OppID { get; set; }
//        public string? OpportunityJupiterID { get; set; }

//        public DateTime? CreatedDate { get; set; }

//        [StringLength(255)]
//        public string SrmId { get; set; }

//        [StringLength(255)]
//        public string SrmStatus { get; set; }

//        public DateTime? SrmModifiedDate { get; set; }

//        [StringLength(255)]
//        public string DESCid { get; set; }

//        [StringLength(255)]
//        public string DESCStatus { get; set; }

//        public DateTime? DESCModifiedDate { get; set; }


//        [StringLength(255)]
//        public string DCCSid { get; set; }

//        [StringLength(255)]
//        public string DCCSStatus { get; set; }

//        public DateTime? DCCSModifiedDate { get; set; }




//    }


//}