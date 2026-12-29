using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class ClientSearchResultDto
    {
            public int? ClientID {get;set;}
            public string? OrgName {get;set;}
            public string? EntityName {get;set;}
            public int? DocumentTypeID  {get;set;}
            public string? DocumentNumber {get;set;}
            public string? OrgRegNumber    {get;set;}
            public int? StatusID {get;set;}
            public DateTime? CreatedDate {get;set;}
            public DateTime? ModifiedDate {get;set;}
            public string? Address {get;set;}

            public string? City { get; set; }

            public string? State { get; set; }
            public int? ExecutiveUserID {get;set;}
            public string? ExecutiveUserEmail  {get;set;}
            public string? ExecutiveUserName {get;set;}
            public bool? ExecutiveOwner  {get;set;}
            public int? RegistrationCenterUserID {get;set;}
            public string? RegistrationCenterUserEmail {get;set;}
            public string? RegistrationCenterUserName {get;set;}
            public bool? isFix   {get;set;}
            public bool? ClientManagementActiveStatus {get;set;}
            public bool? ClientManagementAcceptStatus { get; set; }
            public string? IntegationControlExceptionsMsgs { get; set; }
            public int? RegisterTotal { get; set; }

    }
}
