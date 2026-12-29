//using DataEntry.Client.Domain.Entities;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using System.ComponentModel.DataAnnotations;

//namespace DataEntry.Presentation.MVC.ViewModels
//{

//    public class OpportunityManagementDataViewModel
//    {
//        [Display(Name = "OpportunityOwner", Description = "OpportunityOwnerDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string OpportunityOwner { get; set; }

//        [Display(Name = "OpportunityDirector", Description = "OpportunityDirectorDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string? OpportunityDirector { get; set; }

//        [Display(Name = "BusinessLine", Description = "BusinessLineDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string BusinessLine { get; set; }

//        [Display(Name = "ServiceLine", Description = "ServiceLineDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string ServiceLine { get; set; }

//        [Display(Name = "OpportunityPartner", Description = "OpportunityPartnerDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string OpportunityPartner { get; set; }

//        [Display(Name = "Office", Description = "OfficeDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string Office { get; set; }

//        [Display(Name = "Department", Description = "DepartmentDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string Department { get; set; }

//        [Display(Name = "SGO", Description = "SGODescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
//        public string SGO { get; set; }


//        public List<SelectListItem> OpportunityOwnerList
//        {
//            get
//            {
//                return new List<SelectListItem>
//                {
//                    new SelectListItem { Text = OpportunityOwner, Value = OpportunityOwner, Selected = true }
//                };
//            }
//        }
//        public List<SelectListItem> OpportunityDirectorList
//        {
//            get
//            {
//                return new List<SelectListItem>
//                {
//                    new SelectListItem { Text = OpportunityDirector, Value = OpportunityDirector, Selected = true }
//                };
//            }
//        }

//        public List<SelectListItem> BusinessLineList
//        {
//            get
//            {
//                return new List<SelectListItem>
//                {
//                    new SelectListItem { Text = BusinessLine, Value = BusinessLine, Selected = true }
//                };
//            }
//        }

//        public List<SelectListItem> ServiceLineList
//        {
//            get
//            {
//                return new List<SelectListItem>
//                {
//                    new SelectListItem { Text = ServiceLine, Value = ServiceLine, Selected = true }
//                };
//            }
//        }

//        public List<SelectListItem> OpportunityPartnerList
//        {
//            get
//            {
//                return new List<SelectListItem>
//                {
//                    new SelectListItem { Text = OpportunityPartner, Value = OpportunityPartner, Selected = true }
//                };
//            }
//        }

//        public List<SelectListItem> OfficeList
//        {
//            get
//            {
//                return new List<SelectListItem>
//                {
//                    new SelectListItem { Text = Office, Value = Office, Selected = true }
//                };
//            }
//        }

//        public List<SelectListItem> DepartmentList
//        {
//            get
//            {
//                return new List<SelectListItem>
//                {
//                    new SelectListItem { Text = Department, Value = Department, Selected = true }
//                };
//            }
//        }

//        public List<SelectListItem> SGOList
//        {
//            get
//            {
//                return new List<SelectListItem>
//                {
//                    new SelectListItem { Text = SGO, Value = SGO, Selected = true }
//                };
//            }

//        }
//    }

//}
