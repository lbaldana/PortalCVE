using DataEntry.Integration.Domain.Entities;
using DataEntry.Integration.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Shared.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    /// <summary>
    /// Implementação do repository para IntegrationControl
    /// </summary>
    public class IntegrationControlRepository(DataEntryDbContext context, IDataEntryLogger<IntegrationControlRepository> logger) 
        : GenericRepository<IntegrationControl>(context), IIntegrationControlRepository
    {
        private readonly IDataEntryLogger<IntegrationControlRepository> _logger = logger;

        public new async Task<IntegrationControl?> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogDebug("IntegrationControlRepository: Buscando controle por ID: {Id}", new { Id = id });
                
                var control = await _context.IntegrationControls
                    .FirstOrDefaultAsync(ic => ic.IntegrationControlID == id);
                
                if (control != null)
                {
                    _logger.LogDebug("IntegrationControlRepository: Controle encontrado - {EntityName}", 
                        new { EntityName = control.EntityName });
                }
                
                return control;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationControlRepository: Erro ao buscar controle por ID: {Id}", new { Id = id });
                throw;
            }
        }

        public async Task<IntegrationControl?> GetByIdWithIncludesAsync(int id)
        {
            try
            {
                _logger.LogDebug("IntegrationControlRepository: Buscando controle com includes por ID: {Id}", new { Id = id });
                
                var control = await _context.IntegrationControls
                    .Include(ic => ic.EntityType)
                    .Include(ic => ic.IntegrationType)
                    .Include(ic => ic.IntegrationEvent)
                    .Include(ic => ic.SendStatus)
                    .Include(ic => ic.ReturnStatus)
                    .FirstOrDefaultAsync(ic => ic.IntegrationControlID == id);
                
                return control;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationControlRepository: Erro ao buscar controle com includes: {Id}", new { Id = id });
                throw;
            }
        }

        public async Task<List<IntegrationControl>> GetByEntityAsync(int entityTypeId, int sourceEntityId)
        {
            try
            {
                _logger.LogDebug("IntegrationControlRepository: Buscando controles por entidade: {EntityTypeId}, {SourceEntityId}", 
                    new { EntityTypeId = entityTypeId, SourceEntityId = sourceEntityId });
                
                var controls = await _context.IntegrationControls
                    .Include(ic => ic.SendStatus)
                    .Include(ic => ic.ReturnStatus)
                    .Include(ic => ic.IntegrationEvent)
                    .Where(ic => ic.EntityTypeID == entityTypeId && ic.SourceEntityID == sourceEntityId)
                    .OrderByDescending(ic => ic.CreatedDate)
                    .ToListAsync();
                
                _logger.LogDebug("IntegrationControlRepository: {Count} controles encontrados", new { Count = controls.Count });
                return controls;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationControlRepository: Erro ao buscar controles por entidade");
                throw;
            }
        }

        public async Task<List<IntegrationControl>> GetPendingApprovalsAsync()
        {
            try
            {
                _logger.LogDebug("IntegrationControlRepository: Buscando aprovações pendentes");
                
                var controls = await _context.IntegrationControls
                    .Include(ic => ic.EntityType)
                    .Include(ic => ic.IntegrationEvent)
                    .Include(ic => ic.SendStatus)
                    .Where(ic => ic.SendStatus != null && 
                                (ic.SendStatus.Code == "PENDING" || ic.SendStatus.Code == "UNDER_REVIEW"))
                    .OrderBy(ic => ic.CreatedDate)
                    .ToListAsync();
                
                _logger.LogDebug("IntegrationControlRepository: {Count} aprovações pendentes encontradas", new { Count = controls.Count });
                return controls;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationControlRepository: Erro ao buscar aprovações pendentes");
                throw;
            }
        }

        public async Task<List<IntegrationControl>> GetByUserRequestsAsync(int userId)
        {
            try
            {
                _logger.LogDebug("IntegrationControlRepository: Buscando requests do usuário: {UserId}", new { UserId = userId });
                
                // Busca nos dados JSON onde o usuário está como RequestedBy
                var controls = await _context.IntegrationControls
                    .Include(ic => ic.EntityType)
                    .Include(ic => ic.IntegrationEvent)
                    .Include(ic => ic.SendStatus)
                    .Include(ic => ic.ReturnStatus)
                    .Where(ic => ic.Data != null && ic.Data.Contains($"\"RequestedBy\":{userId}"))
                    .OrderByDescending(ic => ic.CreatedDate)
                    .ToListAsync();
                
                _logger.LogDebug("IntegrationControlRepository: {Count} requests encontrados para usuário", new { Count = controls.Count });
                return controls;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationControlRepository: Erro ao buscar requests do usuário: {UserId}", new { UserId = userId });
                throw;
            }
        }

        public async Task<int> GetNextSequenceAsync(int entityTypeId, int sourceEntityId)
        {
            try
            {
                var maxSequence = await _context.IntegrationControls
                    .Where(ic => ic.EntityTypeID == entityTypeId && ic.SourceEntityID == sourceEntityId)
                    .MaxAsync(ic => (int?)ic.IntegrationSequence) ?? 0;
                
                var nextSequence = maxSequence + 1;
                _logger.LogDebug("IntegrationControlRepository: Próxima sequência: {Sequence}", new { Sequence = nextSequence });
                
                return nextSequence;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationControlRepository: Erro ao buscar próxima sequência");
                throw;
            }
        }

        public async Task<List<IntegrationControl>> GetByStatusAsync(int statusId)
        {
            try
            {
                var controls = await _context.IntegrationControls
                    .Include(ic => ic.EntityType)
                    .Include(ic => ic.IntegrationEvent)
                    .Where(ic => ic.SendStatusID == statusId || ic.ReturnStatusID == statusId)
                    .OrderByDescending(ic => ic.ModifiedDate)
                    .ToListAsync();
                
                return controls;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationControlRepository: Erro ao buscar por status: {StatusId}", new { StatusId = statusId });
                throw;
            }
        }

        public async Task<List<IntegrationControl>> GetByEventTypeAsync(int eventTypeId)
        {
            try
            {
                var controls = await _context.IntegrationControls
                    .Include(ic => ic.EntityType)
                    .Include(ic => ic.SendStatus)
                    .Where(ic => ic.IntegrationEventID == eventTypeId)
                    .OrderByDescending(ic => ic.CreatedDate)
                    .ToListAsync();
                
                return controls;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationControlRepository: Erro ao buscar por tipo de evento: {EventTypeId}", new { EventTypeId = eventTypeId });
                throw;
            }
        }

        public async Task UpdateSendStatusAsync(int integrationControlId, int statusId, string? message = null)
        {
            try
            {
                _logger.LogDebug("IntegrationControlRepository: Atualizando status de envio: {Id} -> {StatusId}", 
                    new { Id = integrationControlId, StatusId = statusId });
                
                var control = await GetByIdAsync(integrationControlId);
                if (control != null)
                {
                    control.SendStatusID = statusId;
                    control.SendStatusDate = DateTime.UtcNow;
                    control.SendStatusMessage = message;
                    control.ModifiedDate = DateTime.UtcNow;
                    
                    await base.UpdateAsync(control);
                    _logger.LogDebug("IntegrationControlRepository: Status de envio atualizado com sucesso");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationControlRepository: Erro ao atualizar status de envio");
                throw;
            }
        }

        public async Task UpdateReturnStatusAsync(int integrationControlId, int statusId, string? message = null)
        {
            try
            {
                _logger.LogDebug("IntegrationControlRepository: Atualizando status de retorno: {Id} -> {StatusId}", 
                    new { Id = integrationControlId, StatusId = statusId });
                
                var control = await GetByIdAsync(integrationControlId);
                if (control != null)
                {
                    control.ReturnStatusID = statusId;
                    control.ReturnStatusDate = DateTime.UtcNow;
                    control.ReturnStatusMessage = message;
                    control.ModifiedDate = DateTime.UtcNow;
                    
                    await base.UpdateAsync(control);
                    _logger.LogDebug("IntegrationControlRepository: Status de retorno atualizado com sucesso");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IntegrationControlRepository: Erro ao atualizar status de retorno");
                throw;
            }
        }

        public async Task<IntegrationControl> CreateWithGMDMIDAsync(IntegrationControl integrationControl, string? gMDM_ID)
        {
            //se tiver gmdm id
            //e nao tiver nenhum integration control
            //entao gravar com 8
            if (string.IsNullOrEmpty(gMDM_ID) == false)
            {
                bool exists = _context.IntegrationControls.Any(ic => ic.SourceEntityID == integrationControl.SourceEntityID);
                if (exists == false)
                {
                    integrationControl.IntegrationTypeID = 8;
                }

            }
            return await AddAsync(integrationControl);
            
        }
    }
}