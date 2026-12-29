using DataEntry.Integration.Domain.Entities;
using DataEntry.Integration.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Shared.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    /// <summary>
    /// Implementação do repository para IntegrationEntityType
    /// </summary>
    public class IntegrationEntityTypeRepository(DataEntryDbContext context, IDataEntryLogger<IntegrationEntityTypeRepository> logger) 
        : GenericRepository<IntegrationEntityType>(context), IIntegrationEntityTypeRepository
    {
        private readonly IDataEntryLogger<IntegrationEntityTypeRepository> _logger = logger;

        public async Task<IntegrationEntityType?> GetByCodeAsync(string code)
        {
            try
            {
                _logger.LogDebug("IntegrationEntityTypeRepository: Buscando por código: {Code}", new { Code = code });
                
                var entityType = await _context.IntegrationEntityTypes
                    .FirstOrDefaultAsync(et => et.Code == code && et.IsActive);
                
                if (entityType != null)
                {
                    _logger.LogDebug("IntegrationEntityTypeRepository: Tipo encontrado - {Name}", new { Name = entityType.Name });
                }
                
                return entityType;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationEntityTypeRepository: Erro ao buscar por código: {Code}", new { Code = code });
                throw;
            }
        }

        public async Task<List<IntegrationEntityType>> GetActiveAsync()
        {
            try
            {
                _logger.LogDebug("IntegrationEntityTypeRepository: Buscando tipos ativos");
                
                var entityTypes = await _context.IntegrationEntityTypes
                    .Where(et => et.IsActive)
                    .OrderBy(et => et.Name)
                    .ToListAsync();
                
                _logger.LogDebug("IntegrationEntityTypeRepository: {Count} tipos ativos encontrados", new { Count = entityTypes.Count });
                return entityTypes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationEntityTypeRepository: Erro ao buscar tipos ativos");
                throw;
            }
        }
    }
}