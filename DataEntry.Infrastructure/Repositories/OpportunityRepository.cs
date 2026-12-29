using DataEntry.Client.Domain.Entities;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Opportunity.Domain.Interfaces.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class OpportunityRepository : GenericRepository<DataEntry.Opportunity.Domain.Entities.Opportunity>, IOpportunityRepository
    {
        public OpportunityRepository(DataEntryDbContext context) : base(context)
        {
        }


        public async Task<IEnumerable<OpportunitySearchResultDto>> SearchMyOpportunities(string? email, string? documentNumber, string? clientName, string? opportunityId, string? engagement)
        {

            // Prepara padrões de LIKE
            var emailParam = string.IsNullOrWhiteSpace(email) ? null : $"%{email.Trim()}%";
            var documentNumberParam = string.IsNullOrWhiteSpace(documentNumber) ? null : $"%{documentNumber.Trim()}%";
            var clientNameParam = string.IsNullOrWhiteSpace(clientName) ? null : $"%{clientName.Trim()}%";
            var opportunityIdParam = string.IsNullOrWhiteSpace(opportunityId) ? null : $"%{opportunityId.Trim()}%";
            var engagementParam = string.IsNullOrWhiteSpace(engagement) ? null : $"%{engagement.Trim()}%";

            //            var sql = @"
            //            SELECT DISTINCT
            //                o.OpportunityId
            //                ,o.DocumentTypeId
            //                ,o.DocumentNumber
            //                ,o.OppID
            //                ,o.OppDesc
            //                ,o.OppLongDesc
            //                ,o.OrgID
            //                ,o.OrgName
            //                ,o.ContactID
            //                ,o.ContactName
            //                ,o.ReferralUserId
            //                ,o.ReferralUserName
            //                ,o.ReferralUserSurname
            //                ,o.OppStatusDate
            //                ,o.OppSourceID
            //                ,o.IMOID
            //                ,o.IMODesc
            //                ,o.OppStatusID
            //                ,o.OppStatusDesc
            //                ,o.CreatedDate
            //                ,o.ModifiedDate
            //                ,o.PercentageComplete
            //                ,o.OppChanceID
            //                ,o.SLSectorID
            //                ,o.SLSectorDesc
            //                ,o.OppCode
            //                ,o.CompanyTypeID
            //                ,o.CompanyTypeDesc
            //                ,o.OrgKeyAccountTypeID
            //                ,o.Confidential
            //                ,o.CurrencyID
            //                ,o.OppStatusReason
            //                ,o.OppDeadlineDate
            //                ,o.OppStatusDropDownReason
            //                ,o.OppHoursDays
            //                ,o.GlobalID
            //                ,o.LocalID
            //                ,o.CampaignID
            //                ,o.IsSensitiveOppFee
            //                ,o.IsSensitiveOppName
            //                ,o.IsSensitiveOppDesc
            //                ,o.IsSensitiveReasonWLA
            //                ,o.IsSensitivePrimaryClientContact
            //                ,o.IsSensitivePrimaryClientContactPosition
            //                ,o.IsSensitiveServiceLine
            //                ,o.OppExpectedRisk
            //                ,o.OppEvaluationType
            //                ,o.OppBIDNumber
            //                ,o.OppModalityID
            //                ,o.mi
            //                ,o.ParentOppID
            //                ,o.OppClientDepartment
            //                ,o.OppExecutionSite
            //                ,o.MSAIsFrameworkAgreement
            //                ,o.MSAType
            //                ,o.MSAAmount
            //                ,o.MSAStartDate
            //                ,o.MSACloseDate
            //                ,o.OpportunityIDJupiter
            //                ,o.OpportunityGUID
            //                ,o.Engagement
            //                ,o.EngagementProjectName
            //            FROM 
            //                Opportunity.Opportunity AS o
            //            INNER JOIN 
            //                Opportunity.OpportunitySecurityAccess AS osa
            //            ON osa.OpportunityId = o.OpportunityId
            //            WHERE 
            //                  (@Email IS NULL          OR LEN(@Email) = 0          OR osa.UserEmail LIKE @Email)
            //              AND (@DocumentNumber IS NULL OR LEN(@DocumentNumber) = 0 OR o.DocumentNumber LIKE @DocumentNumber)
            //              AND (@ClientName IS NULL     OR LEN(@ClientName) = 0     OR o.OrgName LIKE @ClientName)
            //              AND (@OpportunityId IS NULL  OR o.OpportunityId = @OpportunityId)
            //              AND (@Engagement IS NULL     OR LEN(@Engagement) = 0     OR o.Engagement LIKE @Engagement)
            //";

            var sql = @"
                select 
                    distinct
                    opp.OpportunityID
	                ,opp.[OpportunityIDJupiter]
	                ,opp.[OrgName]
	                ,cli.[DocumentNumber]
	                ,cli.[Group]
	                ,cli.[BusinessUnit]
	                ,opp.[OppDesc]
	                ,ops.PartnerUserName as [Partner]
	                ,ops.ManagerUserName as [Manager]
	                ,opp.OppStatusDesc
	                ,'' as [Link]
                from
	                opportunity.opportunity opp
                LEFT join
	                client.client cli
                on
	                cli.OrgId = opp.OrgId
                INNER JOIN 
                    Opportunity.OpportunitySecurityAccess AS osa
                ON 
                    osa.OppId = opp.OppId
                inner join
                    opportunity.tblOpportunityService ops
                on
                    ops.OppId = opp.OppId and ops.OppServiceTypeId = 1 --PAI
                WHERE 
                        (@Email IS NULL          OR LEN(@Email) = 0          OR osa.UserEmail LIKE @Email)
                    AND (@DocumentNumber IS NULL OR LEN(@DocumentNumber) = 0 OR opp.DocumentNumber LIKE @DocumentNumber)
                    AND (@ClientName IS NULL     OR LEN(@ClientName) = 0     OR opp.OrgName LIKE @ClientName)
                    AND (@OpportunityId IS NULL  OR opp.OpportunityIDJupiter LIKE @OpportunityId)
                    AND (@Engagement IS NULL     OR LEN(@Engagement) = 0     OR opp.Engagement LIKE @Engagement)
            ";

            var parameters = new[]
            {
            new SqlParameter("@Email",          (object?)emailParam          ?? DBNull.Value),
            new SqlParameter("@DocumentNumber", (object?)documentNumberParam ?? DBNull.Value),
            new SqlParameter("@ClientName",     (object?)clientNameParam     ?? DBNull.Value),
            new SqlParameter("@OpportunityId",  (object?)opportunityIdParam     ?? DBNull.Value),
            new SqlParameter("@Engagement",     (object?)engagementParam     ?? DBNull.Value),
        };


            var result = await _context.Database
                .SqlQueryRaw<OpportunitySearchResultDto>(sql, parameters)  // <<-- aqui muda para SqlQueryRaw
                .ToListAsync();

            return result;

            //var result = await _context.Set<OpportunitySearchResultDto>()
            //    .FromSqlRaw(sql, parameters)
            //    .AsNoTracking()
            //    .ToListAsync();

            //return result;
        }
    }
}
