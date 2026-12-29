using DataEntry.Integration.Domain.Entities;
using DataEntry.Integration.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Shared.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    /// <summary>
    /// Implementação do repository para IntegrationEvent
    /// </summary>
    public class IntegrationEventRepository(DataEntryDbContext context, IDataEntryLogger<IntegrationEventRepository> logger) 
        : GenericRepository<IntegrationEvent>(context), IIntegrationEventRepository
    {
        private readonly IDataEntryLogger<IntegrationEventRepository> _logger = logger;

        public async Task<IntegrationEvent?> GetByCodeAsync(string code)
        {
            try
            {
                _logger.LogDebug("IntegrationEventRepository: Buscando evento por código: {Code}", new { Code = code });
                
                var integrationEvent = await _context.IntegrationEvents
                    .FirstOrDefaultAsync(ie => ie.Code == code && ie.IsActive);
                
                if (integrationEvent != null)
                {
                    _logger.LogDebug("IntegrationEventRepository: Evento encontrado - {Name}", new { Name = integrationEvent.Name });
                }
                
                return integrationEvent;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationEventRepository: Erro ao buscar evento por código: {Code}", new { Code = code });
                throw;
            }
        }

        public async Task<List<IntegrationEvent>> GetActiveAsync()
        {
            try
            {
                _logger.LogDebug("IntegrationEventRepository: Buscando eventos ativos");
                
                var events = await _context.IntegrationEvents
                    .Where(ie => ie.IsActive)
                    .OrderBy(ie => ie.Name)
                    .ToListAsync();
                
                _logger.LogDebug("IntegrationEventRepository: {Count} eventos ativos encontrados", new { Count = events.Count });
                return events;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationEventRepository: Erro ao buscar eventos ativos");
                throw;
            }
        }
    }
}