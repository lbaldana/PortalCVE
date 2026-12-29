using DataEntry.Audit.Application.DTOs;
using DataEntry.Audit.Domain.Entities;

namespace DataEntry.Audit.Domain.Interfaces.Services
{
    /// <summary>
    /// Interface para serviços de domínio de relatórios de auditoria
    /// </summary>
    public interface IAuditReportDomainService
    {
        /// <summary>
        /// Busca relatório de novos cadastros por usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="filter">Filtros aplicados</param>
        /// <returns>Tupla com entradas de auditoria e total de registros</returns>
        Task<(IEnumerable<AuditEntry> AuditEntries, int TotalCount)> GetNewAccountsReportAsync(int userId, AuditReportFilterDto filter);

        /// <summary>
        /// Busca relatório de edições de contas por usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="filter">Filtros aplicados</param>
        /// <returns>Tupla com entradas de auditoria e total de registros</returns>
        Task<(IEnumerable<AuditEntry> AuditEntries, int TotalCount)> GetAccountEditsReportAsync(int userId, AuditReportFilterDto filter);

        /// <summary>
        /// Busca estatísticas de auditoria por usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="startDate">Data inicial</param>
        /// <param name="endDate">Data final</param>
        /// <returns>Estatísticas de auditoria</returns>
        Task<AuditStatisticsDto> GetAuditStatisticsAsync(int userId, DateTime? startDate = null, DateTime? endDate = null);

        /// <summary>
        /// Busca entradas de auditoria com informações de integração por usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="filter">Filtros aplicados</param>
        /// <returns>Tupla com objetos anônimos de auditoria com integração e total de registros</returns>
        Task<(IEnumerable<object> AuditEntries, int TotalCount)> GetAuditEntriesWithIntegrationAsync(int userId, AuditReportFilterDto filter);
    }
} 