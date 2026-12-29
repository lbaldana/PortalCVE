using DataEntry.Integration.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Integration.Domain.Interfaces.Services
{
    /// <summary>
    /// Interface do serviço de domínio de integração
    /// Define regras de negócio para controle de integrações
    /// </summary>
    public interface IIntegrationDomainService : IGenericDomainService<IntegrationControl>
    {
        /// <summary>
        /// Cria um controle de integração para criação de entidade
        /// </summary>
        Task<IntegrationControl> CreateEntityRequestAsync(
            int entityTypeID,
            string entityName, 
            int eventID,
            object proposedData,
            string requestedByUserName,
            string? businessJustification = null,
            int clientId = 0,
            bool? isUrgentBilling = false,
            string? GMDM_ID = null
            );


        Task<IntegrationControl> CreateEntityBCKRequestAsync(
         int entityTypeID,
         string entityName,
         int eventID,
         object proposedData,
         string requestedByUserName,
         string? businessJustification = null,
         int clientId = 0);


        /// <summary>
        /// Cria um controle de integração para atualização de entidade
        /// </summary>
        Task<IntegrationControl> UpdateEntityRequestAsync(
            int entityTypeID,
            int sourceEntityId,
            string entityName,
            int eventID,
            object currentData,
            object proposedData,
            string requestedByUserName,
            string? businessJustification = null);
        
        /// <summary>
        /// Aprova uma solicitação de integração
        /// </summary>
        Task<IntegrationControl> ApproveRequestAsync(
            int integrationControlId,
            string approvedByUserName,
            string? comments = null,
            string? ticketNumber = null);
        
        /// <summary>
        /// Rejeita uma solicitação de integração
        /// </summary>
        Task<IntegrationControl> RejectRequestAsync(
            int integrationControlId,
            string rejectedByUserName,
            string reason,
            string? comments = null);
        
        /// <summary>
        /// Atualiza status de processamento
        /// </summary>
        Task UpdateProcessingStatusAsync(
            int integrationControlId,
            int statusID,
            string? message = null,
            string? externalKey = null);
        
        /// <summary>
        /// Busca solicitações pendentes de aprovação
        /// </summary>
        Task<List<IntegrationControl>> GetPendingApprovalsAsync();
        
        /// <summary>
        /// Busca solicitações de um usuário
        /// </summary>
        Task<List<IntegrationControl>> GetUserRequestsAsync(int userId);
        
        /// <summary>
        /// Valida se uma entidade pode ser integrada
        /// </summary>
        Task<bool> CanIntegrateEntityAsync(int entityTypeID, int? sourceEntityId = null);
        
        /// <summary>
        /// Busca ID de tipo de entidade por código
        /// </summary>
        Task<int> GetEntityTypeIdAsync(int entityTypeID);
        
        /// <summary>
        /// Busca ID de evento por código
        /// </summary>
        Task<int> GetEventIdAsync(int eventID);
        
        /// <summary>
        /// Busca ID de status por código
        /// </summary>
        Task<int> GetStatusIdAsync(int statusID);

    }
}