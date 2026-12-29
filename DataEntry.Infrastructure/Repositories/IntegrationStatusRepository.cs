using DataEntry.Integration.Domain.Entities;
using DataEntry.Integration.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Shared.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    /// <summary>
    /// Implementação do repository para IntegrationStatus
    /// </summary>
    public class IntegrationStatusRepository(DataEntryDbContext context, IDataEntryLogger<IntegrationStatusRepository> logger) 
        : GenericRepository<IntegrationStatus>(context), IIntegrationStatusRepository
    {
        private readonly IDataEntryLogger<IntegrationStatusRepository> _logger = logger;

        public async Task<IntegrationStatus?> GetByCodeAsync(string code)
        {
            try
            {
                _logger.LogDebug("IntegrationStatusRepository: Buscando status por código: {Code}", new { Code = code });
                
                var status = await _context.IntegrationStatuses
                    .FirstOrDefaultAsync(s => s.Code == code && s.IsActive);
                
                if (status != null)
                {
                    _logger.LogDebug("IntegrationStatusRepository: Status encontrado - {Name}", new { Name = status.Name });
                }
                
                return status;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationStatusRepository: Erro ao buscar status por código: {Code}", new { Code = code });
                throw;
            }
        }

        public async Task<List<IntegrationStatus>> GetActiveAsync()
        {
            try
            {
                _logger.LogDebug("IntegrationStatusRepository: Buscando status ativos");
                
                var statuses = await _context.IntegrationStatuses
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                
                _logger.LogDebug("IntegrationStatusRepository: {Count} status ativos encontrados", new { Count = statuses.Count });
                return statuses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationStatusRepository: Erro ao buscar status ativos");
                throw;
            }
        }

        public async Task<List<IntegrationStatus>> GetSuccessStatusAsync()
        {
            try
            {
                _logger.LogDebug("IntegrationStatusRepository: Buscando status de sucesso");
                
                var successStatuses = await _context.IntegrationStatuses
                    .Where(s => s.IsSuccess && s.IsActive)
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                
                _logger.LogDebug("IntegrationStatusRepository: {Count} status de sucesso encontrados", new { Count = successStatuses.Count });
                return successStatuses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationStatusRepository: Erro ao buscar status de sucesso");
                throw;
            }
        }
    }
}