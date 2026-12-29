using DataEntry.Audit.Domain.Entities;
using DataEntry.Audit.Domain.Enums;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Audit.Domain.Interfaces.Services
{
    /// <summary>
    /// Interface do serviço de domínio de auditoria
    /// Define os contratos para captura e armazenamento de logs de auditoria
    /// </summary>
    public interface IAuditDomainService : IGenericDomainService<AuditEntry>
    {
        /// <summary>
        /// Captura e salva logs de auditoria em lote
        /// </summary>
        /// <param name="auditEntries">Lista de logs de auditoria</param>
        /// <returns>Task de execução assíncrona</returns>
        Task SaveAuditEntriesAsync(IEnumerable<AuditEntry> auditEntries);
        
        /// <summary>
        /// Verifica se a auditoria está habilitada para a entidade especificada
        /// </summary>
        /// <param name="entity">Entidade auditável</param>
        /// <returns>True se a auditoria está habilitada</returns>
        bool IsAuditEnabled(AuditableEntity entity);
        
        /// <summary>
        /// Verifica se a auditoria está habilitada para a entidade especificada (sobrecarga para compatibilidade)
        /// </summary>
        /// <param name="entityName">Nome da entidade</param>
        /// <returns>True se a auditoria está habilitada</returns>
        bool IsAuditEnabled(string entityName);
        
        /// <summary>
        /// Obtém o ID do usuário atual
        /// </summary>
        /// <returns>ID do usuário ou null se não disponível</returns>
        string? GetCurrentUserId();
        
        /// <summary>
        /// Obtém o nome do usuário atual
        /// </summary>
        /// <returns>Nome do usuário ou null se não disponível</returns>
        string? GetCurrentUserName();
        
        /// <summary>
        /// Habilita auditoria para uma entidade específica
        /// </summary>
        /// <param name="entity">Entidade auditável</param>
        void EnableAuditForEntity(AuditableEntity entity);
        
        /// <summary>
        /// Desabilita auditoria para uma entidade específica
        /// </summary>
        /// <param name="entity">Entidade auditável</param>
        void DisableAuditForEntity(AuditableEntity entity);
        
        /// <summary>
        /// Habilita auditoria para uma entidade específica (sobrecarga para compatibilidade)
        /// </summary>
        /// <param name="entityName">Nome da entidade</param>
        void EnableAuditForEntity(string entityName);
        
        /// <summary>
        /// Desabilita auditoria para uma entidade específica (sobrecarga para compatibilidade)
        /// </summary>
        /// <param name="entityName">Nome da entidade</param>
        void DisableAuditForEntity(string entityName);

        // ===== MÉTODOS ESPECÍFICOS PARA WORKFLOW DE APROVAÇÃO =====

        /// <summary>
        /// Cria entrada de auditoria para request de integração (workflow de aprovação)
        /// </summary>
        /// <param name="integrationControlId">ID do IntegrationControl</param>
        /// <param name="entityName">Nome da entidade (ex: Cliente)</param>
        /// <param name="eventType">Tipo do evento (CREATE/UPDATE)</param>
        /// <param name="status">Status atual</param>
        /// <param name="proposedData">Dados propostos (opcional)</param>
        /// <param name="userId">ID do usuário (opcional)</param>
        /// <returns>Task de execução assíncrona</returns>
        Task CreateIntegrationRequestAuditAsync(int integrationControlId, string entityName, string eventType, string status, object? proposedData = null, int? userId = null);

        /// <summary>
        /// Atualiza auditoria quando status do workflow muda
        /// </summary>
        /// <param name="integrationControlId">ID do IntegrationControl</param>
        /// <param name="entityName">Nome da entidade</param>
        /// <param name="oldStatus">Status anterior</param>
        /// <param name="newStatus">Novo status</param>
        /// <param name="reason">Razão da mudança (opcional)</param>
        /// <param name="userId">ID do usuário (opcional)</param>
        /// <returns>Task de execução assíncrona</returns>
        Task CreateStatusChangeAuditAsync(int integrationControlId, string entityName, string oldStatus, string newStatus, string? reason = null, int? userId = null);

        /// <summary>
        /// Sincroniza auditoria baseada nos registros de IntegrationControl
        /// Usado pelo sistema de relatórios
        /// </summary>
        /// <param name="integrationControls">Lista de IntegrationControl para sincronizar</param>
        /// <returns>Task de execução assíncrona</returns>
        Task SyncAuditFromIntegrationControlAsync(IEnumerable<object> integrationControls);
    }
}