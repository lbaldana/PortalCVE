using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Opportunity.Domain.Interfaces.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class OpportunityDashboardRepository : GenericRepository<DataEntry.Opportunity.Domain.Entities.OpportunityDashboard>, IOpportunityDashboardRepository
    {
        public OpportunityDashboardRepository(DataEntryDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<OpportunityDashboard>> MyDashboard(string? email, string? manager, string? opportunityId)
        {
            // Prepara padrões de LIKE
            var emailParam = string.IsNullOrWhiteSpace(email) ? null : $"%{email.Trim()}%";

            var managerParam = string.IsNullOrWhiteSpace(manager) ? null: manager.Trim();

            var opportunityIdParam = string.IsNullOrWhiteSpace(opportunityId) ? null : opportunityId.Trim();

            var sql = @"
                select 
                    distinct
                    opd.idOppDashboardIX
                   ,opd.OppID
                   ,opd.OpportunityJupiterID
                   ,opd.Codigo
                   ,opd.Projeto
                   ,opd.Cliente
                   ,opd.Socio
                   ,opd.Gerente
                   ,opd.Smartnet
                   ,opd.[DESC]
                   ,opd.DCCS
                   ,opd.BCK
                   ,opd.DRMS
                   ,opd.PAF
                   ,opd.Cotacao
                   ,opd.Engagement
                   ,opd.CLM
                   ,opd.Programacao
                   ,opd.DiasAtivos
                   ,opd.SplitIdJupiter
                   ,opd.SplitGUIDJupiter
                   ,opd.OrgId
                   ,opd.SmartnetStatus
                    ,opd.BCKStatus
                    ,opd.DRMSStatus
                    ,opd.PAFStatus
                    ,opd.EngagementStatus
                    ,opd.[DESCStatus]
                from
	                opportunity.Opportunitydashboard opd
                LEFT JOIN 
                    Opportunity.OpportunitySecurityAccess AS osa
                ON 
                    osa.OppId = opd.OppId
                WHERE 
                    (@Email IS NULL OR LEN(@Email) = 0  OR osa.UserEmail LIKE @Email)
                AND 
                    (@Manager IS NULL OR LEN(@Manager) = 0 OR opd.Gerente = @Manager)
                AND
                    (@OpportunityId IS NULL OR LEN(@OpportunityId) = 0 OR CAST(opd.Codigo AS VARCHAR(50)) = @OpportunityId
                )
            ";

            var parameters = new[]
             {
                new SqlParameter("@Email", (object?)emailParam ?? DBNull.Value),

                new SqlParameter("@Manager", (object?)managerParam ?? DBNull.Value),

                new SqlParameter("@OpportunityId", (object?)opportunityIdParam ?? DBNull.Value)
            };

            var result = await _context.Database
                .SqlQueryRaw<OpportunityDashboard>(sql, parameters)  // <<-- aqui muda para SqlQueryRaw
                .ToListAsync();

            return result;
        }



        public async Task<bool> SaveSRMid(long idOppDashboardIX, string srmId)
        {
            string desc = "yellow";
            string descstatus = "Pendente de sincronização";
            if (srmId == "NO")
            {
                desc = "green";
                descstatus = "isento";
            }
            try
            {
                var rows = await _context.Database.ExecuteSqlInterpolatedAsync($@"
DECLARE @OppID INT, @OpportunityJupiterID varchar(250);

-- Busca a chave natural na origem
SELECT
    @OppID = d.OppID,
    @OpportunityJupiterID = d.OpportunityJupiterID
FROM Opportunity.OpportunityDashboard AS d
WHERE d.idOppDashboardIX = {idOppDashboardIX};


    -- Tenta atualizar (segurando locks para evitar inserção concorrente duplicada)
    UPDATE c WITH (UPDLOCK, HOLDLOCK)
    SET
        c.SrmId         = {srmId}
    FROM Opportunity.OpportunityDashComplementos AS c
    WHERE c.OppID = @OppID
      AND c.OpportunityJupiterID = @OpportunityJupiterID;

    IF @@ROWCOUNT = 0
    BEGIN
        INSERT INTO Opportunity.OpportunityDashComplementos
            (OppID, OpportunityJupiterID, SrmId)
        VALUES
            (@OppID, @OpportunityJupiterID, {srmId});
    END

    UPDATE Opportunity.OpportunityDashboard
            SET SrmId = {srmId}, [DESC] = {desc},[DESCStatus] = {descstatus}  
            WHERE idOppDashboardIX = {idOppDashboardIX}");


                return rows > 0;
            }
            catch (DbUpdateException ex)
            {
                // logar ex, se necessário
                return false;
            }
        }

        // Aqui você pode adicionar métodos específicos para OpportunityDashboard, se necessário

        public async Task<IEnumerable<string>> GetAllManagersAsync()
        {
            return await _context.Set<OpportunityDashboard>()
            .Where(x => !string.IsNullOrEmpty(x.Gerente))
            .Select(x => x.Gerente)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();
        }
    }
}
