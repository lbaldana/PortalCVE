using DataEntry.Integration.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Integration.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface específica para repositório de IntegrationControl
    /// Estende funcionalidades genéricas com métodos específicos do domínio
    /// </summary>
    public interface IIntegrationControlRepository : IRepository<IntegrationControl>
    {
        /// <summary>
        /// Busca controles de integração por entidade
        /// </summary>
        Task<List<IntegrationControl>> GetByEntityAsync(int entityTypeId, int sourceEntityId);
        
        /// <summary>
        /// Busca controles pendentes de aprovação
        /// </summary>
        Task<List<IntegrationControl>> GetPendingApprovalsAsync();
        
        /// <summary>
        /// Busca controles por usuário solicitante
        /// </summary>
        Task<List<IntegrationControl>> GetByUserRequestsAsync(int userId);
        
        /// <summary>
        /// Busca próxima sequência para uma entidade
        /// </summary>
        Task<int> GetNextSequenceAsync(int entityTypeId, int sourceEntityId);
        
        /// <summary>
        /// Busca controles por status
        /// </summary>
        Task<List<IntegrationControl>> GetByStatusAsync(int statusId);
        
        /// <summary>
        /// Atualiza status de envio
        /// </summary>
        Task UpdateSendStatusAsync(int integrationControlId, int statusId, string? message = null);
        
        /// <summary>
        /// Atualiza status de retorno
        /// </summary>
        Task UpdateReturnStatusAsync(int integrationControlId, int statusId, string? message = null);
        
        /// <summary>
        /// Busca controles com includes completos
        /// </summary>
        Task<IntegrationControl?> GetByIdWithIncludesAsync(int id);
        
        /// <summary>
        /// Busca controles de um tipo específico
        /// </summary>
        Task<List<IntegrationControl>> GetByEventTypeAsync(int eventTypeId);
        Task<IntegrationControl> CreateWithGMDMIDAsync(IntegrationControl integrationControl, string? gMDM_ID);
    }
}