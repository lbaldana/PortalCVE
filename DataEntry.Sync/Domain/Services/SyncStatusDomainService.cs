using DataEntry.Shared.Common.Services;
using DataEntry.Sync.Domain.Entities;
using DataEntry.Sync.Domain.Interfaces.Repositories;
using DataEntry.Sync.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Sync.Domain.Services;

/// <summary>
/// Implementação do serviço de domínio para SyncStatus
/// </summary>
public class SyncStatusDomainService(
    ISyncStatusRepository syncStatusRepository,
    IUnitOfWork unitOfWork) : GenericDomainService<SyncStatus>(syncStatusRepository, unitOfWork), ISyncStatusDomainService
{
    private readonly ISyncStatusRepository _syncStatusRepository = syncStatusRepository ?? throw new ArgumentNullException(nameof(syncStatusRepository));

    public async Task<SyncStatus> UpdateOrCreateClientStatusAsync(int clientId, string system, int statusTypeId, string? errorMessage = null)
    {
        var existingStatus = await _syncStatusRepository.GetByClientAndSystemAsync(clientId, system);

        if (existingStatus != null)
        {
            // Atualiza status existente
            existingStatus.SyncStatusTypeID = statusTypeId;
            existingStatus.LastSyncDate = DateTime.UtcNow;
            existingStatus.ErrorMessage = errorMessage;
            existingStatus.ModifiedDate = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(errorMessage))
                existingStatus.RetryCount++;

            await _syncStatusRepository.UpdateAsync(existingStatus);
            return existingStatus;
        }
        else
        {
            // Cria novo status
            var newStatus = new SyncStatus
            {
                ClientID = clientId,
                System = system,
                SyncStatusTypeID = statusTypeId,
                LastSyncDate = DateTime.UtcNow,
                ErrorMessage = errorMessage,
                RetryCount = !string.IsNullOrEmpty(errorMessage) ? 1 : 0,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow
            };

            await _syncStatusRepository.AddAsync(newStatus);
            return newStatus;
        }
    }

    public async Task<SyncStatus> UpdateOrCreateOpportunityStatusAsync(int opportunityId, string system, int statusTypeId, string? errorMessage = null)
    {
        var existingStatus = await _syncStatusRepository.GetByOpportunityAndSystemAsync(opportunityId, system);

        if (existingStatus != null)
        {
            // Atualiza status existente
            existingStatus.SyncStatusTypeID = statusTypeId;
            existingStatus.LastSyncDate = DateTime.UtcNow;
            existingStatus.ErrorMessage = errorMessage;
            existingStatus.ModifiedDate = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(errorMessage))
                existingStatus.RetryCount++;

            await _syncStatusRepository.UpdateAsync(existingStatus);
            return existingStatus;
        }
        else
        {
            // Cria novo status
            var newStatus = new SyncStatus
            {
                OpportunityID = opportunityId,
                System = system,
                SyncStatusTypeID = statusTypeId,
                LastSyncDate = DateTime.UtcNow,
                ErrorMessage = errorMessage,
                RetryCount = !string.IsNullOrEmpty(errorMessage) ? 1 : 0,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow
            };

            await _syncStatusRepository.AddAsync(newStatus);
            return newStatus;
        }
    }

    public async Task MarkAsSuccessfulAsync(int clientId, string system)
    {
        // Assumindo que statusTypeId = 2 é "Synced" (bem-sucedido)
        await UpdateOrCreateClientStatusAsync(clientId, system, 2);
    }

    public async Task MarkOpportunityAsSuccessfulAsync(int opportunityId, string system)
    {
        // Assumindo que statusTypeId = 2 é "Synced" (bem-sucedido)
        await UpdateOrCreateOpportunityStatusAsync(opportunityId, system, 2);
    }

    public async Task MarkAsErrorAsync(int clientId, string system, string errorMessage)
    {
        // Assumindo que statusTypeId = 3 é "Error"
        await UpdateOrCreateClientStatusAsync(clientId, system, 3, errorMessage);
    }

    public async Task MarkOpportunityAsErrorAsync(int opportunityId, string system, string errorMessage)
    {
        // Assumindo que statusTypeId = 3 é "Error"
        await UpdateOrCreateOpportunityStatusAsync(opportunityId, system, 3, errorMessage);
    }

    public async Task IncrementRetryCountAsync(int clientId, string system)
    {
        var status = await _syncStatusRepository.GetByClientAndSystemAsync(clientId, system);
        if (status != null)
        {
            status.RetryCount++;
            status.ModifiedDate = DateTime.UtcNow;
            await _syncStatusRepository.UpdateAsync(status);
        }
    }

    public async Task IncrementOpportunityRetryCountAsync(int opportunityId, string system)
    {
        var status = await _syncStatusRepository.GetByOpportunityAndSystemAsync(opportunityId, system);
        if (status != null)
        {
            status.RetryCount++;
            status.ModifiedDate = DateTime.UtcNow;
            await _syncStatusRepository.UpdateAsync(status);
        }
    }

    public async Task<string> GetClientOverallStatusAsync(int clientId)
    {
        var statuses = await _syncStatusRepository.GetByClientAsync(clientId);
        
        if (!statuses.Any())
            return "Unknown";

        // Se algum status tem erro, o status geral é "Error"
        if (statuses.Any(s => s.SyncStatusType.Code == "Error"))
            return "Error";

        // Se algum status está pendente, o status geral é "Pending"
        if (statuses.Any(s => s.SyncStatusType.Code == "Pending"))
            return "Pending";

        // Se todos os status estão sincronizados, o status geral é "Synced"
        if (statuses.All(s => s.SyncStatusType.Code == "Synced"))
            return "Synced";

        return "Partial";
    }

    public async Task<string> GetOpportunityOverallStatusAsync(int opportunityId)
    {
        var statuses = await _syncStatusRepository.GetByOpportunityAsync(opportunityId);
        
        if (!statuses.Any())
            return "Unknown";

        // Se algum status tem erro, o status geral é "Error"
        if (statuses.Any(s => s.SyncStatusType.Code == "Error"))
            return "Error";

        // Se algum status está pendente, o status geral é "Pending"
        if (statuses.Any(s => s.SyncStatusType.Code == "Pending"))
            return "Pending";

        // Se todos os status estão sincronizados, o status geral é "Synced"
        if (statuses.All(s => s.SyncStatusType.Code == "Synced"))
            return "Synced";

        return "Partial";
    }
} 