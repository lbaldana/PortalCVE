using DataEntry.Audit.Domain.Entities;
using DataEntry.Audit.Domain.Interfaces.Repositories;
using DataEntry.Audit.Domain.Enums;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    /// <summary>
    /// Repositório para a entidade AuditEntry
    /// </summary>
    public class AuditEntryRepository(DataEntryDbContext context) : GenericRepository<AuditEntry>(context), IAuditEntryRepository
    {

        /// <summary>
        /// Obtém logs de auditoria por entidade
        /// </summary>
        public async Task<IEnumerable<AuditEntry>> GetByEntityNameAsync(string entityName)
        {
            return await _context.AuditEntries
                .Where(a => a.EntityName == entityName)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync();
        }

        /// <summary>
        /// Obtém logs de auditoria por ID da entidade
        /// </summary>
        public async Task<IEnumerable<AuditEntry>> GetByEntityIdAsync(string entityId)
        {
            return await _context.AuditEntries
                .Where(a => a.EntityId == entityId)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync();
        }

        /// <summary>
        /// Obtém logs de auditoria por usuário
        /// </summary>
        public async Task<IEnumerable<AuditEntry>> GetByUserIdAsync(int userId)
        {
            return await _context.AuditEntries
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync();
        }

        /// <summary>
        /// Obtém logs de auditoria por período
        /// </summary>
        public async Task<IEnumerable<AuditEntry>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.AuditEntries
                .Where(a => a.Timestamp >= startDate && a.Timestamp <= endDate)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync();
        }

        /// <summary>
        /// Obtém logs de auditoria por ação
        /// </summary>
        public async Task<IEnumerable<AuditEntry>> GetByActionAsync(string action)
        {
            return await _context.AuditEntries
                .Where(a => a.Action.ToString() == action)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync();
        }

        /// <summary>
        /// Obtém todos os logs de auditoria com paginação
        /// </summary>
        public async Task<(IEnumerable<AuditEntry> Entries, int TotalCount)> GetAllAsync(int page, int pageSize)
        {
            var totalCount = await _context.AuditEntries.CountAsync();
            
            var entries = await _context.AuditEntries
                .OrderByDescending(a => a.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (entries, totalCount);
        }

        /// <summary>
        /// Busca entradas de auditoria por usuário com filtros
        /// </summary>
        public async Task<(IEnumerable<AuditEntry> Items, int TotalCount)> GetAuditEntriesAsync(
            int userId,
            string? entityName = null,
            AuditAction? action = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int page = 1,
            int pageSize = 20)
        {
            var query = _context.AuditEntries.AsQueryable();

            // Filtrar por usuário
            query = query.Where(x => x.UserId == userId);

            // Filtrar por entidade
            if (!string.IsNullOrEmpty(entityName))
            {
                query = query.Where(x => x.EntityName == entityName);
            }

            // Filtrar por ação
            if (action.HasValue)
            {
                query = query.Where(x => x.Action == action.Value);
            }

            // Filtrar por período
            if (startDate.HasValue)
            {
                query = query.Where(x => x.Timestamp >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(x => x.Timestamp <= endDate.Value);
            }

            // Ordenar por timestamp (mais recente primeiro)
            query = query.OrderByDescending(x => x.Timestamp);

            // Contar total
            var totalCount = await query.CountAsync();

            // Paginar
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        /// <summary>
        /// Busca entradas de auditoria de novos cadastros por usuário
        /// </summary>
        public async Task<(IEnumerable<AuditEntry> Items, int TotalCount)> GetNewAccountsAsync(
            int userId,     
            DateTime? startDate = null,
            DateTime? endDate = null,
            int page = 1,
            int pageSize = 20)
        {
            // Validar e ajustar parâmetros de paginação para performance
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 10, 200); // Limitar entre 10 e 200 registros por página

            var query = _context.AuditEntries.AsQueryable();

            // Filtrar por usuário
            query = query.Where(x => x.UserId == userId);

            // Filtrar por ação de criação e entidade ClientInfo
            query = query.Where(x => x.Action == AuditAction.Create && x.EntityName == "ClientInfo");

            // Filtrar por período
            if (startDate.HasValue)
            {
                query = query.Where(x => x.Timestamp >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(x => x.Timestamp <= endDate.Value);
            }

            // Ordenar por timestamp (mais recente primeiro)
            query = query.OrderByDescending(x => x.Timestamp);

            // Contar total
            var totalCount = await query.CountAsync();

            // Paginar
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Otimizar carregamento de dados relacionados
            await EnrichAuditEntriesAsync(items);

            return (items, totalCount);
        }

        /// <summary>
        /// Busca entradas de auditoria de edições por usuário
        /// </summary>
        public async Task<(IEnumerable<AuditEntry> Items, int TotalCount)> GetAccountEditsAsync(
            int userId,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int page = 1,
            int pageSize = 20)
        {
            // Validar e ajustar parâmetros de paginação para performance
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 10, 200); // Limitar entre 10 e 200 registros por página

            var query = _context.AuditEntries.AsQueryable();

            // Filtrar por usuário
            query = query.Where(x => x.UserId == userId);

            // Filtrar por ação de atualização e entidade ClientInfo
            query = query.Where(x => x.Action == AuditAction.Update && x.EntityName == "ClientInfo");

            // Filtrar por período
            if (startDate.HasValue)
            {
                query = query.Where(x => x.Timestamp >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(x => x.Timestamp <= endDate.Value);
            }

            // Ordenar por timestamp (mais recente primeiro)
            query = query.OrderByDescending(x => x.Timestamp);

            // Contar total
            var totalCount = await query.CountAsync();

            // Paginar
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Otimizar carregamento de dados relacionados
            await EnrichAuditEntriesAsync(items);

            return (items, totalCount);
        }

        /// <summary>
        /// Enriquece as entradas de auditoria com dados relacionados (usuários e integrações)
        /// </summary>
        private async Task EnrichAuditEntriesAsync(IEnumerable<AuditEntry> auditEntries)
        {
            if (!auditEntries.Any()) return;

            var userIds = auditEntries
                .Where(ae => ae.UserId.HasValue)
                .Select(ae => ae.UserId)
                .Distinct()
                .ToList();

            var integrationControlIds = auditEntries
                .Where(ae => ae.IntegrationControlID.HasValue)
                .Select(ae => ae.IntegrationControlID)
                .Distinct()
                .ToList();

            // Carregar usuários em batch
            var users = new Dictionary<int, string>();
            if (userIds.Any())
            {
                var userEntities = await _context.Users
                    .Where(u => userIds.Contains(u.UserID))
                    .Select(u => new { u.UserID, u.Name })
                    .ToListAsync();

                users = userEntities.ToDictionary(u => u.UserID, u => u.Name);
            }

            // Carregar controles de integração com status em batch (respeitando bounded contexts)
            var integrationControls = new Dictionary<int, (string SendStatusName, string ReturnStatusName, string IntegrationTypeName)>();
            if (integrationControlIds.Any())
            {
                var integrationEntities = await _context.IntegrationControls
                    .Include(ic => ic.SendStatus)
                    .Include(ic => ic.ReturnStatus)
                    .Include(ic => ic.IntegrationType)
                    .Where(ic => integrationControlIds.Contains(ic.IntegrationControlID))
                    .Select(ic => new
                    {
                        ic.IntegrationControlID,
                        SendStatusName = ic.SendStatus != null ? ic.SendStatus.Name : "Não definido",
                        ReturnStatusName = ic.ReturnStatus != null ? ic.ReturnStatus.Name : "Não definido",
                        IntegrationTypeName = ic.IntegrationType != null ? ic.IntegrationType.Name : "Não definido"
                    })
                    .ToListAsync();

                integrationControls = integrationEntities.ToDictionary(
                    ic => ic.IntegrationControlID,
                    ic => (ic.SendStatusName, ic.ReturnStatusName, ic.IntegrationTypeName)
                );
            }

            // Enriquecer com nomes de usuários e informações de integração
            foreach (var auditEntry in auditEntries)
            {
                // Atualizar nome do usuário
                if (auditEntry.UserId.HasValue && users.ContainsKey(auditEntry.UserId.Value))
                {
                    auditEntry.UserName = users[auditEntry.UserId.Value];
                }

                // Adicionar informações de status de integração no AdditionalInfo
                if (auditEntry.IntegrationControlID.HasValue && integrationControls.ContainsKey(auditEntry.IntegrationControlID.Value))
                {
                    var (sendStatusName, returnStatusName, integrationTypeName) = integrationControls[auditEntry.IntegrationControlID.Value];
                    
                    // Criar JSON estruturado com os dados de integração
                    var integrationData = new
                    {
                        IntegrationControlID = auditEntry.IntegrationControlID.Value,
                        SendStatus = new { Name = sendStatusName },
                        ReturnStatus = new { Name = returnStatusName },
                        IntegrationType = new { Name = integrationTypeName }
                    };
                    
                    var integrationJson = System.Text.Json.JsonSerializer.Serialize(integrationData);
                    auditEntry.AdditionalInfo = integrationJson;
                }
            }
        }

        /// <summary>
        /// Busca entradas de auditoria com informações de integração por usuário
        /// </summary>
        public async Task<(IEnumerable<object> Items, int TotalCount)> GetAuditEntriesWithIntegrationAsync(
            int userId,
            string? entityName = null,
            AuditAction? action = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int page = 1,
            int pageSize = 20)
        {
            // Query base para auditoria
            var query = _context.AuditEntries.AsQueryable();

            // Filtrar por usuário
            query = query.Where(a => a.UserId == userId);

            // Aplicar filtros opcionais
            if (!string.IsNullOrEmpty(entityName))
                query = query.Where(a => a.EntityName == entityName);

            if (action.HasValue)
                query = query.Where(a => a.Action == action.Value);

            if (startDate.HasValue)
                query = query.Where(a => a.Timestamp >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(a => a.Timestamp <= endDate.Value);

            // Contar total de registros
            var totalCount = await query.CountAsync();

            // Aplicar paginação e ordenação
            var auditEntries = await query
                .OrderByDescending(a => a.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Fazer join manual com IntegrationControl
            var integrationControlIds = auditEntries
                .Where(a => a.IntegrationControlID.HasValue)
                .Select(a => a.IntegrationControlID!.Value)
                .Distinct()
                .ToList();

            var integrationControls = new Dictionary<int, object>();

            if (integrationControlIds.Any())
            {
                var integrationData = await _context.IntegrationControls
                    .Where(ic => integrationControlIds.Contains(ic.IntegrationControlID))
                    .Select(ic => new
                    {
                        ic.IntegrationControlID,
                        ic.EntityName,
                        ic.SourceEntityID,
                        ic.IntegrationSequence,
                        ic.ExternalKey,
                        SendStatus = ic.SendStatus != null ? new
                        {
                            Id = ic.SendStatus.StatusID,
                            Name = ic.SendStatus.Name,
                            Code = ic.SendStatus.Code,
                            IsSuccess = ic.SendStatus.IsSuccess
                        } : null,
                        ReturnStatus = ic.ReturnStatus != null ? new
                        {
                            Id = ic.ReturnStatus.StatusID,
                            Name = ic.ReturnStatus.Name,
                            Code = ic.ReturnStatus.Code,
                            IsSuccess = ic.ReturnStatus.IsSuccess
                        } : null
                    })
                    .ToListAsync();

                foreach (var ic in integrationData)
                {
                    integrationControls[ic.IntegrationControlID] = new
                    {
                        Id = ic.IntegrationControlID,
                        EntityName = ic.EntityName,
                        SourceEntityID = ic.SourceEntityID,
                        IntegrationSequence = ic.IntegrationSequence,
                        ExternalKey = ic.ExternalKey,
                        SendStatus = ic.SendStatus,
                        ReturnStatus = ic.ReturnStatus
                    };
                }
            }

            // Criar objetos de resultado com join manual
            var results = auditEntries.Select(a => new
            {
                Id = a.Id,
                Action = a.Action,
                EntityName = a.EntityName,
                EntityId = a.EntityId,
                IntegrationControlID = a.IntegrationControlID,
                TableName = a.TableName,
                OldValues = a.OldValues,
                NewValues = a.NewValues,
                ChangedProperties = a.ChangedProperties,
                UserId = a.UserId,
                UserName = a.UserName,
                Timestamp = a.Timestamp,
                IntegrationControl = a.IntegrationControlID.HasValue && integrationControls.ContainsKey(a.IntegrationControlID.Value)
                    ? integrationControls[a.IntegrationControlID.Value]
                    : null,
                // Propriedades específicas para compatibilidade com frontend
                CompanyName = ExtractValueFromJson(a.NewValues, "OrgName") ?? 
                             ExtractValueFromJson(a.NewValues, "EntityName") ?? 
                             ExtractValueFromJson(a.NewValues, "CompanyName"),
                TaxID = ExtractValueFromJson(a.NewValues, "TaxID"),
                TicketNumber = ExtractTicketNumberFromAdditionalInfo(a.AdditionalInfo)
            }).Cast<object>().ToList();

            return (results, totalCount);
        }

        /// <summary>
        /// Extrai valor de um campo específico do JSON
        /// </summary>
        private static string? ExtractValueFromJson(string? jsonString, string fieldName)
        {
            if (string.IsNullOrEmpty(jsonString))
                return null;

            try
            {
                var jsonData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(jsonString);
                return jsonData?.GetValueOrDefault(fieldName)?.ToString();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Extrai número do ticket das informações adicionais
        /// </summary>
        private static string? ExtractTicketNumberFromAdditionalInfo(string? additionalInfo)
        {
            if (string.IsNullOrEmpty(additionalInfo))
                return null;

            // Usar regex para extrair padrão de ticket como "Integration Control #1"
            var match = System.Text.RegularExpressions.Regex.Match(additionalInfo, @"Integration Control #(\d+)");
            return match.Success ? $"#" + match.Groups[1].Value : null;
        }
    }
}