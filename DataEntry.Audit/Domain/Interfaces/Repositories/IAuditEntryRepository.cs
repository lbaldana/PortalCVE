using DataEntry.Audit.Domain.Entities;
using DataEntry.Audit.Domain.Enums;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Audit.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface para repository de AuditEntry
    /// </summary>
    public interface IAuditEntryRepository : IRepository<AuditEntry>
    {
        /// <summary>
        /// Busca entradas de auditoria por usuário com filtros
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="entityName">Nome da entidade (opcional)</param>
        /// <param name="action">Tipo da ação (opcional)</param>
        /// <param name="startDate">Data inicial (opcional)</param>
        /// <param name="endDate">Data final (opcional)</param>
        /// <param name="page">Página</param>
        /// <param name="pageSize">Tamanho da página</param>
        /// <returns>Lista paginada de entradas de auditoria</returns>
        Task<(IEnumerable<AuditEntry> Items, int TotalCount)> GetAuditEntriesAsync(
            int userId,
            string? entityName = null,
            AuditAction? action = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int page = 1,
            int pageSize = 20);

        /// <summary>
        /// Busca entradas de auditoria de novos cadastros por usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="startDate">Data inicial (opcional)</param>
        /// <param name="endDate">Data final (opcional)</param>
        /// <param name="page">Página</param>
        /// <param name="pageSize">Tamanho da página</param>
        /// <returns>Lista paginada de novos cadastros</returns>
        Task<(IEnumerable<AuditEntry> Items, int TotalCount)> GetNewAccountsAsync(
            int userId,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int page = 1,
            int pageSize = 20);

        /// <summary>
        /// Busca entradas de auditoria de edições por usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="startDate">Data inicial (opcional)</param>
        /// <param name="endDate">Data final (opcional)</param>
        /// <param name="page">Página</param>
        /// <param name="pageSize">Tamanho da página</param>
        /// <returns>Lista paginada de edições</returns>
        Task<(IEnumerable<AuditEntry> Items, int TotalCount)> GetAccountEditsAsync(
            int userId,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int page = 1,
            int pageSize = 20);

        /// <summary>
        /// Busca entradas de auditoria com informações de integração por usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="entityName">Nome da entidade (opcional)</param>
        /// <param name="action">Tipo da ação (opcional)</param>
        /// <param name="startDate">Data inicial (opcional)</param>
        /// <param name="endDate">Data final (opcional)</param>
        /// <param name="page">Página</param>
        /// <param name="pageSize">Tamanho da página</param>
        /// <returns>Lista paginada de entradas de auditoria com dados de integração</returns>
        Task<(IEnumerable<object> Items, int TotalCount)> GetAuditEntriesWithIntegrationAsync(
            int userId,
            string? entityName = null,
            AuditAction? action = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int page = 1,
            int pageSize = 20);
    }
}