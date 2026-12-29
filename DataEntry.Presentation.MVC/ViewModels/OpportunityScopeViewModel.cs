//using Microsoft.AspNetCore.Mvc.Rendering;
//using System.ComponentModel.DataAnnotations;

//namespace DataEntry.Presentation.MVC.ViewModels
//{


//    public class OpportunityScopeViewModel
//    {
//        // Dropdowns
//        [Display(Name = "OpportunitySource", Description = "OpportunitySourceDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string OpportunitySource { get; set; }
//        public List<SelectListItem> OpportunitySourceList 
//        {
//            get
//            {
//                return new List<SelectListItem>
//                {
//                    new SelectListItem { Text = OpportunitySource, Value = OpportunitySource, Selected = true }
//                };
//            }
//        }

//        [Display(Name = "OpportunityIdentifier", Description = "OpportunityIdentifierDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string OpportunityIdentifier { get; set; }
//        public List<SelectListItem> OpportunityIdentifierList {
//            get
//            {
//                return new List<SelectListItem>
//                {
//                    new SelectListItem { Text = OpportunityIdentifier, Value = OpportunityIdentifier, Selected = true }
//                };
//            }
//        }

//        [Display(Name = "IsFrameworkAgreement", Description = "IsFrameworkAgreementDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public bool IsFrameworkAgreement { get; set; } // Yes/No (MSA)

//        [Display(Name = "MSAType", Description = "MSATypeDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string MsaType { get; set; } // Parent/Child


//        [Display(Name = "ExpectedAmount", Description = "ExpectedAmountDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string ExpectedAmount { get; set; }
//        public List<SelectListItem> ExpectedAmountList 
//        {
//            get
//            {
//                return new List<SelectListItem>
//                {
//                    new SelectListItem { Text = ExpectedAmount, Value = ExpectedAmount, Selected = true }
//                };
//            }
//        }
        
        
//        [Display(Name = "Confidentiality", Description = "ConfidentialityDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string? Confidentiality { get; set; }
//        public List<SelectListItem> ConfidentialityList 
//        {
//            get
//            {
//                return new List<SelectListItem>
//                {
//                    new SelectListItem { Text = Confidentiality, Value = Confidentiality, Selected = true }
//                };
//            }
//        }

//        [Display(Name = "StartDate", Description = "StartDateDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public DateTime? StartDate { get; set; }

//        [Display(Name = "EndDate", Description = "EndDateDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public DateTime? EndDate { get; set; }

//        [Display(Name = "IsInnovationService", Description = "IsInnovationServiceDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        // Yes/No fields
//        public bool IsInnovationService { get; set; }

//        [Display(Name = "IsNonTraditionalModel", Description = "IsNonTraditionalModelModelDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public bool IsNonTraditionalBusinessModel { get; set; }

//        [Display(Name = "InvestInInnovation", Description = "InvestInInnovationDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public bool WillDevelopInnovation { get; set; }
//        [Display(Name = "RelatedToAlliances", Description = "RelatedToAlliancesDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public bool IsRelatedToAlliances { get; set; }

//        [Display(Name = "Category", Description = "CategoryDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string Category { get; set; }
//        public List<SelectListItem> CategoryList {
//            get
//            {
//                return new List<SelectListItem>
//                {
//                    new SelectListItem { Text = Category, Value = Category, Selected = true }
//                };
//            }
//        }
        
//        [Display(Name = "Operate", Description = "OperateDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public bool? IsOperate { get; set; } // Optional
//    }

//}
