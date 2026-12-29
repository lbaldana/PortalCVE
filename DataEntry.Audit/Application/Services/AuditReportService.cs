using AutoMapper;
using DataEntry.Audit.Application.DTOs;
using DataEntry.Audit.Application.Interfaces;
using DataEntry.Audit.Domain.Enums;
using DataEntry.Audit.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Services;
using Microsoft.Extensions.Logging;

namespace DataEntry.Audit.Application.Services
{
    /// <summary>
    /// Serviço de aplicação para relatórios de auditoria
    /// </summary>
    public class AuditReportService : IAuditReportService
    {
        private readonly IAuditReportDomainService _auditReportDomainService;
        private readonly IMapper _mapper;
        private readonly ILogger<AuditReportService> _logger;

        public AuditReportService(
            IAuditReportDomainService auditReportDomainService, 
            IMapper mapper,
            ILogger<AuditReportService> logger)
        {
            _auditReportDomainService = auditReportDomainService ?? throw new ArgumentNullException(nameof(auditReportDomainService));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }



        /// <summary>
        /// Busca estatísticas de auditoria por usuário
        /// </summary>
        public async Task<AuditStatisticsDto> GetAuditStatisticsAsync(int userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            if (userId <= 0)
                throw new ArgumentException("UserId deve ser maior que zero", nameof(userId));

            return await _auditReportDomainService.GetAuditStatisticsAsync(userId, startDate, endDate);
        }

        /// <summary>
        /// Busca relatório de auditoria com informações de integração por usuário
        /// </summary>
        public async Task<AuditReportResponseDto> GetAuditEntriesWithIntegrationAsync(int userId, AuditReportFilterDto filter)
        {
            if (userId <= 0)
                throw new ArgumentException("UserId deve ser maior que zero", nameof(userId));

            _logger.LogDebug("Chamando Domain Service para buscar entradas com integração. UserId: {UserId}, Filtros: {@Filter}", userId, filter);

            // Application chama Domain Service (não Repository!)
            var (auditEntries, totalCount) = await _auditReportDomainService.GetAuditEntriesWithIntegrationAsync(userId, filter);

            _logger.LogInformation("Domain Service retornou {Count} entradas de auditoria com integração, TotalCount: {TotalCount}", 
                auditEntries?.Count() ?? 0, totalCount);

            // Mapear objetos anônimos para DTOs
            var reportItems = auditEntries?.Select(item => MapToAuditEntryWithIntegrationDto(item)).ToList() ?? new List<AuditEntryWithIntegrationDto>();

            _logger.LogInformation("Mapeamento concluído. {MappedCount} itens mapeados", reportItems?.Count ?? 0);

            var result = new AuditReportResponseDto
            {
                Items = reportItems ?? new List<AuditEntryWithIntegrationDto>(),
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / filter.PageSize)
            };

            _logger.LogInformation("Retornando resultado com integração: {TotalCount} itens, {Page}/{TotalPages} páginas", 
                result.TotalCount, result.Page, result.TotalPages);

            return result;
        }

        /// <summary>
        /// Mapeia objeto anônimo para AuditEntryWithIntegrationDto
        /// </summary>
        private static AuditEntryWithIntegrationDto MapToAuditEntryWithIntegrationDto(object item)
        {
            // Usar reflection para mapear propriedades do objeto anônimo
            var itemType = item.GetType();
            var dto = new AuditEntryWithIntegrationDto();

            // Mapear propriedades básicas
            dto.Id = (int)itemType.GetProperty("Id")?.GetValue(item)!;
            dto.Action = (AuditAction)itemType.GetProperty("Action")?.GetValue(item)!;
            dto.EntityName = (string)itemType.GetProperty("EntityName")?.GetValue(item)!;
            dto.EntityId = (string?)itemType.GetProperty("EntityId")?.GetValue(item);
            dto.IntegrationControlID = (int?)itemType.GetProperty("IntegrationControlID")?.GetValue(item);
            dto.TableName = (string)itemType.GetProperty("TableName")?.GetValue(item)!;
            dto.OldValues = (string?)itemType.GetProperty("OldValues")?.GetValue(item);
            dto.NewValues = (string?)itemType.GetProperty("NewValues")?.GetValue(item);
            dto.ChangedProperties = (string?)itemType.GetProperty("ChangedProperties")?.GetValue(item);
            dto.UserId = (int?)itemType.GetProperty("UserId")?.GetValue(item);
            dto.UserName = (string?)itemType.GetProperty("UserName")?.GetValue(item);
            dto.Timestamp = (DateTime)itemType.GetProperty("Timestamp")?.GetValue(item)!;

            // Mapear informações extras para compatibilidade
            dto.CompanyName = (string?)itemType.GetProperty("CompanyName")?.GetValue(item);
            dto.TaxID = (string?)itemType.GetProperty("TaxID")?.GetValue(item);
            dto.TicketNumber = (string?)itemType.GetProperty("TicketNumber")?.GetValue(item);

            // Mapear IntegrationControl se existir
            var integrationControlObj = itemType.GetProperty("IntegrationControl")?.GetValue(item);
            if (integrationControlObj != null)
            {
                var icType = integrationControlObj.GetType();
                dto.IntegrationControl = new IntegrationControlDto
                {
                    Id = (int)icType.GetProperty("Id")?.GetValue(integrationControlObj)!,
                    EntityName = (string)icType.GetProperty("EntityName")?.GetValue(integrationControlObj)!,
                    SourceEntityID = (int)icType.GetProperty("SourceEntityID")?.GetValue(integrationControlObj)!,
                    IntegrationSequence = (int)icType.GetProperty("IntegrationSequence")?.GetValue(integrationControlObj)!,
                    ExternalKey = (string?)icType.GetProperty("ExternalKey")?.GetValue(integrationControlObj)
                };

                // Mapear SendStatus se existir
                var sendStatusObj = icType.GetProperty("SendStatus")?.GetValue(integrationControlObj);
                if (sendStatusObj != null)
                {
                    var ssType = sendStatusObj.GetType();
                    dto.IntegrationControl.SendStatus = new IntegrationStatusDto
                    {
                        Id = (int)ssType.GetProperty("Id")?.GetValue(sendStatusObj)!,
                        Name = (string)ssType.GetProperty("Name")?.GetValue(sendStatusObj)!,
                        Code = (string)ssType.GetProperty("Code")?.GetValue(sendStatusObj)!,
                        IsSuccess = (bool)ssType.GetProperty("IsSuccess")?.GetValue(sendStatusObj)!
                    };
                }

                // Mapear ReturnStatus se existir
                var returnStatusObj = icType.GetProperty("ReturnStatus")?.GetValue(integrationControlObj);
                if (returnStatusObj != null)
                {
                    var rsType = returnStatusObj.GetType();
                    dto.IntegrationControl.ReturnStatus = new IntegrationStatusDto
                    {
                        Id = (int)rsType.GetProperty("Id")?.GetValue(returnStatusObj)!,
                        Name = (string)rsType.GetProperty("Name")?.GetValue(returnStatusObj)!,
                        Code = (string)rsType.GetProperty("Code")?.GetValue(returnStatusObj)!,
                        IsSuccess = (bool)rsType.GetProperty("IsSuccess")?.GetValue(returnStatusObj)!
                    };
                }
            }

            return dto;
        }
    }
} 