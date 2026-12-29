using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class ClientManageDto
    {

        public int ClientID { get; set; }

        public int? DocumentTypeID { get; set; }


        public string? TaxID { get; set; }


        public string? OrgName { get; set; }


        public int? StatusID { get; set; }


        public int? ExecutiveUserID { get; set; }
        public string? ExecutiveUserEmail { get; set; }


        public string? ExecutiveUserName { get; set; }


        public int? RegistrationCenterUserID { get; set; }
        public string? RegistrationCenterUserName { get; set; }
        public string? RegistrationCenterUserEmail { get; set; }
        public string? IntegationControlExceptionsMsgs { get; set; }

        public bool? ClientManagementActiveStatus { get; set; }
        public bool? ClientManagementAcceptStatus { get; set; }

        
        public bool? isFix { get; set; }

        public bool? isBCKFinalizado { get; set; }

        public string? PeopleSurveyStatusTag { get; set; }

        public string? FlagJaExisteJupiter { get; set; }

        public string? GMDM_ID { get; set; }

        public bool? UrgentBilling { get; set; }
        public DateTime? CreatedDate { get; set; }

        public DateTime? PortalRequestDate { get; set; }

        public DateTime? PortalModifiedDate { get; set; }

        public int? PortalModifiedUserId { get; set; }
    }
}
