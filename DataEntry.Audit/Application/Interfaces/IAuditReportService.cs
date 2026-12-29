using DataEntry.Audit.Application.DTOs;

namespace DataEntry.Audit.Application.Interfaces
{
    /// <summary>
    /// Interface para serviços de aplicação de relatórios de auditoria
    /// </summary>
    public interface IAuditReportService
    {


        /// <summary>
        /// Busca estatísticas de auditoria por usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="startDate">Data inicial</param>
        /// <param name="endDate">Data final</param>
        /// <returns>Estatísticas de auditoria</returns>
        Task<AuditStatisticsDto> GetAuditStatisticsAsync(int userId, DateTime? startDate = null, DateTime? endDate = null);

        /// <summary>
        /// Busca relatório de auditoria com informações de integração por usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="filter">Filtros aplicados</param>
        /// <returns>Relatório paginado com informações de integração</returns>
        Task<AuditReportResponseDto> GetAuditEntriesWithIntegrationAsync(int userId, AuditReportFilterDto filter);
    }
} 