using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Services;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Enums;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.ValueObjects;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Shared.Common.Extensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;

namespace DataEntry.Infrastructure.Repositories
{
    public class ClientRepository(DataEntryDbContext context) : GenericRepository<ClientInfo>(context), IClientRepository
    {
        public async Task<(IEnumerable<ClientInfo> Clients, int TotalCount)> SearchClientsAsync(
             string? orgRegNumber = null,
             string? taxID = null,
             string? companyName = null,
             int? statusID = null,
             string? address = null,
             int page = 1,
             int pageSize = 50)
        {
            var query = _context.Set<ClientInfo>().AsQueryable();

            // Filtros adicionais
            if (!string.IsNullOrEmpty(orgRegNumber))
                query = query.Where(c => c.OrgRegNumber == orgRegNumber);

            if (!string.IsNullOrEmpty(taxID))
                query = query.Where(c => c.TaxID.Replace("-", "").Replace(".", "").Replace("/", "") == taxID);

            if (!string.IsNullOrEmpty(companyName))
                query = query.Where(c => EF.Functions.Like(c.OrgName, $"%{companyName}%"));

            if (statusID != null)
                query = query.Where(c => c.StatusID == statusID);

            // O campo Endereçco do filtro serve para procurar por cidade ou estado também
            if (!string.IsNullOrEmpty(address))
            {
                query = query.Where(c =>
                    EF.Functions.Like(c.Address, $"%{address}%") ||
                    EF.Functions.Like(c.City, $"%{address}%") ||
                    EF.Functions.Like(c.State, $"%{address}%")
                );
            }

            var totalCount = await query.CountAsync();

            var clients = await query
                //.Skip((page - 1) * pageSize)
                //.Take(pageSize)
                .ToListAsync();

            return (clients, totalCount);
        }




        /// <summary>
        /// Busca todos os usuários sem nenhuma regra de negócio
        /// </summary>
        /// <param name="orgRegNumber"></param>
        /// <param name="taxID"></param>
        /// <param name="companyName"></param>
        /// <param name="statusID"></param>
        /// <param name="address"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<IEnumerable<ClientSearchResultDto>> SearchAllClientsWithoutRulesAsync(
            string? orgRegNumber = null,
            string? taxID = null,
            string? companyName = null,
            string? entityName = null,
            int? statusID = null,
            string? address = null,
            int? userID = null,
            int? pageNumber = 1,
            int? pageSize = 100
            )
        {
            // Prepara padrões de LIKE
            var orgRegNumberParam = string.IsNullOrWhiteSpace(orgRegNumber) ? null : $"%{orgRegNumber.Trim()}%";
            var taxIDParam = string.IsNullOrWhiteSpace(taxID) ? null : $"%{taxID.Trim()}%";
            var companyNameParam = string.IsNullOrWhiteSpace(companyName) ? null : $"%{companyName.Trim()}%";
            var entityNameParam = string.IsNullOrWhiteSpace(entityName) ? null : $"%{entityName.Trim()}%";
            var statusIDParam = statusID;
            var addressParam = string.IsNullOrWhiteSpace(address) ? null : $"%{address.Trim()}%";
            //var emailParam = string.IsNullOrWhiteSpace(executiveUserEmail) ? null : $"%{executiveUserEmail.Trim()}%";
            var pageNumberParam = pageNumber;
            var pageSizeParam = pageSize;


            var sql = @"
                declare @ExecutiveUserEmail varchar(255) = null;
                if(@ExecutiveUserId is not null)
                begin
	                select @ExecutiveUserEmail = email from [identity].[user] where userid = @ExecutiveUserId
                end

                IF (@PageSize IS NULL OR @PageSize = 0)
                begin
                select 
                       count(distinct cli.clientid) as 'RegisterTotal'
                 from 
                     client.Client cli
                 left join
                     client.ClientResponsiblePersonnel crpExecutive
                 on
                     crpExecutive.ClientID = cli.ClientID and crpExecutive.ResponsibilityTypeID = 1
                 left join
                     [Identity].[User] usuExecutive on usuExecutive.UserID = crpExecutive.UserID
                 left join
                     client.ClientResponsiblePersonnel crpRegistrationCentral
                 on
                     crpRegistrationCentral.ClientID = cli.ClientID and crpRegistrationCentral.ResponsibilityTypeID = 14
                 left join
                     [Identity].[User] usuRegistrationCentral on usuRegistrationCentral.UserID = crpRegistrationCentral.UserID
                 OUTER APPLY (
                     SELECT TOP (1) cm.ActiveStatus, cm.AcceptStatus
                     FROM Client.ClientManagement cm
                     WHERE cm.ClientId = cli.ClientID
                       AND cm.ActiveStatus = 1
                     ORDER BY cm.ClientManagementId DESC
                 ) clm
                 OUTER APPLY (
                     SELECT TOP (1) ic.ExceptionsMsgs
                     FROM Integration.IntegrationControl ic
                     WHERE ic.SourceEntityID = cli.ClientID
                       AND ic.IntegrationTypeID = 5
                     ORDER BY ic.IntegrationControlID DESC
                 ) ic

                 where 
                     (@ExecutiveUserEmail IS NULL          OR LEN(@ExecutiveUserEmail) = 0          OR usuExecutive.Email LIKE @ExecutiveUserEmail)
                 and
                     (@OrgRegNumber IS NULL          OR LEN(@OrgRegNumber) = 0          OR cli.OrgRegNumber LIKE @OrgRegNumber)
                 and
                     (@TaxID IS NULL          OR LEN(@TaxID) = 0          OR cli.TaxId LIKE @TaxID)
                 and
                     (@CompanyName IS NULL          OR LEN(@CompanyName) = 0          OR cli.OrgName LIKE @CompanyName)
                 and
                     (@EntityName IS NULL          OR LEN(@EntityName) = 0          OR cli.EntityName LIKE @EntityName)
                 and
                     (@Address IS NULL          OR LEN(@Address) = 0          OR cli.Address + ' ' + cli.city + ' ' + cli.State LIKE @Address)
                 and
                     (@StatusID IS NULL   or     cli.StatusId = @StatusID)



                end

                else
                begin
                 select 
                 distinct
                      cli.ClientID, 
                     cli.OrgName,
                     cli.EntityName,
                     cli.DocumentTypeID,
                     cli.TaxId as 'DocumentNumber',
                     cli.OrgRegNumber,
                     cli.StatusID,
                     cli.CreatedDate,
                     cli.ModifiedDate,
                     cli.Address,
                     cli.City,
                     cli.State,
                     usuExecutive.UserID as 'ExecutiveUserID',
                     usuExecutive.Email as 'ExecutiveUserEmail',
                     usuExecutive.Name as 'ExecutiveUserName',
                   
                    CASE 
                        WHEN @ExecutiveUserId IS NOT NULL 
                         AND usuExecutive.UserID = @ExecutiveUserId 
                            THEN CAST(1 AS BIT)
                        ELSE CAST(0 AS BIT)
                    END AS [ExecutiveOwner],

                     usuRegistrationCentral.UserID as 'RegistrationCenterUserID',
                     usuRegistrationCentral.Email as 'RegistrationCenterUserEmail',
                     usuRegistrationCentral.Name as 'RegistrationCenterUserName',
                     isFix,
                     clm.ActiveStatus as 'ClientManagementActiveStatus',
                     clm.AcceptStatus as 'ClientManagementAcceptStatus',
                     ic.ExceptionsMsgs as 'IntegationControlExceptionsMsgs',
                     0 as 'RegisterTotal' 
     
                 from 
                     client.Client cli
                 left join
                     client.ClientResponsiblePersonnel crpExecutive
                 on
                     crpExecutive.ClientID = cli.ClientID and crpExecutive.ResponsibilityTypeID = 1
                 left join
                     [Identity].[User] usuExecutive on usuExecutive.UserID = crpExecutive.UserID
                 left join
                     client.ClientResponsiblePersonnel crpRegistrationCentral
                 on
                     crpRegistrationCentral.ClientID = cli.ClientID and crpRegistrationCentral.ResponsibilityTypeID = 14
                 left join
                     [Identity].[User] usuRegistrationCentral on usuRegistrationCentral.UserID = crpRegistrationCentral.UserID
                 OUTER APPLY (
                     SELECT TOP (1) cm.ActiveStatus, cm.AcceptStatus
                     FROM Client.ClientManagement cm
                     WHERE cm.ClientId = cli.ClientID
                       AND cm.ActiveStatus = 1
                     ORDER BY cm.ClientManagementId DESC
                 ) clm
                 OUTER APPLY (
                     SELECT TOP (1) ic.ExceptionsMsgs
                     FROM Integration.IntegrationControl ic
                     WHERE ic.SourceEntityID = cli.ClientID
                       AND ic.IntegrationTypeID = 5
                     ORDER BY ic.IntegrationControlID DESC
                 ) ic

                 where 
                     (@OrgRegNumber IS NULL          OR LEN(@OrgRegNumber) = 0          OR cli.OrgRegNumber LIKE @OrgRegNumber)
                 and
                     (@TaxID IS NULL          OR LEN(@TaxID) = 0          OR cli.TaxId LIKE @TaxID)
                 and
                     (@CompanyName IS NULL          OR LEN(@CompanyName) = 0          OR cli.OrgName LIKE @CompanyName)
                 and
                     (@EntityName IS NULL          OR LEN(@EntityName) = 0          OR cli.EntityName LIKE @EntityName)
                 and
                     (@Address IS NULL          OR LEN(@Address) = 0          OR cli.Address + ' ' + cli.city + ' ' + cli.State LIKE @Address)
                 and
                     (@StatusID IS NULL   or     cli.StatusId = @StatusID)
                order by cli.CreatedDate desc

                OFFSET (@PageNumber - 1) * @PageSize ROWS
                FETCH NEXT @PageSize ROWS ONLY;
                end


            ";

            var parameters = new[]
            {
            new SqlParameter("@ExecutiveUserId",          (object?)userID          ?? DBNull.Value),
            new SqlParameter("@OrgRegNumber", (object?)orgRegNumberParam ?? DBNull.Value),
            new SqlParameter("@TaxID", (object?)taxIDParam ?? DBNull.Value),
            new SqlParameter("@CompanyName",     (object?)companyNameParam     ?? DBNull.Value),
            new SqlParameter("@EntityName",     (object?)entityNameParam     ?? DBNull.Value),
            new SqlParameter("@StatusID",     (object?)statusIDParam     ?? DBNull.Value),
             new SqlParameter("@Address",     (object?)addressParam     ?? DBNull.Value),
            new SqlParameter("@PageNumber",  (object?)pageNumberParam     ?? DBNull.Value),
            new SqlParameter("@PageSize",     (object?)pageSize     ?? DBNull.Value),
        };


            // SAFE: All inputs are parameterized using SqlParameter (no string concatenation)
            // Fortify false positive - dynamic SQL is NOT built from user input

            var result = await _context.Database
                .SqlQueryRaw<ClientSearchResultDto>(sql, parameters)  // <<-- aqui muda para SqlQueryRaw
                .ToListAsync();

            return result;
        }

        /// <summary>
        /// Busca todos os usuários sem nenhuma regra de negócio
        /// </summary>
        /// <param name="orgRegNumber"></param>
        /// <param name="taxID"></param>
        /// <param name="companyName"></param>
        /// <param name="statusID"></param>
        /// <param name="address"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<(IEnumerable<ClientInfo> Clients, int TotalCount)> SearchAllClientsNoRulesAsync(
            string? orgRegNumber = null,
            string? taxID = null,
            string? companyName = null,
            string? entityName = null,
            int? statusID = null,
            string? address = null,
            int? userID = null
            )
        {
            var query = _context.Set<ClientInfo>().AsQueryable();

            // Filtros adicionais
            if (!string.IsNullOrEmpty(orgRegNumber))
                query = query.Where(c => c.OrgRegNumber == orgRegNumber);

            if (!string.IsNullOrEmpty(taxID))
                query = query.Where(c => c.TaxID == taxID);

            if (!string.IsNullOrEmpty(companyName))
                query = query.Where(c => EF.Functions.Like(c.OrgName, $"%{companyName}%"));

            if (!string.IsNullOrEmpty(entityName))
                query = query.Where(c => EF.Functions.Like(c.EntityName, $"%{entityName}%"));

            if (statusID != null)
                query = query.Where(c => c.StatusID == statusID);

            // O campo Endereço do filtro serve para procurar por cidade ou estado também
            if (!string.IsNullOrEmpty(address))
            {
                query = query.Where(c =>
                    EF.Functions.Like(c.Address, $"%{address}%") ||
                    EF.Functions.Like(c.City, $"%{address}%") ||
                    EF.Functions.Like(c.State, $"%{address}%")
                );
            }

            var totalCount = await query.CountAsync();

            var clients = await query
                //.Skip((page - 1) * pageSize)
                //.Take(pageSize)
                .OrderByDescending(c => c.CreatedDate)
                .Take(100)
                .ToListAsync();

            // Verifico e marco os Executivos

            // Buscar os executivos de todos os clientes
            var executiveData = await _context.Set<ClientResponsiblePersonnel>()
                .Where(crp => crp.ResponsibilityType.ResponsibilityTypeID == (int)ResponsibleTypeEnum.Executive)
                .Select(crp => new { crp.ClientID, crp.UserID })
                .ToListAsync();

            // Buscar os responsáveis Executivo de todos os clientes
            var executiveUserIds = executiveData.Select(x => x.UserID).Distinct().ToList();

            // Buscar os nomes dos usuários Executive
            var executiveUsers = await _context.Set<User>()
                .Where(u => executiveUserIds.Contains(u.UserID))
                .Select(u => new { u.UserID, u.Name, u.Email, u.Function })
                .ToListAsync();

            // Associar Executive Name e Email a cada cliente
            foreach (var client in clients)
            {
                var executive = executiveData.FirstOrDefault(x => x.ClientID == client.ClientID);

                if (executive != null)
                {
                    var user = executiveUsers.FirstOrDefault(u => u.UserID == executive.UserID);
                    if (user != null)
                    {
                        client.ExecutiveUserID = user.UserID;
                        client.ExecutiveName = user.Name;
                        client.ExecutiveEmail = user.Email;
                        client.ExecutiveArea = user.Function;
                    }
                }

                // Associar se é Executive para cada cliente
                executive = executiveData.FirstOrDefault(x => x.ClientID == client.ClientID && x.UserID == userID);

                if (executive != null)
                {
                    client.ExecutiveOwner = true;
                }
                else
                {
                    client.ExecutiveOwner = false;
                }
            }

            // Verifico e marco os usuários da Central de Cadastro

            // Buscar os responsáveis todos os clientes
            var registrationCentralData = await _context.Set<ClientResponsiblePersonnel>()
                .Where(crp => crp.ResponsibilityType.ResponsibilityTypeID == (int)ResponsibleTypeEnum.RegistrationCentral)
                .Select(crp => new { crp.ClientID, crp.UserID })
                .ToListAsync();

            var registrationCentralUserIds = registrationCentralData.Select(x => x.UserID).Distinct().ToList();

            // Buscar os nomes dos usuários da Central de Cadastro
            IEnumerable<User> registrationCentralUsers = await _context.Set<User>()
                .Where(u => registrationCentralUserIds.Contains(u.UserID))
                .Select(u => new User { UserID = u.UserID, Name = u.Name, Email = u.Email })
                .ToListAsync();

            // Associar Registration Central UserID e Name a cada cliente
            foreach (var client in clients)
            {
                var registrationCentral = registrationCentralData.FirstOrDefault(x => x.ClientID == client.ClientID);
                if (registrationCentral != null)
                {
                    var user = registrationCentralUsers.FirstOrDefault(u => u.UserID == registrationCentral.UserID);
                    if (user != null)
                    {
                        client.RegistrationCenterUserID = user.UserID;
                        client.RegistrationCenterUserName = user.Name;
                        client.RegistrationCenterUserEmail = user.Email;
                    }
                }
            }

            return (clients, totalCount);
        }

        public async Task<IEnumerable<int>> GetClientsWithPendingDataAsync()
        {
            //TODO: olhar para os campos obrigatórios de clientInfo por exemplo ClientName
            return await _context.Set<ClientInfo>()
                .Where(c => string.IsNullOrEmpty(c.EntityName))
                .Select(c => c.ClientID)
                .ToListAsync();
        }

        /// <summary>
        /// Busca entidades filhas de um cliente específico
        /// </summary>
        public async Task<IEnumerable<ClientInfo>> GetChildEntitiesAsync(int parentClientID)
        {
            return await _context.Set<ClientInfo>()
                .Where(c => c.ParentEntityID == parentClientID)
                .ToListAsync();
        }

        public async Task<IEnumerable<ClientInfo>> GetClientsByResponsibleUserAsync(int userId)
        {
            // Busca clientes através da tabela ClientResponsiblePersonnel
            // Filtra apenas registros ativos e do usuário específico
            return await _context.Set<ClientInfo>()
                .Include(c => c.Status) // Status do cliente
                .Include(c => c.ClientContacts) // Contatos do cliente
                .Include(c => c.BCKs) // BCKs relacionados com o Cliente
                    .ThenInclude(b => b.BCKPeople) // Pessoas do BCK
                        .ThenInclude(bp => bp.Person) // Dados da pessoa
                            .ThenInclude(p => p.PersonContacts) // Contatos da pessoa
                .Include(c => c.BCKs) // Pessoas do BCK
                    .ThenInclude(b => b.BCKPeople) // Pessoas do BCK (novamente para incluir o tipo)
                        .ThenInclude(bp => bp.BCKPersonnelType) // Tipo de pessoal
                .Join(
                    _context.Set<ClientResponsiblePersonnel>()
                        .Where(crp => crp.UserID == userId && 
                                crp.ResponsibilityTypeID == (int)ResponsibleTypeEnum.Executive && 
                                crp.IsActive),
                    client => client.ClientID,
                    responsible => responsible.ClientID,
                    (client, responsible) => client)
                .Distinct()
                .ToListAsync();
        }

        public async Task<ClientInfo?> GetByIdWithRelationsAsync(int id)
        {
            ClientInfo client = new ClientInfo();
            try
            {
                client = await _context.Set<ClientInfo>()
                    .AsNoTracking()
                    .Include(c => c.Status)
                    .Include(c => c.Category)
                    .Include(c => c.OrganizationType)
                    .Include(c => c.ClientProgram)
                    .Include(c => c.PrivateClientCategory)
                    .Include(c => c.Country)
                    .Include(c => c.ClientContacts)
                    .Include(c => c.BCKs)
                        .ThenInclude(b => b.BCKPeople)
                            .ThenInclude(bp => bp.Person)
                                .ThenInclude(p => p.PersonContacts)
                    .Include(c => c.BCKs)
                        .ThenInclude(b => b.BCKPeople)
                            .ThenInclude(bp => bp.BCKPersonnelType)
                    .Include(c => c.BCKs)
                        .ThenInclude(bt => bt.BCKType)
                    .FirstOrDefaultAsync(c => c.ClientID == id);
            }
            catch (Exception ex)
            {
                string a = "b";
            }

            if (client != null)
            {
                // BCK
                var listBcks = client.BCKs;

                var currentBCKEntity = new BCK();

                if (!listBcks.Any())
                {
                    currentBCKEntity = null;
                }

                var bckOpened = listBcks
                                    .Where(x => x.BCKFinalization_SN == null)
                                    .OrderByDescending(x => x.BCKId)
                                    .FirstOrDefault();

                if (bckOpened != null)
                {
                    currentBCKEntity.BCKId = bckOpened.BCKId;
                    currentBCKEntity.Business = bckOpened.Business;
                    currentBCKEntity.CreatedDate = bckOpened.CreatedDate;
                    currentBCKEntity.ModifiedDate = bckOpened.ModifiedDate;
                    currentBCKEntity.BCKTypeId = bckOpened.BCKTypeId;
                    currentBCKEntity.ClientId = bckOpened.ClientId;
                    currentBCKEntity.LastUpdate = bckOpened.LastUpdate;
                    currentBCKEntity.BCKID_SN = bckOpened.BCKID_SN;
                    currentBCKEntity.BCKCreation_SN = bckOpened.BCKCreation_SN;
                    currentBCKEntity.BCKFinalization_SN = bckOpened.BCKFinalization_SN;
                }

                if(listBcks.Any() && bckOpened == null)
                {
                    currentBCKEntity = listBcks
                                        .Where(x => x.LastUpdate.HasValue)
                                        .OrderByDescending(x => x.LastUpdate.Value)
                                        .ThenByDescending(x => x.BCKId)
                                        .FirstOrDefault();
                }

                BCKDto currentBCK = currentBCKEntity == null
                                    ? null
                                    : new BCKDto
                                    {
                                        Id = currentBCKEntity.BCKId,
                                        Business = currentBCKEntity.Business,
                                        CreatedDate = currentBCKEntity.CreatedDate,
                                        ModifiedDate = currentBCKEntity.ModifiedDate,
                                        BCKTypeId = currentBCKEntity.BCKTypeId,
                                        ClientId = currentBCKEntity.ClientId,
                                        LastUpdate = currentBCKEntity.LastUpdate,
                                        BCKID_SN = currentBCKEntity.BCKID_SN,
                                        BCKCreation_SN = currentBCKEntity.BCKCreation_SN,
                                        BCKFinalization_SN = currentBCKEntity.BCKFinalization_SN
                                    };

                client.CurrentBCKID = currentBCK?.Id ?? 0;
                client.CurrentBCK = currentBCK;
                client.BCK = currentBCK ?? new BCKDto();
                client.BCK.BCKTypeId = currentBCK?.BCKTypeId ?? 0;
                client.BCK.Business = currentBCK?.Business ?? string.Empty;

                // Buscar o UserID do responsável LCSP
                var lcspUserId = await _context.Set<ClientResponsiblePersonnel>()
                    .Where(crp => crp.ClientID == client.ClientID && crp.ResponsibilityType.ResponsibilityTypeID == (int)ResponsibleTypeEnum.LCSP)
                    .Select(crp => crp.UserID)
                    .FirstOrDefaultAsync();

                if (lcspUserId != default)
                {
                    var lcspUser = await _context.Set<User>()
                        .Where(u => u.UserID == lcspUserId)
                        .Select(u => new { u.UserID, u.Name, u.Email })
                        .FirstOrDefaultAsync();

                    client.LCSPName = lcspUser.Name;
                    client.LCSPEmail = lcspUser.Email;
                }

                // Buscar nome da entidade pai e concatenar com GUPClientID
                if (client.ParentEntityID.HasValue)
                {
                    var parentName = await _context.Set<ClientInfo>()
                        .Where(p => p.ClientID == client.ParentEntityID.Value)
                        .Select(p => p.EntityName) // ou outro campo que represente o nome
                        .FirstOrDefaultAsync();

                    //if (!string.IsNullOrEmpty(parentName))
                    //{
                    //    client.GupClientGroup = $"{client.GupClientGroup} - {parentName}";
                    //}
                }

                // Verifico e marco os Executivos

                // Buscar os executivos de todos os clientes
                var executiveData = await _context.Set<ClientResponsiblePersonnel>()
                    .Where(crp => crp.ResponsibilityType.ResponsibilityTypeID == (int)ResponsibleTypeEnum.Executive)
                    .Select(crp => new { crp.ClientID, crp.UserID })
                    .ToListAsync();

                // Buscar os responsáveis Executivo de todos os clientes
                var executiveUserIds = executiveData.Select(x => x.UserID).Distinct().ToList();

                // Buscar os nomes dos usuários Executive
                var executiveUsers = await _context.Set<User>()
                    .Where(u => executiveUserIds.Contains(u.UserID))
                    .Select(u => new { u.UserID, u.Name, u.Email, u.Function })
                    .ToListAsync();

                // Associar Executive Name e Email a cada cliente

                var executive = executiveData.FirstOrDefault(x => x.ClientID == client.ClientID);

                if (executive != null)
                {
                    var user = executiveUsers.FirstOrDefault(u => u.UserID == executive.UserID);
                    if (user != null)
                    {
                        client.ExecutiveUserID = user.UserID;
                        client.ExecutiveName = user.Name;
                        client.ExecutiveEmail = user.Email;
                        client.ExecutiveArea = user.Function;
                    }
                }

                // Verifico e marco os usuários da Central de Cadastro

                // Buscar os responsáveis todos os clientes
                var registrationCentralData = await _context.Set<ClientResponsiblePersonnel>()
                    .Where(crp => crp.ResponsibilityType.ResponsibilityTypeID == (int)ResponsibleTypeEnum.RegistrationCentral)
                    .Select(crp => new { crp.ClientID, crp.UserID })
                    .ToListAsync();

                var registrationCentralUserIds = registrationCentralData.Select(x => x.UserID).Distinct().ToList();

                // Buscar os nomes dos usuários da Central de Cadastro
                IEnumerable<User> registrationCentralUsers = await _context.Set<User>()
                    .Where(u => registrationCentralUserIds.Contains(u.UserID))
                    .Select(u => new User { UserID = u.UserID, Name = u.Name, Email = u.Email })
                    .ToListAsync();

                // Associar Registration Central UserID e Name a cada cliente
               
                var registrationCentral = registrationCentralData.FirstOrDefault(x => x.ClientID == client.ClientID);
                if (registrationCentral != null)
                {
                    var user = registrationCentralUsers.FirstOrDefault(u => u.UserID == registrationCentral.UserID);
                    if (user != null)
                    {
                        client.RegistrationCenterUserID = user.UserID;
                        client.RegistrationCenterUserName = user.Name;
                        client.RegistrationCenterUserEmail = user.Email;
                    }
                }
            }

            return client;
        }



        /// <summary>
        /// Busca clientes responsáveis com informações sobre quem modificou
        /// </summary>
        public async Task<IEnumerable<ClientInfoDto>> GetResponsibleClientsWithChangeInfoAsync(int userId)
        {
            try
            {
                // Buscar clientes responsáveis pelo usuário usando LINQ
                var responsibleClients = await _context.Set<ClientInfo>()
                    .Include(c => c.Status)
                    .Include(c => c.BCKs)
                        .ThenInclude(b => b.BCKType)
                    .Include(c => c.ClientProgram)
                    .Include(c => c.PrivateClientCategory)
                    .Include(c => c.Country)
                    .Include(c => c.OrganizationType)
                    .Include(c => c.Category)
                    .Join(
                        _context.Set<ClientResponsiblePersonnel>()
                            .Where(crp => crp.UserID == userId && crp.IsActive),
                        client => client.ClientID,
                        responsible => responsible.ClientID,
                        (client, responsible) => new { client, responsible })
                    .Select(x => new ClientInfoDto
                    {
                        ClientID = x.client.ClientID,
                        OrgID = x.client.OrgID,
                        OrgName = x.client.OrgName,
                        EntityName = x.client.EntityName,
                        TaxID = x.client.TaxID,
                        OrgRegNumber = x.client.OrgRegNumber,
                        IsActive = x.client.IsActive,
                        IsOriginal = x.client.IsOriginal,
                        CreatedDate = x.client.CreatedDate,
                        ModifiedDate = x.client.ModifiedDate,
                        StatusID = x.client.StatusID,
                        Description = x.client.Description,
                        Address = x.client.Address,
                        City = x.client.City,
                        State = x.client.State,
                        // Usar o ChangedByUserID da tabela ClientResponsiblePersonnel
                        ChangedByUserID = x.responsible.ChangedByUserID,
                        LastModifiedByUser = x.responsible.LastModifiedDate,
                        // Status do cliente
                        ClientStatus = x.client.Status != null ? new ClientStatusDto
                        {
                            Id = x.client.Status.ClientStatusID,
                            Name = x.client.Status.Name,
                            Code = x.client.Status.Code,
                            Description = x.client.Status.Description,
                            IsActive = x.client.Status.IsActive,
                            CreatedDate = x.client.Status.CreatedDate,
                            ModifiedDate = x.client.Status.ModifiedDate
                        } : null,
                        // BCK
                        BCKs = x.client.BCKs.Select(b => new BCKDto
                        {
                            Id = b.BCKId,
                            Business = b.Business ?? string.Empty,
                            LastUpdate = b.LastUpdate,
                            BCKTypeId = b.BCKTypeId ?? 0,
                            BCKType = new BCKTypesDto
                            {
                                BCKTypeId = b.BCKTypeId ?? 0,
                                Name = b.BCKType.Name,
                                Description = b.BCKType.Description,
                                IsActive = b.BCKType.IsActive,
                            },
                            CreatedDate = b.CreatedDate,
                            ModifiedDate = b.ModifiedDate,
                            BCKID_SN = b.BCKID_SN,
                            BCKCreation_SN = b.BCKCreation_SN,
                            BCKFinalization_SN = b.BCKFinalization_SN
                        }).ToList(),
                        // Entidades auxiliares
                        ClientProgram = x.client.ClientProgram != null ? new ClientProgramDto
                        {
                            Id = x.client.ClientProgram.Id,
                            Name = x.client.ClientProgram.Name,
                            Description = x.client.ClientProgram.Description,
                            Code = x.client.ClientProgram.Code,
                            IsActive = x.client.ClientProgram.IsActive,
                            CreatedDate = x.client.ClientProgram.CreatedDate,
                            ModifiedDate = x.client.ClientProgram.ModifiedDate
                        } : null,
                        PrivateClientCategory = x.client.PrivateClientCategory != null ? new PrivateClientCategoryDto
                        {
                            Id = x.client.PrivateClientCategory.Id,
                            Name = x.client.PrivateClientCategory.Name,
                            Description = x.client.PrivateClientCategory.Description,
                            Code = x.client.PrivateClientCategory.Code,
                            IsActive = x.client.PrivateClientCategory.IsActive,
                            CreatedDate = x.client.PrivateClientCategory.CreatedDate,
                            ModifiedDate = x.client.PrivateClientCategory.ModifiedDate
                        } : null,
                        Country = x.client.Country != null ? new CountrySAPDto
                        {
                            CountryID = x.client.Country.CountryID,
                            CountryName = x.client.Country.CountryName,
                            CountryPrefix = x.client.Country.CountryPrefix,
                            Region = x.client.Country.Region,
                            ZipCodeRequired = x.client.Country.ZipCodeRequired,
                            ZipCodeRule = x.client.Country.ZipCodeRule,
                            ZipCodeLength = x.client.Country.ZipCodeLength
                        }
                        : null,
                        OrganizationType = x.client.OrganizationType != null ? new OrganizationTypeDto
                        {
                            Id = x.client.OrganizationType.OrganizationTypeID,
                            Name = x.client.OrganizationType.Name,
                            Description = x.client.OrganizationType.Description,
                            Code = x.client.OrganizationType.Code,
                            IsActive = x.client.OrganizationType.IsActive,
                            CreatedDate = x.client.OrganizationType.CreatedDate,
                            ModifiedDate = x.client.OrganizationType.ModifiedDate
                        } : null,
                        Category = x.client.Category != null ? new CategoryDto
                        {
                            Id = x.client.Category.Id,
                            Name = x.client.Category.Name,
                            Description = x.client.Category.Description,
                            Code = x.client.Category.Code,
                            IsActive = x.client.Category.IsActive,
                            CreatedDate = x.client.Category.CreatedDate,
                            ModifiedDate = x.client.Category.ModifiedDate
                        } : null
                    })
                    .ToListAsync();

                // Buscar informações dos usuários que modificaram (se houver)
                var changedByUserIds = responsibleClients
                    .Where(c => c.ChangedByUserID.HasValue)
                    .Select(c => c.ChangedByUserID.Value)
                    .Distinct()
                    .ToList();

                if (changedByUserIds.Any())
                {
                    var users = await _context.Set<User>()
                        .Where(u => changedByUserIds.Contains(u.UserID))
                        .Select(u => new { u.UserID, u.Name, u.Email })
                        .ToListAsync();

                    var usersDict = users.ToDictionary(u => u.UserID);

                    foreach (var client in responsibleClients)
                    {
                        if (client.ChangedByUserID.HasValue && usersDict.TryGetValue(client.ChangedByUserID.Value, out var user))
                        {
                            client.ChangedByUserName = user.Name;
                            client.ChangedByUserEmail = user.Email;
                        }
                    }
                }

                return responsibleClients;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro no GetResponsibleClientsWithChangeInfoAsync: {ex.Message}", ex);
            }
        }



        /// <summary>
        /// Busca clientes com informações de mudança baseado na função do usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="userFunction">Função do usuário</param>
        /// <returns>Lista de clientes baseada na função do usuário</returns>
        public async Task<IEnumerable<ClientInfoDto>> GetClientsWithChangesByUserFunctionAsync(int userId, string userFunction)
        {
            try
            {
                // Executivo da Conta: busca apenas clientes de sua responsabilidade
                if (userFunction == "Executivo da Conta")
                {
                    return await GetResponsibleClientsWithChangeInfoAsync(userId);
                }
                
                // Central de Cadastro: busca todos os clientes modificados do sistema
                var allClients = await _context.Set<ClientInfo>()
                    .Include(c => c.Status)
                    .Include(c => c.BCKs)
                        .ThenInclude(b => b.BCKType)
                    .Include(c => c.ClientProgram)
                    .Include(c => c.PrivateClientCategory)
                    .Include(c => c.Country)
                    .Include(c => c.OrganizationType)
                    .Include(c => c.Category)
                    .Select(c => new ClientInfoDto
                    {
                        ClientID = c.ClientID,
                        OrgID = c.OrgID,
                        OrgName = c.OrgName,
                        EntityName = c.EntityName,
                        TaxID = c.TaxID,
                        OrgRegNumber = c.OrgRegNumber,
                        IsActive = c.IsActive,
                        IsOriginal = c.IsOriginal,
                        CreatedDate = c.CreatedDate,
                        ModifiedDate = c.ModifiedDate,
                        StatusID = c.StatusID,
                        Description = c.Description,
                        Address = c.Address,
                        City = c.City,
                        State = c.State,
                        // Para todos os clientes, não temos ChangedByUserID específico
                        ChangedByUserID = null,
                        LastModifiedByUser = c.ModifiedDate,
                        // Status do cliente
                        ClientStatus = c.Status != null ? new ClientStatusDto
                        {
                            Id = c.Status.ClientStatusID,
                            Name = c.Status.Name,
                            Code = c.Status.Code,
                            Description = c.Status.Description,
                            IsActive = c.Status.IsActive,
                            CreatedDate = c.Status.CreatedDate,
                            ModifiedDate = c.Status.ModifiedDate
                        } : null,
                        // BCK
                        BCKs = c.BCKs.Select(b => new BCKDto
                        {
                            Id = b.BCKId,
                            Business = b.Business ?? string.Empty,
                            LastUpdate = b.LastUpdate,
                            BCKTypeId = b.BCKTypeId ?? 0,
                            BCKType = new BCKTypesDto
                            {
                                BCKTypeId = b.BCKTypeId ?? 0,
                                Name = b.BCKType.Name,
                                Description = b.BCKType.Description,
                                IsActive = b.BCKType.IsActive,
                            },
                            CreatedDate = b.CreatedDate,
                            ModifiedDate = b.ModifiedDate,
                            BCKID_SN = b.BCKID_SN,
                            BCKCreation_SN = b.BCKCreation_SN,
                            BCKFinalization_SN = b.BCKFinalization_SN
                        }).ToList(),
                        // Entidades auxiliares
                        ClientProgram = c.ClientProgram != null ? new ClientProgramDto
                        {
                            Id = c.ClientProgram.Id,
                            Name = c.ClientProgram.Name,
                            Description = c.ClientProgram.Description,
                            Code = c.ClientProgram.Code,
                            IsActive = c.ClientProgram.IsActive,
                            CreatedDate = c.ClientProgram.CreatedDate,
                            ModifiedDate = c.ClientProgram.ModifiedDate
                        } : null,
                        PrivateClientCategory = c.PrivateClientCategory != null ? new PrivateClientCategoryDto
                        {
                            Id = c.PrivateClientCategory.Id,
                            Name = c.PrivateClientCategory.Name,
                            Description = c.PrivateClientCategory.Description,
                            Code = c.PrivateClientCategory.Code,
                            IsActive = c.PrivateClientCategory.IsActive,
                            CreatedDate = c.PrivateClientCategory.CreatedDate,
                            ModifiedDate = c.PrivateClientCategory.ModifiedDate
                        } : null,
                        Country = c.Country != null ? new CountrySAPDto
                        {
                            CountryID = c.Country.CountryID,
                            CountryName = c.Country.CountryName,
                            CountryPrefix = c.Country.CountryPrefix,
                            Region = c.Country.Region,
                            ZipCodeRequired = c.Country.ZipCodeRequired,
                            ZipCodeRule = c.Country.ZipCodeRule,
                            ZipCodeLength = c.Country.ZipCodeLength
                        } : null,
                        OrganizationType = c.OrganizationType != null ? new OrganizationTypeDto
                        {
                            Id = c.OrganizationType.OrganizationTypeID,
                            Name = c.OrganizationType.Name,
                            Description = c.OrganizationType.Description,
                            Code = c.OrganizationType.Code,
                            IsActive = c.OrganizationType.IsActive,
                            CreatedDate = c.OrganizationType.CreatedDate,
                            ModifiedDate = c.OrganizationType.ModifiedDate
                        } : null,
                        Category = c.Category != null ? new CategoryDto
                        {
                            Id = c.Category.Id,
                            Name = c.Category.Name,
                            Description = c.Category.Description,
                            Code = c.Category.Code,
                            IsActive = c.Category.IsActive,
                            CreatedDate = c.Category.CreatedDate,
                            ModifiedDate = c.Category.ModifiedDate
                        } : null
                    })
                    .ToListAsync();

                return allClients;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro no GetClientsWithChangesByUserFunctionAsync: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Busca clientes com informações de mudança baseado no perfil do usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="userProfile">Função do usuário</param>
        /// <returns>Lista de clientes baseada no perfil do usuário</returns>
        public async Task<IEnumerable<ClientInfoDto>> GetClientsWithChangesByUserProfileAsync(int userId, string userProfile)
        {
            try
            {
                // Executivo: busca apenas clientes de sua responsabilidade
                if (userProfile == "Executivo")
                {
                    return await GetResponsibleClientsWithChangeInfoAsync(userId);
                }

                // Central de Cadastro: busca todos os clientes modificados do sistema
                var allClients = await _context.Set<ClientInfo>()
                    .Include(c => c.Status)
                    .Include(c => c.BCKs)
                        .ThenInclude(b => b.BCKType)
                    .Include(c => c.ClientProgram)
                    .Include(c => c.PrivateClientCategory)
                    .Include(c => c.Country)
                    .Include(c => c.OrganizationType)
                    .Include(c => c.Category)
                    .Select(c => new ClientInfoDto
                    {
                        ClientID = c.ClientID,
                        OrgID = c.OrgID,
                        OrgName = c.OrgName,
                        EntityName = c.EntityName,
                        TaxID = c.TaxID,
                        OrgRegNumber = c.OrgRegNumber,
                        IsActive = c.IsActive,
                        IsOriginal = c.IsOriginal,
                        CreatedDate = c.CreatedDate,
                        ModifiedDate = c.ModifiedDate,
                        StatusID = c.StatusID,
                        Description = c.Description,
                        Address = c.Address,
                        City = c.City,
                        State = c.State,
                        // Para todos os clientes, não temos ChangedByUserID específico
                        ChangedByUserID = null,
                        LastModifiedByUser = c.ModifiedDate,
                        // Status do cliente
                        ClientStatus = c.Status != null ? new ClientStatusDto
                        {
                            Id = c.Status.ClientStatusID,
                            Name = c.Status.Name,
                            Code = c.Status.Code,
                            Description = c.Status.Description,
                            IsActive = c.Status.IsActive,
                            CreatedDate = c.Status.CreatedDate,
                            ModifiedDate = c.Status.ModifiedDate
                        } : null,
                        // BCK
                        BCKs = c.BCKs.Select(b => new BCKDto
                        {
                            Id = b.BCKId,
                            Business = b.Business ?? string.Empty,
                            LastUpdate = b.LastUpdate,
                            BCKTypeId = b.BCKTypeId ?? 0,
                            BCKType = new BCKTypesDto
                            {
                                BCKTypeId = b.BCKTypeId ?? 0,
                                Name = b.BCKType.Name,
                                Description = b.BCKType.Description,
                                IsActive = b.BCKType.IsActive,
                            },
                            CreatedDate = b.CreatedDate,
                            ModifiedDate = b.ModifiedDate,
                            BCKID_SN = b.BCKID_SN,
                            BCKCreation_SN = b.BCKCreation_SN,
                            BCKFinalization_SN = b.BCKFinalization_SN
                        }).ToList(),
                        // Entidades auxiliares
                        ClientProgram = c.ClientProgram != null ? new ClientProgramDto
                        {
                            Id = c.ClientProgram.Id,
                            Name = c.ClientProgram.Name,
                            Description = c.ClientProgram.Description,
                            Code = c.ClientProgram.Code,
                            IsActive = c.ClientProgram.IsActive,
                            CreatedDate = c.ClientProgram.CreatedDate,
                            ModifiedDate = c.ClientProgram.ModifiedDate
                        } : null,
                        PrivateClientCategory = c.PrivateClientCategory != null ? new PrivateClientCategoryDto
                        {
                            Id = c.PrivateClientCategory.Id,
                            Name = c.PrivateClientCategory.Name,
                            Description = c.PrivateClientCategory.Description,
                            Code = c.PrivateClientCategory.Code,
                            IsActive = c.PrivateClientCategory.IsActive,
                            CreatedDate = c.PrivateClientCategory.CreatedDate,
                            ModifiedDate = c.PrivateClientCategory.ModifiedDate
                        } : null,
                        Country = c.Country != null ? new CountrySAPDto
                        {
                            CountryID = c.Country.CountryID,
                            CountryName = c.Country.CountryName,
                            CountryPrefix = c.Country.CountryPrefix,
                            Region = c.Country.Region,
                            ZipCodeRequired = c.Country.ZipCodeRequired,
                            ZipCodeRule = c.Country.ZipCodeRule,
                            ZipCodeLength = c.Country.ZipCodeLength
                        } : null,
                        OrganizationType = c.OrganizationType != null ? new OrganizationTypeDto
                        {
                            Id = c.OrganizationType.OrganizationTypeID,
                            Name = c.OrganizationType.Name,
                            Description = c.OrganizationType.Description,
                            Code = c.OrganizationType.Code,
                            IsActive = c.OrganizationType.IsActive,
                            CreatedDate = c.OrganizationType.CreatedDate,
                            ModifiedDate = c.OrganizationType.ModifiedDate
                        } : null,
                        Category = c.Category != null ? new CategoryDto
                        {
                            Id = c.Category.Id,
                            Name = c.Category.Name,
                            Description = c.Category.Description,
                            Code = c.Category.Code,
                            IsActive = c.Category.IsActive,
                            CreatedDate = c.Category.CreatedDate,
                            ModifiedDate = c.Category.ModifiedDate
                        } : null
                    })
                    .ToListAsync();

                return allClients;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro no GetClientsWithChangesByUserFunctionAsync: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Busca clientes com dados completos incluindo tipos de contato via joins manuais
        /// </summary>
        public async Task<IEnumerable<ClientInfo>> GetClientsByResponsibleUserWithContactTypesAsync(int userId)
        {
            // Query principal com joins manuais para ContactsTypes
            var query = from client in _context.Set<ClientInfo>()
                       join responsible in _context.Set<ClientResponsiblePersonnel>()
                           .Where(crp => crp.UserID == userId && crp.IsActive)
                           on client.ClientID equals responsible.ClientID
                       select client;

            // Carrega os dados principais
            var clients = await query
                .Include(c => c.Status) // Status do cliente
                .Include(c => c.ClientContacts) // Contatos do cliente
                .Include(c => c.BCKs) // BCK relacionado
                    .ThenInclude(b => b.BCKPeople) // Pessoas do BCK
                        .ThenInclude(bp => bp.Person) // Dados da pessoa
                            .ThenInclude(p => p.PersonContacts) // Contatos da pessoa
                .Include(c => c.BCKs) // BCK relacionado (novamente para incluir o tipo)
                    .ThenInclude(b => b.BCKPeople) // Pessoas do BCK 
                    .ThenInclude(bp => bp.BCKPersonnelType) // Tipo de pessoal
                .Distinct()
                .ToListAsync();

            // Carrega os tipos de contato separadamente e associa aos contatos
            var clientContactIds = clients
                .SelectMany(c => c.ClientContacts)
                .Select(cc => cc.ContactsTypeID)
                .Distinct()
                .ToList();

            var personContactIds = clients
                .SelectMany(c => c.BCKs)
                .SelectMany(b => b.BCKPeople)
                .SelectMany(bp => bp.Person?.PersonContacts ?? Enumerable.Empty<PersonContacts>())
                .Select(pc => pc.ContactsTypeID)
                .Distinct()
                .ToList();

            var allContactTypeIds = clientContactIds.Union(personContactIds).Distinct().ToList();

            var contactTypes = await _context.Set<ContactsType>()
                .Where(ct => allContactTypeIds.Contains(ct.ContactsTypeID))
                .Select(ct => new ContactTypeInfo
                {
                    ContactsTypeID = ct.ContactsTypeID,
                    Name = ct.Name,
                    Code = ct.Code,
                    Description = ct.Description,
                    IsActive = ct.IsActive
                })
                .ToListAsync();

            // Cria um dicionário para acesso rápido aos tipos de contato
            var contactTypesDict = contactTypes.ToDictionary(ct => ct.ContactsTypeID);

            // Associa os tipos de contato aos contatos dos clientes
            foreach (var client in clients)
            {
                foreach (var contact in client.ClientContacts)
                {
                    if (contactTypesDict.TryGetValue(contact.ContactsTypeID, out var contactType))
                    {
                        // Aqui você pode criar uma propriedade dinâmica ou usar reflection
                        // Por enquanto, vamos apenas garantir que os dados estão carregados
                    }
                }

                foreach (var bck in client.BCKs)
                {
                    foreach (var bckPerson in bck.BCKPeople)
                    {
                        if (bckPerson.Person?.PersonContacts != null)
                        {
                            foreach (var personContact in bckPerson.Person.PersonContacts)
                            {
                                if (contactTypesDict.TryGetValue(personContact.ContactsTypeID, out var contactType))
                                {
                                    // Mesmo processo para contatos de pessoas
                                }
                            }
                        }
                    }
                }
            }

            return clients;
        }

        /// <summary>
        /// Carrega os tipos de contato para preencher os DTOs
        /// </summary>
        public async Task<Dictionary<int, ContactTypeInfo>> GetContactTypesAsync(IEnumerable<int> contactTypeIds)
        {
            if (!contactTypeIds.Any())
                return new Dictionary<int, ContactTypeInfo>();

            var contactTypes = await _context.Set<ContactsType>()
                .Where(ct => contactTypeIds.Contains(ct.ContactsTypeID))
                .Select(ct => new ContactTypeInfo
                {
                    ContactsTypeID = ct.ContactsTypeID,
                    Name = ct.Name,
                    Code = ct.Code,
                    Description = ct.Description,
                    IsActive = ct.IsActive
                })
                .ToListAsync();

            return contactTypes.ToDictionary(ct => ct.ContactsTypeID);
        }

        /// <summary>
        /// Busca a versão original de um cliente pelo OrgID
        /// </summary>
        public async Task<ClientInfo?> GetOriginalClientAsync(int orgId)
        {
            return await _context.Set<ClientInfo>()
                .Include(c => c.Status)
                .Include(c => c.ClientContacts)
                .Include(c => c.BCKs)
                    .ThenInclude(b => b.BCKPeople)
                        .ThenInclude(bp => bp.Person)
                            .ThenInclude(p => p.PersonContacts)
                .Include(c => c.BCKs)
                    .ThenInclude(b => b.BCKPeople)
                        .ThenInclude(bp => bp.BCKPersonnelType)
                .Where(c => c.OrgID == orgId && c.IsOriginal)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Busca informações sobre quem modificou o cliente
        /// </summary>
        public async Task<ClientChangeInfoDto?> GetClientChangeInfoAsync(int clientId)
        {
            // Buscar informações do ClientResponsiblePersonnel com join manual para User
            var changeInfo = await _context.Set<ClientResponsiblePersonnel>()
                .Where(crp => crp.ClientID == clientId && crp.ChangedByUserID.HasValue)
                .OrderByDescending(crp => crp.LastModifiedDate)
                .Select(crp => new
                {
                    crp.ChangedByUserID,
                    crp.LastModifiedDate
                })
                .FirstOrDefaultAsync();

            if (changeInfo == null || !changeInfo.ChangedByUserID.HasValue)
                return null;

            // Buscar informações do usuário na tabela User (Identity bounded context)
            var user = await _context.Set<User>()
                .Where(u => u.UserID == changeInfo.ChangedByUserID.Value)
                .Select(u => new
                {
                    u.UserID,
                    u.Name, 
                    u.Email,
                    u.IsActive
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return null;

            return new ClientChangeInfoDto
            {
                ChangedByUserID = user.UserID,
                ChangedByUserName = user.Name,
                ChangedByUserEmail = user.Email,
                LastModifiedDate = changeInfo.LastModifiedDate
            };
        }

        /// <summary>
        /// Atualiza apenas os dados básicos de um cliente usando Entity Framework
        /// </summary>
        public async Task UpdateBasicDataPartialAsync(int clientId, ClientBasicDataDto basicData, int currentUserId)
        {
            var client = await _context.Set<ClientInfo>()
                .FirstOrDefaultAsync(c => c.ClientID == clientId);

            if (client == null)
                throw new InvalidOperationException($"Cliente com ID {clientId} não encontrado.");

            // Atualizar novos campos

            if (basicData.TaxID != null)
                client.TaxID = basicData.TaxID;

            if (basicData.BusinessUnit != null)
                client.BusinessUnit = basicData.BusinessUnit;

            if (basicData.CategoryName != null)
                client.CategoryName = basicData.CategoryName;

            if (basicData.ClientProgramName != null)
                client.ClientProgramName = basicData.ClientProgramName;

            if (basicData.CountryID != null)
                client.CountryID = basicData.CountryID;

            if (basicData.CountryName != null)
                client.CountryName = basicData.CountryName;

            if (basicData.CountryPrefix != null)
                client.CountryPrefix = basicData.CountryPrefix;

            if (basicData.DeloittePrivateClientIndicator != null)
                client.DeloittePrivateClientIndicator = basicData.DeloittePrivateClientIndicator.Value;
            else
                client.DeloittePrivateClientIndicator = false;

            if (basicData.District != null)
                client.District = basicData.District;

            //if (basicData.Fax != null)
            //    client.Fax = basicData.Fax;

            if (basicData.GlobalSegment != null)
                client.GlobalSegment = basicData.GlobalSegment;

            if (basicData.Group != null)
                client.Group = basicData.Group;

            if (basicData.GroupID != null)
                client.GroupID = basicData.GroupID;

            if (basicData.Number != null)
                client.Number = basicData.Number;

            if (basicData.OrganizationTypeName != null)
                client.OrganizationTypeName = basicData.OrganizationTypeName;

            if (basicData.OrgHierarchy != null)
                client.OrgHierarchy = basicData.OrgHierarchy;

            //if (basicData.Phone != null)
            //    client.Phone = basicData.Phone;

            //if (basicData.PrimaryIndustryCode != null)
            //    client.PrimaryIndustryCode = basicData.PrimaryIndustryCode;

            if (basicData.CodigoCNAE != null)
                client.CodigoCNAE = basicData.CodigoCNAE;

            if (basicData.Region != null)
                client.Region = basicData.Region;

            if (basicData.Situation != null)
                client.Situation = basicData.Situation;

            if (basicData.Street2 != null)
                client.Street2 = basicData.Street2;

            //if (basicData.WebSite != null)
            //    client.WebSite = basicData.WebSite;

            // Atualizar campos antigos (já existentes)
            if (basicData.OrgName != null)
                client.OrgName = basicData.OrgName;

            //if (basicData.OrgRegNumber != null)
            client.OrgRegNumber = basicData.OrgRegNumber;

            if (basicData.EntityName != null)
                client.EntityName = basicData.EntityName;

            if (basicData.OrganizationTypeID != null)
                client.OrganizationTypeID = basicData.OrganizationTypeID;

            if (basicData.PrimaryIndustry != null)
                client.PrimaryIndustry = basicData.PrimaryIndustry;

            if (basicData.Address != null)
                client.Address = basicData.Address;

            if (basicData.City != null)
                client.City = basicData.City;

            if (basicData.State != null)
                client.State = basicData.State;

            if (basicData.StateName != null)
                client.StateName = basicData.StateName;

            if (basicData.FlagJaExisteJupiter != null)
                client.FlagJaExisteJupiter = basicData.FlagJaExisteJupiter;

            if (basicData.UrgentBilling != null)
                client.UrgentBilling = basicData.UrgentBilling;


            if (basicData.PortalModifiedUserId != null)
                client.PortalModifiedUserId = basicData.PortalModifiedUserId;

            if (basicData.PortalRequestDate != null)
                client.PortalRequestDate = basicData.PortalRequestDate;

            if (basicData.GMDM_ID != null)
                client.GMDM_ID = basicData.GMDM_ID;

            if (basicData.PostalCode != null)
                client.PostalCode = basicData.PostalCode;

            if (basicData.AbbreviatedNames != null)
                client.AbbreviatedNames = basicData.AbbreviatedNames;

            if (basicData.Description != null)
                client.Description = basicData.Description;

            if (basicData.EntityDesignation != null)
                client.EntityDesignation = basicData.EntityDesignation;

            if (basicData.Segment != null)
                client.Segment = basicData.Segment;


            if (basicData.Sector != null)
                client.Sector = basicData.Sector;

            if (basicData.SubSector != null)
                client.SubSector = basicData.SubSector;

            if (basicData.CategoryID != null)
                client.CategoryID = basicData.CategoryID;

            if (basicData.ClientProgramID != null)
                client.ClientProgramID = basicData.ClientProgramID;

            if (basicData.ControllerDescription != null)
                client.ControllerDescription = basicData.ControllerDescription;

            if (basicData.ParentEntityID != null)
                client.ParentEntityID = basicData.ParentEntityID;

            if (basicData.IsGlobalController != null)
                client.IsGlobalController = basicData.IsGlobalController;

            client.PrivateClientCategoryID = basicData.PrivateClientCategoryID;



            client.ModifiedDate = DateTimeExtensions.GetBrazilianTime();

            client.PortalModifiedDate = DateTime.Now;
            

            // Marcar como modificadas
            void Mark<T>(Expression<Func<ClientInfo, T>> prop, bool condition) =>
                _context.Entry(client).Property(prop).IsModified = condition;

            Mark(c => c.TaxID, basicData.TaxID != null);
            Mark(c => c.BusinessUnit, basicData.BusinessUnit != null);
            Mark(c => c.CategoryName, basicData.CategoryName != null);
            Mark(c => c.ClientProgramName, basicData.ClientProgramName != null);
            Mark(c => c.CountryID, basicData.CountryID != null);
            Mark(c => c.CountryPrefix, basicData.CountryPrefix != null);
            Mark(c => c.CountryName, basicData.CountryName != null);
            Mark(c => c.DeloittePrivateClientIndicator, true);
            Mark(c => c.District, basicData.District != null);
            //Mark(c => c.Fax, basicData.Fax != null);
            Mark(c => c.GlobalSegment, basicData.GlobalSegment != null);
            Mark(c => c.Group, basicData.Group != null);
            Mark(c => c.GroupID, basicData.GroupID != null);
            Mark(c => c.Number, basicData.Number != null);
            Mark(c => c.OrganizationTypeName, basicData.OrganizationTypeName != null);
            Mark(c => c.OrgHierarchy, basicData.OrgHierarchy != null);
            //Mark(c => c.Phone, basicData.Phone != null);
            //Mark(c => c.PrimaryIndustryCode, basicData.PrimaryIndustryCode != null);
            Mark(c => c.CodigoCNAE, basicData.CodigoCNAE != null);
            Mark(c => c.Region, basicData.Region != null);
            Mark(c => c.Situation, basicData.Situation != null);
            Mark(c => c.Street2, basicData.Street2 != null);
            //Mark(c => c.WebSite, basicData.WebSite != null);
            Mark(c => c.Segment, basicData.Segment != null);
            Mark(c => c.Sector, basicData.Sector != null);
            Mark(c => c.SubSector, basicData.SubSector != null);
            Mark(c => c.CategoryID, basicData.CategoryID != null);
            Mark(c => c.ClientProgramID, basicData.ClientProgramID != null);
            Mark(c => c.ControllerDescription, basicData.ControllerDescription != null);
            Mark(c => c.ParentEntityID, basicData.ParentEntityID != null);
            Mark(c => c.IsGlobalController, basicData.IsGlobalController != null);
            Mark(c => c.FlagJaExisteJupiter, basicData.FlagJaExisteJupiter != null);
            Mark(c => c.UrgentBilling, basicData.UrgentBilling != null);
            Mark(c => c.PortalRequestDate, basicData.PortalRequestDate != null);
            Mark(c => c.PortalModifiedUserId, basicData.PortalModifiedUserId != null);
            Mark(c => c.PortalModifiedDate, client.PortalModifiedDate != null);
            Mark(c => c.GMDM_ID, basicData.GMDM_ID != null);

            // Já existentes
            Mark(c => c.OrgName, basicData.OrgName != null);
            Mark(c => c.OrgRegNumber, true);
            Mark(c => c.EntityName, basicData.EntityName != null);
            Mark(c => c.OrganizationTypeID, basicData.OrganizationTypeID != null);
            Mark(c => c.PrimaryIndustry, basicData.PrimaryIndustry != null);
            Mark(c => c.Address, basicData.Address != null);
            Mark(c => c.City, basicData.City != null);
            Mark(c => c.State, basicData.State != null);
            Mark(c => c.PostalCode, basicData.PostalCode != null);
            Mark(c => c.AbbreviatedNames, basicData.AbbreviatedNames != null);
            Mark(c => c.Description, basicData.Description != null);
            Mark(c => c.EntityDesignation, basicData.EntityDesignation != null);
            Mark(c => c.ModifiedDate, true);
            Mark(c => c.PrivateClientCategoryID, true);

            await _context.SaveChangesAsync();
        }


        /// <summary>
        /// Atualiza o status de um cliente
        /// </summary>
        public async Task UpdateClientStatusAsync(int clientId, int newStatusId, int? userId = null)
        {
            // Buscar o cliente com rastreamento
            var client = await _context.Set<ClientInfo>()
                .FirstOrDefaultAsync(c => c.ClientID == clientId) ?? throw new InvalidOperationException($"Cliente com ID {clientId} não encontrado.");

            // Atualizar o status
            client.ModifiedDate = DateTimeExtensions.GetBrazilianTime();
            if (newStatusId == 1 || (newStatusId == 2 && client.StatusID == 7))
            {
                client.PortalRequestDate = DateTime.Now;
                _context.Entry(client).Property(c => c.PortalRequestDate).IsModified = true;
            }

            client.StatusID = newStatusId;

            client.PortalModifiedDate = DateTime.Now;
            client.PortalModifiedUserId = userId;

            // Marcar apenas os campos modificados como alterados
            _context.Entry(client).Property(c => c.PortalModifiedDate).IsModified = true;
            _context.Entry(client).Property(c => c.PortalModifiedUserId).IsModified = true;
            _context.Entry(client).Property(c => c.StatusID).IsModified = true;
            _context.Entry(client).Property(c => c.ModifiedDate).IsModified = true;

            // Salvar as alterações
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Atualiza o status de um cliente e salva o usuário da central de cadastro responsável.
        /// </summary>
        public async Task UpdateClientStatusRegistrationCentralUserAsync(int clientId, int newStatusId, int registrationCentralUserId, bool blockReplaceIfExists = false)
        {
            // Buscar o cliente com rastreamento
            var client = await _context.Set<ClientInfo>()
                .FirstOrDefaultAsync(c => c.ClientID == clientId)
                ?? throw new InvalidOperationException($"Cliente com ID {clientId} não encontrado.");

            // Atualizar o status e datas
            client.StatusID = newStatusId;
            client.ModifiedDate = DateTimeExtensions.GetBrazilianTime();

            // Buscar o responsável existente
            var responsiblePerson = await _context.Set<ClientResponsiblePersonnel>()
                .FirstOrDefaultAsync(rp => rp.ClientID == clientId && rp.ResponsibilityTypeID == (int)ResponsibleTypeEnum.RegistrationCentral);

            if (responsiblePerson == null)
            {
                var crp = new ClientResponsiblePersonnel
                {
                    ClientID = clientId,
                    UserID = registrationCentralUserId,
                    ResponsibilityTypeID = (int)ResponsibleTypeEnum.RegistrationCentral,
                    IsActive = true,
                    ChangedByUserID = registrationCentralUserId,
                    CreatedDate = DateTimeExtensions.GetBrazilianTime(),
                    ModifiedDate = DateTimeExtensions.GetBrazilianTime(),
                    LastModifiedDate = DateTimeExtensions.GetBrazilianTime()
                };

                await _context.Set<ClientResponsiblePersonnel>().AddAsync(crp);
            }
            else if(blockReplaceIfExists == false)
            {
                responsiblePerson.UserID = registrationCentralUserId;
                responsiblePerson.ChangedByUserID = registrationCentralUserId;
                responsiblePerson.ModifiedDate = DateTimeExtensions.GetBrazilianTime();
                responsiblePerson.LastModifiedDate = DateTimeExtensions.GetBrazilianTime();
            }

            // Salvar as alterações
            await _context.SaveChangesAsync();
        }


        /// <summary>
        /// Busca cliente por OrgID onde IsActive = true
        /// </summary>
        public async Task<ClientInfo?> GetByOrgIDAsync(int orgId)
        {
            return await _context.Set<ClientInfo>()
                .AsNoTracking()
                .Where(c => c.OrgID == orgId && c.IsActive)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<ClientInfo>> GetAllWithRelationship(bool withLegacy = true)
        {
            // Buscar todos os clientes com seus relacionamentos
            var clients = await _context.Set<ClientInfo>()
            .AsNoTracking()
            .Include(c => c.Status)
            .Include(c => c.Category)
            .Include(c => c.OrganizationType)
            .Include(c => c.ClientProgram)
            .Include(c => c.PrivateClientCategory)
            .Include(c => c.Country)
            .Include(c => c.ClientContacts)
            .Include(c => c.BCKs)
                .ThenInclude(b => b.BCKPeople)
                .ThenInclude(bp => bp.Person)
                    .ThenInclude(p => p.PersonContacts)
            .Include(c => c.BCKs)
                .ThenInclude(b => b.BCKPeople)
                    .ThenInclude(bp => bp.BCKPersonnelType)
            .Include(c => c.ClientManagements.Where(cm => cm.ActiveStatus))
            .Where(w => (w.StatusID != ClientStatusEnum.Descartado.GetHashCode() && (withLegacy == false && (w.IsOriginal != true || w.StatusID < ClientStatusEnum.Finalizado.GetHashCode()))))
            .ToListAsync();

            // Buscar os responsáveis LCSP de todos os clientes
            var lcspData = await _context.Set<ClientResponsiblePersonnel>()
                .Where(crp => crp.ResponsibilityType.ResponsibilityTypeID == (int)ResponsibleTypeEnum.Executive)
                .Select(crp => new { crp.ClientID, crp.UserID })
                .ToListAsync();

            var lcspUserIds = lcspData.Select(x => x.UserID).Distinct().ToList();

            // Buscar os nomes dos usuários LCSP
            IEnumerable<User> lcspUsers = await _context.Set<User>()
                .Where(u => lcspUserIds.Contains(u.UserID))
                .Select(u => new User { UserID = u.UserID, Name = u.Name, Email = u.Email })
                .ToListAsync();

            // Associar LCSPName a cada cliente
            foreach (var client in clients)
            {
                var lcsp = lcspData.FirstOrDefault(x => x.ClientID == client.ClientID);
                if (lcsp != null)
                {
                    var user = lcspUsers.FirstOrDefault(u => u.UserID == lcsp.UserID);
                    if (user != null)
                    {
                        client.LCSPName = user.Name;
                        client.LCSPEmail = user.Email;
                    }
                }


                var lcspList = lcspData.Where(w => w.ClientID == client.ClientID);
                if (lcspList != null)
                {
                    var lcspUserClientIds = lcspList.Select(l => l.UserID).Distinct();
                    IEnumerable<User> userList = lcspUsers
                        .Where(u => lcspUserClientIds.Contains(u.UserID))
                        .ToList();
                    client.LCSPUserList = userList;
                }

            }

            // Buscar os responsáveis Executivo de todos os clientes
            var executiveData = await _context.Set<ClientResponsiblePersonnel>()
                .Where(crp => crp.ResponsibilityType.ResponsibilityTypeID == (int)ResponsibleTypeEnum.Executive)
                .Select(crp => new { crp.ClientID, crp.UserID })
                .ToListAsync();

            var executiveUserIds = executiveData.Select(x => x.UserID).Distinct().ToList();

            // Buscar os nomes dos usuários LCSP
            var executiveUsers = await _context.Set<User>()
                .Where(u => executiveUserIds.Contains(u.UserID))
                .Select(u => new { u.UserID, u.Name, u.Email, u.Function })
                .ToListAsync();

            // Associar LCSPName a cada cliente
            foreach (var client in clients)
            {
                var executive = executiveData.FirstOrDefault(x => x.ClientID == client.ClientID);
                if (executive != null)
                {
                    var user = executiveUsers.FirstOrDefault(u => u.UserID == executive.UserID);
                    if (user != null)
                    {
                        client.ExecutiveUserID = user.UserID;
                        client.ExecutiveName = user.Name;
                        client.ExecutiveEmail = user.Email;
                        client.ExecutiveArea = user.Function;
                    }
                }
            }

            // Buscar nomes das entidades pai (para GupClientGroup)
            var parentIds = clients
                .Where(c => c.ParentEntityID.HasValue)
                .Select(c => c.ParentEntityID.Value)
                .Distinct()
                .ToList();

            var parentNames = await _context.Set<ClientInfo>()
                .Where(p => parentIds.Contains(p.ClientID))
                .Select(p => new { p.ClientID, p.EntityName })
                .ToListAsync();

            // Concatenar nome da entidade pai com GupClientGroup
            //foreach (var client in clients)
            //{
            //    if (client.ParentEntityID.HasValue)
            //    {
            //        var parent = parentNames.FirstOrDefault(p => p.ClientID == client.ParentEntityID.Value);
            //        if (parent != null)
            //        {
            //            client.GupClientGroup = $"{client.GupClientGroup} - {parent.EntityName}";
            //        }
            //    }
            //}

            // Retornar a lista de clientes
            return clients;

        }


        public async Task<IEnumerable<ClientManageDto>> GetClientManageList(string? executiveUserEmail)
        {

            // Prepara padrões de LIKE
            var emailParam = string.IsNullOrWhiteSpace(executiveUserEmail) ? null : $"%{executiveUserEmail.Trim()}%";
            //var documentNumberParam = string.IsNullOrWhiteSpace(documentNumber) ? null : $"%{documentNumber.Trim()}%";
            //var clientNameParam = string.IsNullOrWhiteSpace(clientName) ? null : $"%{clientName.Trim()}%";
            //var opportunityIdParam = string.IsNullOrWhiteSpace(opportunityId) ? null : $"%{opportunityId.Trim()}%";
            //var engagementParam = string.IsNullOrWhiteSpace(engagement) ? null : $"%{engagement.Trim()}%";

            var sql = @"
                select 
                distinct
	                cli.ClientID,
	                cli.DocumentTypeID,
	                cli.OrgName,
	                cli.StatusID,
	                cli.TaxID,
                    cli.DocumentNumber,
                    cli.FlagJaExisteJupiter,
                    cli.GMDM_ID,
                    cli.UrgentBilling,
                    cli.PortalRequestDate,
                    cli.PortalModifiedDate,
                    cli.PortalModifiedUserId,
                    cli.CreatedDate,
	                usuExecutive.UserID as 'ExecutiveUserID',
	                usuExecutive.Email as 'ExecutiveUserEmail',
	                usuExecutive.Name as 'ExecutiveUserName',
	                usuRegistrationCentral.UserID as 'RegistrationCenterUserID',
	                usuRegistrationCentral.Email as 'RegistrationCenterUserEmail',
	                usuRegistrationCentral.Name as 'RegistrationCenterUserName',
	                isFix,
                    clm.ActiveStatus as 'ClientManagementActiveStatus',
	                clm.AcceptStatus as 'ClientManagementAcceptStatus',
	                ic.ExceptionsMsgs as 'IntegationControlExceptionsMsgs',
	                CAST(CASE WHEN bck.BCKFinalization_SN IS NULL THEN 0 ELSE 1 END AS BIT) AS 'isBCKFinalizado',
	               CASE 
                     WHEN LastApproval.ApprovalStatusId = 1 THEN 'PeopleSurveyAwaitingApproval'
                     WHEN LastApproval.ApprovalStatusId = 2 THEN 'PeopleSurveyApproved'
                     WHEN LastApproval.ApprovalStatusId = 3 THEN 'PeopleSurveyReject'
                     WHEN LastApproval.ApprovalStatusId IS NULL THEN 'AwaitingStartBCKAnalysis'
                    END AS PeopleSurveyStatusTag
                from 
                    client.Client cli
                left join
	                client.ClientResponsiblePersonnel crpExecutive
                on
	                crpExecutive.ClientID = cli.ClientID and crpExecutive.ResponsibilityTypeID = 1
                left join
	                [Identity].[User] usuExecutive on usuExecutive.UserID = crpExecutive.UserID
                left join
	                client.ClientResponsiblePersonnel crpRegistrationCentral
                on
	                crpRegistrationCentral.ClientID = cli.ClientID and crpRegistrationCentral.ResponsibilityTypeID = 14
                left join
	                [Identity].[User] usuRegistrationCentral on usuRegistrationCentral.UserID = crpRegistrationCentral.UserID
                OUTER APPLY (
                    SELECT TOP (1) cm.ActiveStatus, cm.AcceptStatus
                    FROM Client.ClientManagement cm
                    WHERE cm.ClientId = cli.ClientID
                      AND cm.ActiveStatus = 1
                    ORDER BY cm.ClientManagementId DESC
                ) clm
                OUTER APPLY (
                    SELECT TOP (1) ic.ExceptionsMsgs
                    FROM Integration.IntegrationControl ic
                    WHERE ic.SourceEntityID = cli.ClientID
                      AND ic.IntegrationTypeID = 5
                    ORDER BY ic.IntegrationControlID DESC
                ) ic
                OUTER APPLY (
	                SELECT TOP 1 *
	                FROM [Client].[BCKApprovalHistory] bah
	                WHERE bah.ClientId = cli.ClientId
	                ORDER BY bah.CreatedDate DESC
                ) LastApproval
                OUTER APPLY (
	                SELECT TOP (1) b.*
	                FROM Client.Bck b
	                WHERE b.ClientId = cli.ClientId
	                ORDER BY b.BckId DESC
                ) bck
                where 
	                (@ExecutiveUserEmail IS NULL          OR LEN(@ExecutiveUserEmail) = 0          OR usuExecutive.Email LIKE @ExecutiveUserEmail)
                and
	                (cli.IsOriginal = 0 or cli.StatusID < 7)
                and
	                cli.StatusID <> 8

            ";

            var parameters = new[]
            {
            new SqlParameter("@ExecutiveUserEmail",          (object?)emailParam          ?? DBNull.Value),
            //new SqlParameter("@DocumentNumber", (object?)documentNumberParam ?? DBNull.Value),
            //new SqlParameter("@ClientName",     (object?)clientNameParam     ?? DBNull.Value),
            //new SqlParameter("@OpportunityId",  (object?)opportunityIdParam     ?? DBNull.Value),
            //new SqlParameter("@Engagement",     (object?)engagementParam     ?? DBNull.Value),
        };


            var result = await _context.Database
                .SqlQueryRaw<ClientManageDto>(sql, parameters)  // <<-- aqui muda para SqlQueryRaw
                .ToListAsync();

            return result;

        }

        public async Task<IEnumerable<ClientInfo>> GetAllDrafts(string taxid)
        {
            // Buscar todos os clientes com seus relacionamentos
            var clients = await _context.Set<ClientInfo>()
                .AsNoTracking()
                .Where(w => w.StatusID < 8 && w.TaxID == taxid)
                .Include(c => c.Status)
                .Include(c => c.Category)
                .Include(c => c.OrganizationType)
                .Include(c => c.ClientProgram)
                .Include(c => c.PrivateClientCategory)
                .Include(c => c.Country)
                .Include(c => c.ClientContacts)
                .Include(c => c.BCKs)
                    .ThenInclude(b => b.BCKPeople)
                        .ThenInclude(bp => bp.Person)
                            .ThenInclude(p => p.PersonContacts)
                .Include(c => c.BCKs)
                    .ThenInclude(b => b.BCKPeople)
                        .ThenInclude(bp => bp.BCKPersonnelType)
                    .Where(w => w.StatusID != ClientStatusEnum.Descartado.GetHashCode())
                .ToListAsync();

            // Buscar os responsáveis LCSP de todos os clientes
            var lcspData = await _context.Set<ClientResponsiblePersonnel>()
                .Where(crp => crp.ResponsibilityType.Name == "LCSP")
                .Select(crp => new { crp.ClientID, crp.UserID })
                .ToListAsync();

            var lcspUserIds = lcspData.Select(x => x.UserID).Distinct().ToList();

            // Buscar os nomes dos usuários LCSP
            var lcspUsers = await _context.Set<User>()
                .Where(u => lcspUserIds.Contains(u.UserID))
                .Select(u => new { u.UserID, u.Name, u.Email })
                .ToListAsync();

            // Associar LCSPName a cada cliente
            foreach (var client in clients)
            {
                var lcsp = lcspData.FirstOrDefault(x => x.ClientID == client.ClientID);
                if (lcsp != null)
                {
                    var user = lcspUsers.FirstOrDefault(u => u.UserID == lcsp.UserID);
                    if (user != null)
                    {
                        client.LCSPName = user.Name;
                        client.LCSPEmail = user.Email;
                    }
                }
            }

            // Buscar os responsáveis Executivo de todos os clientes
            var executiveData = await _context.Set<ClientResponsiblePersonnel>()
                .Where(crp => crp.ResponsibilityType.ResponsibilityTypeID == (int)ResponsibleTypeEnum.Executive)
                .Select(crp => new { crp.ClientID, crp.UserID })
                .ToListAsync();

            var executiveUserIds = executiveData.Select(x => x.UserID).Distinct().ToList();

            // Buscar os nomes dos usuários LCSP
            var executiveUsers = await _context.Set<User>()
                .Where(u => executiveUserIds.Contains(u.UserID))
                .Select(u => new { u.UserID, u.Name, u.Email, u.Function })
                .ToListAsync();

            // Associar LCSPName a cada cliente
            foreach (var client in clients)
            {
                var executive = executiveData.FirstOrDefault(x => x.ClientID == client.ClientID);
                if (executive != null)
                {
                    var user = executiveUsers.FirstOrDefault(u => u.UserID == executive.UserID);
                    if (user != null)
                    {
                        client.ExecutiveUserID = user.UserID;
                        client.ExecutiveName = user.Name;
                        client.ExecutiveEmail = user.Email;
                        client.ExecutiveArea = user.Function;
                    }
                }
            }

            // Buscar nomes das entidades pai (para GupClientGroup)
            var parentIds = clients
                .Where(c => c.ParentEntityID.HasValue)
                .Select(c => c.ParentEntityID.Value)
                .Distinct()
                .ToList();

            var parentNames = await _context.Set<ClientInfo>()
                .Where(p => parentIds.Contains(p.ClientID))
                .Select(p => new { p.ClientID, p.EntityName })
                .ToListAsync();
            
            return clients;
        }


        /// <summary>
        /// Atribuiu o cliente a um usuário e atualiza o status
        /// </summary>
        public async Task AssignUserToClientAsync(int clientId, int registrationCentralUserId, int newStatusId)
        {
            // Só altero o Status se for de Pendente para Em Analise
            if (newStatusId == (int)ClientStatusEnum.EmAnalise)
            {
                // Buscar o cliente com rastreamento
                var client = await _context.Set<ClientInfo>()
                    .FirstOrDefaultAsync(c => c.ClientID == clientId) ?? throw new InvalidOperationException($"Cliente com ID {clientId} não encontrado.");

                // Atualizar o status
                client.StatusID = newStatusId;
                client.ModifiedDate = DateTimeExtensions.GetBrazilianTime();
            }

            // Buscar o responsável existente
            var responsiblePerson = await _context.Set<ClientResponsiblePersonnel>()
                .FirstOrDefaultAsync(rp => rp.ClientID == clientId && rp.ResponsibilityTypeID == (int)ResponsibleTypeEnum.RegistrationCentral);

            if (responsiblePerson == null)
            {
                var crp = new ClientResponsiblePersonnel
                {
                    ClientID = clientId,
                    UserID = registrationCentralUserId,
                    ResponsibilityTypeID = (int)ResponsibleTypeEnum.RegistrationCentral,
                    IsActive = true,
                    ChangedByUserID = registrationCentralUserId,
                    CreatedDate = DateTimeExtensions.GetBrazilianTime(),
                    ModifiedDate = DateTimeExtensions.GetBrazilianTime(),
                    LastModifiedDate = DateTimeExtensions.GetBrazilianTime()
                };

                await _context.Set<ClientResponsiblePersonnel>().AddAsync(crp);
            }
            else
            {
                responsiblePerson.UserID = registrationCentralUserId;
                responsiblePerson.ChangedByUserID = registrationCentralUserId;
                responsiblePerson.ModifiedDate = DateTimeExtensions.GetBrazilianTime();
                responsiblePerson.LastModifiedDate = DateTimeExtensions.GetBrazilianTime();
            }

            // Salvar as alterações
            await _context.SaveChangesAsync();
        }





        public async Task<int> RegisterInCVECount(DateTime? startDate, DateTime? endDate)
        {
            var sql = @"
WITH ranked AS (
    SELECT
        cb.clientId,
        cb.BackupDate,
        DENSE_RANK() OVER (
            PARTITION BY cb.clientId
            ORDER BY cb.BackupDate
        ) AS snapshot_number
    FROM client.ClientBackups AS cb
),
base AS (
    SELECT
        DATEFROMPARTS(YEAR(r.BackupDate), MONTH(r.BackupDate), 1) AS mes_coorte,
        COUNT(*) AS novos_no_mes
    FROM ranked AS r
    WHERE r.snapshot_number = 1
      AND clientid NOT IN (
            SELECT DISTINCT clientid FROM client.ClientBackups
            EXCEPT
            SELECT DISTINCT clientid
            FROM client.client
            WHERE IsSmartnetFirst = 0 AND StatusID NOT IN (8)
      )
    GROUP BY DATEFROMPARTS(YEAR(r.BackupDate), MONTH(r.BackupDate), 1)
),
ajustes AS (
    SELECT CAST('2025-10-01' AS date) AS mes_coorte, 2 AS novos_no_mes
),
final_union AS (
    SELECT mes_coorte, novos_no_mes FROM base
    UNION ALL
    SELECT mes_coorte, novos_no_mes FROM ajustes
)
SELECT CAST(SUM(novos_no_mes) AS int) AS [Value]
FROM final_union;
";

            var count = (await _context.Database.SqlQueryRaw<int>(sql).ToListAsync()).Single();

            return count;
        }




        public async Task<IEnumerable<ClientChartReportExportDto>> RegisterInCVECountExport(DateTime? dateStart = null, DateTime? dateEnd = null)
        {
            const string sql = @"
WITH ranked AS (
    SELECT
        cb.clientId,
        cb.BackupDate,
        DENSE_RANK() OVER (
            PARTITION BY cb.clientId
            ORDER BY cb.BackupDate
        ) AS snapshot_number
    FROM client.ClientBackups AS cb
)
    SELECT
      r.ClientID,BackupDate,OrgName,TaxID,DocumentTypeID, IsSmartnetFirst, StatusID, cst.Name as 'StatusDescription', cli.CreatedDate, cli.ModifiedDate, '' as [Faixa]
    FROM ranked AS r
		inner join
		client.client cli
	on
		cli.clientid = r.ClientID
    inner join 
client.ClientStatus cst
on 
    cst.ClientStatusId = cli.StatusID


    WHERE r.snapshot_number = 1
      AND r.clientid NOT IN (
            SELECT DISTINCT clientid FROM client.ClientBackups
            EXCEPT
            SELECT DISTINCT clientid
            FROM client.client
            WHERE IsSmartnetFirst = 0 AND StatusID NOT IN (8))";

            // Cria parâmetros nomeados
            var pStart = new SqlParameter("@dateStart", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateStart ?? DBNull.Value
            };
            var pEnd = new SqlParameter("@dateEnd", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateEnd ?? DBNull.Value
            };

            var result = await _context.Database
                .SqlQueryRaw<ClientChartReportExportDto>(sql, pStart, pEnd)
                .ToListAsync();

            return result;
        }



        public async Task<int> EditInCVECount(DateTime? startDate, DateTime? endDate)
        {

            var sql = @"
/* =========================
   Total de regressões: 7 -> (<7)
   Versão LAG (recomendada)
   Retorna apenas a coluna VALUE
   ========================= */

-- Parâmetros de período (OPCIONAL). Comente se não precisar.
DECLARE @DataIni DATE = NULL;  -- ex: '2024-01-01'
DECLARE @DataFim DATE = NULL;  -- ex: '2024-12-31'

;WITH Base AS (
    SELECT
        cb.ClientID,
        cb.BackupDate,
        cb.StatusID
    FROM client.ClientBackups cb
    WHERE (@DataIni IS NULL OR cb.BackupDate >= @DataIni)
      AND (@DataFim IS NULL OR cb.BackupDate < DATEADD(DAY, 1, @DataFim))
),
Ordenado AS (
    /* Desempata registros no mesmo BackupDate:
       7 vem antes de <7 para expor a transição claramente */
    SELECT
        b.*,
        ROW_NUMBER() OVER (
            PARTITION BY b.ClientID, b.BackupDate
            ORDER BY CASE WHEN b.StatusID = 7 THEN 0 ELSE 1 END,
                     b.StatusID DESC
        ) AS TieBreaker
    FROM Base b
),
Eventos AS (
    SELECT
        o.ClientID,
        o.BackupDate,
        o.StatusID,
        LAG(o.StatusID) OVER (
            PARTITION BY o.ClientID
            ORDER BY o.BackupDate, o.TieBreaker
        ) AS PrevStatus
    FROM Ordenado o
)
SELECT
    SUM(CASE WHEN e.PrevStatus = 7 AND e.StatusID < 7 THEN 1 ELSE 0 END) AS Value
FROM Eventos e;

            ";

            var count = (await _context.Database.SqlQueryRaw<int>(sql).ToListAsync()).Single();

            return count;

        }




        public async Task<IEnumerable<ClientChartReportExportDto>> EditInCVECountExport(DateTime? dateStart = null, DateTime? dateEnd = null)
        {
            const string sql = @"

DECLARE @DataIni DATE = NULL;  -- ex: '2024-01-01'
DECLARE @DataFim DATE = NULL;  -- ex: '2024-12-31'

;WITH Base AS (
    SELECT
        cb.ClientID,
        cb.BackupDate,
        cb.StatusID,
        cb.IsSmartnetFirst
    FROM client.ClientBackups cb
    WHERE (@DataIni IS NULL OR cb.BackupDate >= @DataIni)
      AND (@DataFim IS NULL OR cb.BackupDate < DATEADD(DAY, 1, @DataFim))
),
Eventos AS (
    SELECT
        b.ClientID,
        b.BackupDate,
        b.StatusID,
        b.IsSmartnetFirst,
        LAG(b.StatusID) OVER (
            PARTITION BY b.ClientID
            ORDER BY b.BackupDate
        ) AS PrevStatus
    FROM Base b
),
Regressoes AS (
    -- Somente o PRIMEIRO status < 7 imediatamente após um 7
    SELECT
        ClientID,
        BackupDate AS DataRegressao,
        IsSmartnetFirst
    FROM Eventos
    WHERE PrevStatus = 7
      AND StatusID  < 7
)
   SELECT
   r.clientid,
    DATEFROMPARTS(YEAR(r.DataRegressao), MONTH(r.DataRegressao), 1)                         AS YearMonth,
    CONVERT(char(7), DATEFROMPARTS(YEAR(r.DataRegressao), MONTH(r.DataRegressao), 1), 126)  AS YearMonthLabel,
	r.DataRegressao as 'BackupDate',OrgName,TaxID,DocumentTypeID, r.IsSmartnetFirst, cli.StatusID,cst.Name as 'StatusDescription', cli.CreatedDate, cli.ModifiedDate, '' as [Faixa]
FROM Regressoes r
	inner join
		client.client cli
	on
		cli.clientid = r.ClientID
  inner join 
client.ClientStatus cst
on 
    cst.ClientStatusId = cli.StatusID

";

            // Cria parâmetros nomeados
            var pStart = new SqlParameter("@dateStart", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateStart ?? DBNull.Value
            };
            var pEnd = new SqlParameter("@dateEnd", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateEnd ?? DBNull.Value
            };

            var result = await _context.Database
                .SqlQueryRaw<ClientChartReportExportDto>(sql, pStart, pEnd)
                .ToListAsync();

            return result;
        }






        public async Task<IEnumerable<MonthlyClientActivityDto>> GetMonthlyClientActivities(DateTime? dateStart = null, DateTime? dateEnd = null)
        {
            const string sql = @"
-----------------------------------------------------------
-- 1) EDITS (sua primeira consulta)
-----------------------------------------------------------
DECLARE @DataIni DATE = NULL;  -- ex: '2024-01-01'
DECLARE @DataFim DATE = NULL;  -- ex: '2024-12-31'

;WITH Base AS (
    SELECT
        cb.ClientID,
        cb.BackupDate,
        cb.StatusID,
        cb.IsSmartnetFirst
    FROM client.ClientBackups cb
    WHERE (@DataIni IS NULL OR cb.BackupDate >= @DataIni)
      AND (@DataFim IS NULL OR cb.BackupDate < DATEADD(DAY, 1, @DataFim))
),
Eventos AS (
    SELECT
        b.ClientID,
        b.BackupDate,
        b.StatusID,
        b.IsSmartnetFirst,
        LAG(b.StatusID) OVER (
            PARTITION BY b.ClientID
            ORDER BY b.BackupDate
        ) AS PrevStatus
    FROM Base b
),
Regressoes AS (
    -- Somente o PRIMEIRO status < 7 imediatamente após um 7
    SELECT
        ClientID,
        BackupDate AS DataRegressao,
        IsSmartnetFirst
    FROM Eventos
    WHERE PrevStatus = 7
      AND StatusID  < 7
),
Edits AS (
   SELECT
    DATEFROMPARTS(YEAR(r.DataRegressao), MONTH(r.DataRegressao), 1)                         AS YearMonth,
    CONVERT(char(7), DATEFROMPARTS(YEAR(r.DataRegressao), MONTH(r.DataRegressao), 1), 126)  AS YearMonthLabel,
    SUM(CASE WHEN r.IsSmartnetFirst = 1 THEN 1 ELSE 0 END) AS EditSmartnetCount, -- IsOriginal = 1
    SUM(CASE WHEN r.IsSmartnetFirst = 0 THEN 1 ELSE 0 END) AS EditCVECount,      -- IsOriginal = 0
    COUNT(*) AS EditTotal
FROM Regressoes r
GROUP BY DATEFROMPARTS(YEAR(r.DataRegressao), MONTH(r.DataRegressao), 1)

),

-----------------------------------------------------------
-- 2) NEWCOUNT (sua segunda consulta)
-----------------------------------------------------------
ranked AS (
    SELECT
        cb.clientId,
        cb.BackupDate,
        DENSE_RANK() OVER (
            PARTITION BY cb.clientId
            ORDER BY cb.BackupDate
        ) AS snapshot_number
    FROM client.ClientBackups AS cb
),
Novos AS (
    SELECT
        DATEFROMPARTS(YEAR(r.BackupDate), MONTH(r.BackupDate), 1) AS YearMonth,
        COUNT(*) AS NewCount
    FROM ranked r
    WHERE r.snapshot_number = 1
      AND clientid NOT IN (
            SELECT DISTINCT clientid FROM client.ClientBackups
            EXCEPT
            SELECT DISTINCT clientid FROM client.client 
            WHERE IsSmartnetFirst = 0 AND StatusID NOT IN (8)
      )
    GROUP BY DATEFROMPARTS(YEAR(r.BackupDate), MONTH(r.BackupDate), 1)

    UNION

    SELECT 
        CAST('2025-10-01' AS date),
        2
),

-----------------------------------------------------------
-- 3) Construção do calendário (todos os meses existentes)
-----------------------------------------------------------
Calendario AS (
    SELECT YearMonth FROM Edits
    UNION
    SELECT YearMonth FROM Novos
),

-----------------------------------------------------------
-- 4) Juntar tudo
-----------------------------------------------------------
Final AS (
    SELECT
        c.YearMonth,
        CONVERT(char(7), c.YearMonth, 126) AS YearMonthLabel,
        ISNULL(e.EditSmartnetCount, 0) AS EditSmartnetCount,
        ISNULL(e.EditCVECount, 0) AS EditCVECount,
        ISNULL(e.EditTotal, 0) AS EditTotal,
        ISNULL(n.NewCount, 0) AS NewCount
    FROM Calendario c
    LEFT JOIN Edits e ON e.YearMonth = c.YearMonth
    LEFT JOIN Novos n ON n.YearMonth = c.YearMonth
)

-----------------------------------------------------------
-- 5) Resultado final
-----------------------------------------------------------
SELECT *
FROM Final
ORDER BY YearMonth;";

            // Cria parâmetros nomeados
            var pStart = new SqlParameter("@dateStart", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateStart ?? DBNull.Value
            };
            var pEnd = new SqlParameter("@dateEnd", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateEnd ?? DBNull.Value
            };

            var result = await _context.Database
                .SqlQueryRaw<MonthlyClientActivityDto>(sql, pStart, pEnd)
                .ToListAsync();

            return result;
        }








        public async Task<IEnumerable<ClientStatusReportDto>> GetClientStatusReport(DateTime? dateStart = null, DateTime? dateEnd = null)
        {
            const string sql = @"
                SELECT
    cli.StatusId,
    COUNT(*) AS ClientCount,
	cls.[Name] as 'StatusName'
FROM client.Client cli
inner join
client.ClientStatus cls
on
	cls.ClientStatusID = cli.statusId
WHERE StatusId < 7
GROUP BY StatusId, cls.[Name]
ORDER BY StatusId";

            // Cria parâmetros nomeados
            var pStart = new SqlParameter("@dateStart", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateStart ?? DBNull.Value
            };
            var pEnd = new SqlParameter("@dateEnd", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateEnd ?? DBNull.Value
            };

            var result = await _context.Database
                .SqlQueryRaw<ClientStatusReportDto>(sql, pStart, pEnd)
                .ToListAsync();

            return result;
        }



        public async Task<IEnumerable<ClientChartReportExportDto>> GetClientStatusReportExport(DateTime? dateStart = null, DateTime? dateEnd = null)
        {
            const string sql = @"
SELECT
   cli.ClientID, null as 'BackupDate',OrgName,TaxID,DocumentTypeID, IsSmartnetFirst, cli.StatusID, cls.Name as 'StatusDescription', cli.CreatedDate, cli.ModifiedDate,
    COUNT(*) AS ClientCount,
	cls.[Name] as 'StatusName',
'' as [Faixa]
FROM client.Client cli
inner join
client.ClientStatus cls
on
	cls.ClientStatusID = cli.statusId
WHERE StatusId < 7
GROUP BY cli.ClientID,OrgName,TaxID,DocumentTypeID, IsSmartnetFirst, cli.StatusID,cls.Name, cli.CreatedDate, cli.ModifiedDate,StatusId, cls.[Name]
ORDER BY StatusId

";

            // Cria parâmetros nomeados
            var pStart = new SqlParameter("@dateStart", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateStart ?? DBNull.Value
            };
            var pEnd = new SqlParameter("@dateEnd", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateEnd ?? DBNull.Value
            };

            var result = await _context.Database
                .SqlQueryRaw<ClientChartReportExportDto>(sql, pStart, pEnd)
                .ToListAsync();

            return result;
        }





        public async Task<IEnumerable<ClientFinishedRangeDto>> GetClientFinishedRange(DateTime? dateStart = null, DateTime? dateEnd = null)
        {
            const string sql = @"
               
DECLARE @range_size INT = 10;  -- tamanho da faixa (configurável)

;WITH ordered AS (
    SELECT
        cb.ClientId,
        cb.BackupDate,
        cb.StatusId,
        -- IMPORTANTE: se houver empates de BackupDate, acrescente a PK no ORDER BY
        LAG(cb.StatusId) OVER (
            PARTITION BY cb.ClientId
            ORDER BY cb.BackupDate
        ) AS prev_status
    FROM client.ClientBackups cb
),
marks AS (
    SELECT
        ClientId,
        BackupDate,
        StatusId,
        CASE
            WHEN StatusId BETWEEN 1 AND 6
                 AND (prev_status = 7 OR prev_status IS NULL)
            THEN 1 ELSE 0
        END AS is_cycle_start
    FROM ordered
),
tagged AS (
    SELECT
        ClientId,
        BackupDate,
        StatusId,
        SUM(is_cycle_start) OVER (
            PARTITION BY ClientId
            ORDER BY BackupDate
            ROWS UNBOUNDED PRECEDING
        ) AS cycle_id
    FROM marks
    WHERE StatusId BETWEEN 1 AND 7
),
cycles AS (
    SELECT
        ClientId,
        cycle_id,
        MIN(BackupDate) AS start_dt,
        MIN(CASE WHEN StatusId = 7 THEN BackupDate END) AS end_dt
    FROM tagged
    WHERE cycle_id > 0
    GROUP BY ClientId, cycle_id
),
ultimo_finalizado AS (
    -- Último ciclo finalizado por cliente
    SELECT
        c.ClientId,
        c.start_dt,
        c.end_dt,
        ROW_NUMBER() OVER (
            PARTITION BY c.ClientId
            ORDER BY c.end_dt DESC
        ) AS rn
    FROM cycles c
    WHERE c.end_dt IS NOT NULL
),
clientes_com_ultimo_finalizado AS (
    SELECT
        uf.ClientId,
        uf.start_dt,
        uf.end_dt,
        DATEDIFF(day, CAST(uf.start_dt AS date), CAST(uf.end_dt AS date)) AS dias
    FROM ultimo_finalizado uf
    WHERE uf.rn = 1
),
-- Aplicamos o MESMO critério da sua checagem:
clientes_filtrados AS (
    SELECT cuf.*
    FROM clientes_com_ultimo_finalizado cuf
    JOIN client.client cli
      ON cli.ClientId = cuf.ClientId
    WHERE cli.StatusID = 7
      AND EXISTS (
          SELECT 1
          FROM client.ClientBackups cbx
          WHERE cbx.ClientID = cuf.ClientID
            AND cbx.StatusID < 7
      )
),
bucketizado AS (
    SELECT
        ClientId,
        dias,
        FLOOR(dias * 1.0 / @range_size) AS bucket_id
    FROM clientes_filtrados
),
faixas AS (
    SELECT DISTINCT
        bucket_id,
        CONCAT(
            (@range_size * bucket_id) + 1,
            '-',
            (@range_size * (bucket_id + 1)),
            ' dias'
        ) AS faixa
    FROM bucketizado
)
SELECT
    f.faixa as 'Range',
    COUNT(*) AS 'Total'
FROM bucketizado b
JOIN faixas f ON f.bucket_id = b.bucket_id
GROUP BY f.faixa, f.bucket_id
ORDER BY f.bucket_id;
";

            // Cria parâmetros nomeados
            var pStart = new SqlParameter("@dateStart", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateStart ?? DBNull.Value
            };
            var pEnd = new SqlParameter("@dateEnd", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateEnd ?? DBNull.Value
            };

            var result = await _context.Database
                .SqlQueryRaw<ClientFinishedRangeDto>(sql, pStart, pEnd)
                .ToListAsync();

            return result;
        }




        public async Task<IEnumerable<ClientChartReportExportDto>> GetClientFinishedRangeExport(DateTime? dateStart = null, DateTime? dateEnd = null)
        {
            const string sql = @"

dECLARE @range_size INT = 10;  -- tamanho da faixa (configurável)

;WITH ordered AS (
    SELECT
        cb.ClientId,
        cb.BackupDate,
        cb.StatusId,
        -- IMPORTANTE: se houver empates de BackupDate, acrescente a PK no ORDER BY
        LAG(cb.StatusId) OVER (
            PARTITION BY cb.ClientId
            ORDER BY cb.BackupDate
        ) AS prev_status
    FROM client.ClientBackups cb
),
marks AS (
    SELECT
        ClientId,
        BackupDate,
        StatusId,
        CASE
            WHEN StatusId BETWEEN 1 AND 6
                 AND (prev_status = 7 OR prev_status IS NULL)
            THEN 1 ELSE 0
        END AS is_cycle_start
    FROM ordered
),
tagged AS (
    SELECT
        ClientId,
        BackupDate,
        StatusId,
        SUM(is_cycle_start) OVER (
            PARTITION BY ClientId
            ORDER BY BackupDate
            ROWS UNBOUNDED PRECEDING
        ) AS cycle_id
    FROM marks
    WHERE StatusId BETWEEN 1 AND 7
),
cycles AS (
    SELECT
        ClientId,
        cycle_id,
        MIN(BackupDate) AS start_dt,
        MIN(CASE WHEN StatusId = 7 THEN BackupDate END) AS end_dt
    FROM tagged
    WHERE cycle_id > 0
    GROUP BY ClientId, cycle_id
),
ultimo_finalizado AS (
    -- Último ciclo finalizado por cliente
    SELECT
        c.ClientId,
        c.start_dt,
        c.end_dt,
        ROW_NUMBER() OVER (
            PARTITION BY c.ClientId
            ORDER BY c.end_dt DESC
        ) AS rn
    FROM cycles c
    WHERE c.end_dt IS NOT NULL
),
clientes_com_ultimo_finalizado AS (
    SELECT
        uf.ClientId,
        uf.start_dt,
        uf.end_dt,
        DATEDIFF(day, CAST(uf.start_dt AS date), CAST(uf.end_dt AS date)) AS dias
    FROM ultimo_finalizado uf
    WHERE uf.rn = 1
),
-- Aplicamos o MESMO critério da sua checagem:
clientes_filtrados AS (
    SELECT cuf.*
    FROM clientes_com_ultimo_finalizado cuf
    JOIN client.client cli
      ON cli.ClientId = cuf.ClientId
    WHERE cli.StatusID = 7
      AND EXISTS (
          SELECT 1
          FROM client.ClientBackups cbx
          WHERE cbx.ClientID = cuf.ClientID
            AND cbx.StatusID < 7
      )
),
bucketizado AS (
    SELECT
        ClientId,
        dias,
        FLOOR(dias * 1.0 / @range_size) AS bucket_id
    FROM clientes_filtrados
)

    SELECT DISTINCT
        bucket_id,
		cli.ClientID,null as BackupDate, OrgName,TaxID,DocumentTypeID, IsSmartnetFirst, cli.StatusID, cst.Name as 'StatusDescription', cli.CreatedDate, cli.ModifiedDate,
        CONCAT(
            (@range_size * bucket_id) + 1,
            '-',
            (@range_size * (bucket_id + 1)),
            ' dias'
        ) AS Faixa
    FROM bucketizado b
	INNER JOIN Client.Client cli
on cli.ClientID = b.clientid
  inner join 
client.ClientStatus cst
on 
    cst.ClientStatusId = cli.StatusID

";

            // Cria parâmetros nomeados
            var pStart = new SqlParameter("@dateStart", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateStart ?? DBNull.Value
            };
            var pEnd = new SqlParameter("@dateEnd", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateEnd ?? DBNull.Value
            };

            var result = await _context.Database
                .SqlQueryRaw<ClientChartReportExportDto>(sql, pStart, pEnd)
                .ToListAsync();

            return result;
        }



        public async Task<IEnumerable<ClientFinishedRangeDto>> GetClientStatusRange(DateTime? dateStart = null, DateTime? dateEnd = null)
        {
            const string sql = @"
-- =========================
-- CONSOLIDADO: média (dias) por StatusId (1..7)
-- =========================
DECLARE @include_open_7 BIT = 1; -- 1 = incluir tempo do 7 até hoje se não houver próximo ciclo
                                 -- 0 = só até o próximo ciclo (pode ""sumir"" se não houver próximo)

;WITH ordered AS (
    SELECT
        cb.ClientID,
        cb.BackupID,               -- <- ajuste para a PK real
        cb.BackupDate,
        cb.StatusId,
        LAG(cb.StatusId) OVER (
            PARTITION BY cb.ClientID
            ORDER BY cb.BackupDate, cb.BackupID
        ) AS prev_status
    FROM client.ClientBackups cb
),
marks AS (
    SELECT
        ClientID,
        BackupID,
        BackupDate,
        StatusId,
        CASE
            WHEN StatusId BETWEEN 1 AND 6
                 AND (prev_status = 7 OR prev_status IS NULL)
            THEN 1 ELSE 0
        END AS is_cycle_start
    FROM ordered
),
tagged AS (
    SELECT
        ClientID,
        BackupID,
        BackupDate,
        StatusId,
        SUM(is_cycle_start) OVER (
            PARTITION BY ClientID
            ORDER BY BackupDate, BackupID
            ROWS UNBOUNDED PRECEDING
        ) AS cycle_id
    FROM marks
    WHERE StatusId BETWEEN 1 AND 7
),
cycles AS (
    SELECT
        ClientID,
        cycle_id,
        MIN(BackupDate) AS start_dt,
        MIN(CASE WHEN StatusId = 7 THEN BackupDate END) AS end_dt
    FROM tagged
    WHERE cycle_id > 0
    GROUP BY ClientID, cycle_id
),
cycles_finalizados AS (
    SELECT * FROM cycles WHERE end_dt IS NOT NULL
),
proximo_ciclo AS (
    -- Início do próximo ciclo (para fechar o tempo do 7)
    SELECT
        cf.ClientID,
        cf.cycle_id,
        LEAD(cf.start_dt) OVER (
            PARTITION BY cf.ClientID
            ORDER BY cf.end_dt
        ) AS next_cycle_start
    FROM cycles_finalizados cf
),
linhas_com_next AS (
    -- Linhas 1..7 do ciclo com a próxima data do histórico
    SELECT
        t.ClientID,
        t.cycle_id,
        t.BackupID,
        t.BackupDate,
        t.StatusId,
        LEAD(t.BackupDate) OVER (
            PARTITION BY t.ClientID, t.cycle_id
            ORDER BY t.BackupDate, t.BackupID
        ) AS next_dt
    FROM tagged t
    JOIN cycles_finalizados cf
      ON cf.ClientID = t.ClientID
     AND cf.cycle_id = t.cycle_id
),
duracoes_1a6 AS (
    -- 1..6: de cada mudança até a próxima ou até o fim do ciclo (primeiro 7)
    SELECT
        l.ClientID,
        l.cycle_id,
        l.StatusId,
        CAST(l.BackupDate AS datetime) AS ini,
        CAST(COALESCE(l.next_dt, cf.end_dt) AS datetime) AS fim
    FROM linhas_com_next l
    JOIN cycles_finalizados cf
      ON cf.ClientID = l.ClientID
     AND cf.cycle_id = l.cycle_id
    WHERE l.StatusId BETWEEN 1 AND 6
),
duracoes_7 AS (
    -- 7: do fim do ciclo até o próximo ciclo; se não houver, até agora (se @include_open_7 = 1)
    SELECT
        cf.ClientID,
        cf.cycle_id,
        7 AS StatusId,
        cf.end_dt AS ini,
        CASE
            WHEN pc.next_cycle_start IS NOT NULL THEN pc.next_cycle_start
            WHEN @include_open_7 = 1 THEN GETDATE()
            ELSE NULL
        END AS fim
    FROM cycles_finalizados cf
    LEFT JOIN proximo_ciclo pc
      ON pc.ClientID = cf.ClientID
     AND pc.cycle_id = cf.cycle_id
    WHERE (pc.next_cycle_start IS NOT NULL) OR (@include_open_7 = 1)
),
duracoes_unificadas AS (
    SELECT ClientID, cycle_id, StatusId, ini, fim FROM duracoes_1a6
    UNION ALL
    SELECT ClientID, cycle_id, StatusId, ini, fim FROM duracoes_7
),
duracoes_em_dias AS (
    SELECT
        ClientID,
        cycle_id,
        StatusId,
        DATEDIFF(day, CAST(ini AS date), CAST(fim AS date)) AS dias
    FROM duracoes_unificadas
    WHERE fim IS NOT NULL AND fim > ini
),
por_ciclo_status AS (
    -- Soma trechos dentro do mesmo ciclo/status
    SELECT
        ClientID,
        cycle_id,
        StatusId,
        SUM(dias) AS dias
    FROM duracoes_em_dias
    GROUP BY ClientID, cycle_id, StatusId
)
SELECT
    cst.Name AS Range,
    CAST(AVG(1.0 * pcs.dias) AS INT) AS Total
FROM por_ciclo_status pcs
JOIN client.ClientStatus cst
  ON cst.ClientStatusId = pcs.StatusId
GROUP BY pcs.StatusId, cst.Name
ORDER BY pcs.StatusId;
";

            // Cria parâmetros nomeados
            var pStart = new SqlParameter("@dateStart", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateStart ?? DBNull.Value
            };
            var pEnd = new SqlParameter("@dateEnd", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateEnd ?? DBNull.Value
            };

            var result = await _context.Database
                .SqlQueryRaw<ClientFinishedRangeDto>(sql, pStart, pEnd)
                .ToListAsync();

            return result;
        }



    



    
        public async Task<IEnumerable<ClientChartReportExportDto>> GetClientStatusRangeExport(DateTime? dateStart = null, DateTime? dateEnd = null)
        {
            const string sql = @"



-- =========================
-- DETALHADO p/ export: média por Cliente/Status (1..7) + bucket
-- =========================
DECLARE @range_size INT = 10;     -- tamanho da faixa
DECLARE @include_open_7 BIT = 1;  -- manter 7 sempre presente (até hoje se não houver próximo)

;WITH ordered AS (
    SELECT
        cb.ClientID,
        cb.BackupID,               -- <- ajuste para a PK real
        cb.BackupDate,
        cb.StatusId,
        LAG(cb.StatusId) OVER (
            PARTITION BY cb.ClientID
            ORDER BY cb.BackupDate, cb.BackupID
        ) AS prev_status
    FROM client.ClientBackups cb
),
marks AS (
    SELECT
        ClientID,
        BackupID,
        BackupDate,
        StatusId,
        CASE
            WHEN StatusId BETWEEN 1 AND 6
                 AND (prev_status = 7 OR prev_status IS NULL)
            THEN 1 ELSE 0
        END AS is_cycle_start
    FROM ordered
),
tagged AS (
    SELECT
        ClientID,
        BackupID,
        BackupDate,
        StatusId,
        SUM(is_cycle_start) OVER (
            PARTITION BY ClientID
            ORDER BY BackupDate, BackupID
            ROWS UNBOUNDED PRECEDING
        ) AS cycle_id
    FROM marks
    WHERE StatusId BETWEEN 1 AND 7
),
cycles AS (
    SELECT
        ClientID,
        cycle_id,
        MIN(BackupDate) AS start_dt,
        MIN(CASE WHEN StatusId = 7 THEN BackupDate END) AS end_dt
    FROM tagged
    WHERE cycle_id > 0
    GROUP BY ClientID, cycle_id
),
cycles_finalizados AS (
    SELECT * FROM cycles WHERE end_dt IS NOT NULL
),
proximo_ciclo AS (
    SELECT
        cf.ClientID,
        cf.cycle_id,
        LEAD(cf.start_dt) OVER (
            PARTITION BY cf.ClientID
            ORDER BY cf.end_dt
        ) AS next_cycle_start
    FROM cycles_finalizados cf
),
linhas_com_next AS (
    SELECT
        t.ClientID,
        t.cycle_id,
        t.BackupID,
        t.BackupDate,
        t.StatusId,
        LEAD(t.BackupDate) OVER (
            PARTITION BY t.ClientID, t.cycle_id
            ORDER BY t.BackupDate, t.BackupID
        ) AS next_dt
    FROM tagged t
    JOIN cycles_finalizados cf
      ON cf.ClientID = t.ClientID
     AND cf.cycle_id = t.cycle_id
),
duracoes_1a6 AS (
    SELECT
        l.ClientID,
        l.cycle_id,
        l.StatusId,
        CAST(l.BackupDate AS datetime) AS ini,
        CAST(COALESCE(l.next_dt, cf.end_dt) AS datetime) AS fim
    FROM linhas_com_next l
    JOIN cycles_finalizados cf
      ON cf.ClientID = l.ClientID
     AND cf.cycle_id = l.cycle_id
    WHERE l.StatusId BETWEEN 1 AND 6
),
duracoes_7 AS (
    SELECT
        cf.ClientID,
        cf.cycle_id,
        7 AS StatusId,
        cf.end_dt AS ini,
        CASE
            WHEN pc.next_cycle_start IS NOT NULL THEN pc.next_cycle_start
            WHEN @include_open_7 = 1 THEN GETDATE()
            ELSE NULL
        END AS fim
    FROM cycles_finalizados cf
    LEFT JOIN proximo_ciclo pc
      ON pc.ClientID = cf.ClientID
     AND pc.cycle_id = cf.cycle_id
    WHERE (pc.next_cycle_start IS NOT NULL) OR (@include_open_7 = 1)
),
duracoes_unificadas AS (
    SELECT ClientID, cycle_id, StatusId, ini, fim FROM duracoes_1a6
    UNION ALL
    SELECT ClientID, cycle_id, StatusId, ini, fim FROM duracoes_7
),
duracoes_em_dias AS (
    SELECT
        ClientID,
        cycle_id,
        StatusId,
        DATEDIFF(day, CAST(ini AS date), CAST(fim AS date)) AS dias
    FROM duracoes_unificadas
    WHERE fim IS NOT NULL AND fim > ini
),
por_ciclo_status AS (
    SELECT
        ClientID,
        cycle_id,
        StatusId,
        SUM(dias) AS dias
    FROM duracoes_em_dias
    GROUP BY ClientID, cycle_id, StatusId
),
media_por_cliente_status AS (
    -- Média de dias por Cliente e Status (1..7), ao longo de todos os ciclos finalizados
    SELECT
        ClientID,
        StatusId,
        AVG(1.0 * dias) AS media_dias
    FROM por_ciclo_status
    GROUP BY ClientID, StatusId
),
bucketizado AS (
    SELECT
        mpcs.ClientID,
        mpcs.StatusId,
        mpcs.media_dias,
        FLOOR(mpcs.media_dias / @range_size) AS bucket_id
    FROM media_por_cliente_status mpcs
)
SELECT

	b.ClientID,null as BackupDate, cli.OrgName,cli.TaxID,null as DocumentTypeID,null as IsSmartnetFirst, b.StatusId, cst.Name as 'StatusDescription', cli.CreatedDate, cli.ModifiedDate, CAST(CAST(b.media_dias as INT) AS VARCHAR(255)) AS faixa
FROM bucketizado b
JOIN client.Client cli
  ON cli.ClientID = b.ClientID
JOIN client.ClientStatus cst
  ON cst.ClientStatusId = b.StatusId
ORDER BY b.StatusId, b.bucket_id, b.ClientID;
";

            // Cria parâmetros nomeados
            var pStart = new SqlParameter("@dateStart", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateStart ?? DBNull.Value
            };
            var pEnd = new SqlParameter("@dateEnd", System.Data.SqlDbType.Date)
            {
                Value = (object?)dateEnd ?? DBNull.Value
            };

            var result = await _context.Database
                .SqlQueryRaw<ClientChartReportExportDto>(sql, pStart, pEnd)
                .ToListAsync();

            return result;
        }



        public async Task<IEnumerable<ClientDashboardByCCDto>> ClientDashboardByCC()
        {
            



            var sql = @"
               SELECT
    u.Name        AS UserName,
    cli.StatusID,
    cs.Name       AS StatusName,
    COUNT(*)      AS Count
FROM Client.Client cli
INNER JOIN Client.ClientResponsiblePersonnel crp
    ON crp.ClientID = cli.ClientID
   AND crp.ResponsibilityTypeID = 14
INNER JOIN [Identity].[User] u
    ON u.UserID = crp.UserID
INNER JOIN Client.ClientStatus cs
    ON cs.ClientStatusID = cli.StatusID
WHERE
    cli.StatusID BETWEEN 2 AND 6
GROUP BY
    u.Name,
    cli.StatusID,
    cs.Name
ORDER BY
    u.Name,
    cli.StatusID;

            ";



            var result = await _context.Database
                .SqlQueryRaw<ClientDashboardByCCDto>(sql)  // <<-- aqui muda para SqlQueryRaw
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
