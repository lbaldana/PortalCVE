using DataEntry.Audit.Application.DTOs;
using DataEntry.Audit.Domain.Entities;
using DataEntry.Audit.Domain.Interfaces.Repositories;
using DataEntry.Audit.Domain.Interfaces.Services;
using DataEntry.Audit.Domain.Enums;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace DataEntry.Audit.Domain.Services
{
    /// <summary>
    /// Serviço de domínio para relatórios de auditoria
    /// </summary>
    public class AuditReportDomainService : IAuditReportDomainService
    {
        private readonly IAuditEntryRepository _auditEntryRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<AuditReportDomainService> _logger;

        public AuditReportDomainService(
            IAuditEntryRepository auditEntryRepository,
            IMapper mapper,
            ILogger<AuditReportDomainService> logger)
        {
            _auditEntryRepository = auditEntryRepository ?? throw new ArgumentNullException(nameof(auditEntryRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Busca relatório de novos cadastros por usuário
        /// </summary>
        public async Task<(IEnumerable<AuditEntry> AuditEntries, int TotalCount)> GetNewAccountsReportAsync(int userId, AuditReportFilterDto filter)
        {
            _logger.LogInformation("Domain Service: Buscando novos cadastros. UserId: {UserId}, Filtros: {@Filter}", userId, filter);

            // Chama método específico do repository
            var (auditEntries, totalCount) = await _auditEntryRepository.GetNewAccountsAsync(
                userId,
                filter.StartDate,
                filter.EndDate,
                filter.Page,
                filter.PageSize);

            _logger.LogInformation("Domain Service: Repository retornou {Count} entradas, TotalCount: {TotalCount}", 
                auditEntries?.Count() ?? 0, totalCount);

            // Aplicar regras de domínio se necessário
            var validEntries = auditEntries?.Where(a => 
                a.Action == AuditAction.Create && 
                a.EntityName == "ClientInfo" &&
                a.UserId.HasValue) ?? Enumerable.Empty<AuditEntry>();

            _logger.LogInformation("Domain Service: Após filtros de domínio: {ValidCount} entradas válidas", 
                validEntries.Count());

            return (validEntries, totalCount);
        }

        /// <summary>
        /// Busca relatório de edições de contas por usuário
        /// </summary>
        public async Task<(IEnumerable<AuditEntry> AuditEntries, int TotalCount)> GetAccountEditsReportAsync(int userId, AuditReportFilterDto filter)
        {
            // Chama método específico do repository
            var (auditEntries, totalCount) = await _auditEntryRepository.GetAccountEditsAsync(
                userId,
                filter.StartDate,
                filter.EndDate,
                filter.Page,
                filter.PageSize);

            // Aplicar regras de domínio se necessário
            var validEntries = auditEntries?.Where(a => 
                a.Action == AuditAction.Update && 
                a.EntityName == "ClientInfo" &&
                a.UserId.HasValue) ?? Enumerable.Empty<AuditEntry>();

            return (validEntries, totalCount);
        }

        /// <summary>
        /// Busca estatísticas de auditoria por usuário
        /// </summary>
        public async Task<AuditStatisticsDto> GetAuditStatisticsAsync(int userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            // Buscar todos os dados de auditoria do usuário no período
            var (allItems, _) = await _auditEntryRepository.GetAuditEntriesAsync(
                userId,
                startDate: startDate,
                endDate: endDate,
                page: 1,
                pageSize: 1000); // Buscar muitos itens para estatísticas

            var statistics = new AuditStatisticsDto
            {
                TotalActions = allItems.Count(),
                TotalNewAccounts = allItems.Count(x => x.Action == AuditAction.Create && x.EntityName == "ClientInfo"),
                TotalAccountEdits = allItems.Count(x => x.Action == AuditAction.Update && x.EntityName == "ClientInfo"),
                ActionsByEntity = allItems.GroupBy(x => x.EntityName)
                    .ToDictionary(g => g.Key, g => g.Count()),
                ActionsByUser = allItems.GroupBy(x => x.UserName ?? "Unknown")
                    .ToDictionary(g => g.Key, g => g.Count()),
                ActivityTimeline = allItems.Select(x => x.Timestamp.Date).Distinct().OrderBy(x => x).ToList()
            };

            return statistics;
        }

        /// <summary>
        /// Busca entradas de auditoria com informações de integração por usuário
        /// </summary>
        public async Task<(IEnumerable<object> AuditEntries, int TotalCount)> GetAuditEntriesWithIntegrationAsync(int userId, AuditReportFilterDto filter)
        {
            _logger.LogInformation("Domain Service: Buscando entradas de auditoria com integração. UserId: {UserId}, Filtros: {@Filter}", userId, filter);

            // Chama método com join manual do repository
            var (auditEntries, totalCount) = await _auditEntryRepository.GetAuditEntriesWithIntegrationAsync(
                userId,
                filter.EntityName,
                filter.Action,
                filter.StartDate,
                filter.EndDate,
                filter.Page,
                filter.PageSize);

            _logger.LogInformation("Domain Service: Repository retornou {Count} entradas com integração, TotalCount: {TotalCount}", 
                auditEntries?.Count() ?? 0, totalCount);

            return (auditEntries, totalCount);
        }
    }
} 