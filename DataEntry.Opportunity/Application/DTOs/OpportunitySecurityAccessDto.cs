
using System;
using System.ComponentModel.DataAnnotations;

namespace DataEntry.Opportunity.Application.DTOs
{
    public class OpportunitySecurityAccessDto
    {

        public long Id { get; set; }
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