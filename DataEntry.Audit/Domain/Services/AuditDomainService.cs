using DataEntry.Audit.Domain.Entities;
using DataEntry.Audit.Domain.Enums;
using DataEntry.Audit.Domain.Interfaces.Services;
using DataEntry.Audit.Domain.Interfaces.Repositories;
using DataEntry.Shared.Common.Services;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Audit.Domain.Services
{
    /// <summary>
    /// Implementação do serviço de domínio de auditoria
    /// Responsável por gerenciar logs de auditoria e configurações
    /// </summary>
    public class AuditDomainService(
        IAuditEntryRepository auditRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<AuditEntry>(auditRepository, unitOfWork), IAuditDomainService
    {
        private readonly IAuditEntryRepository _auditRepository = auditRepository ?? throw new ArgumentNullException(nameof(auditRepository));
        private readonly HashSet<AuditableEntity> _auditEnabledEntities = new()
        {
            AuditableEntity.ClientInfo,
            AuditableEntity.User,  // Habilita auditoria para usuários
            AuditableEntity.IntegrationControl  // Habilita auditoria para workflow de aprovação
        };

        /// <summary>
        /// Salva logs de auditoria em lote
        /// </summary>
        public async Task SaveAuditEntriesAsync(IEnumerable<AuditEntry> auditEntries)
        {
            ArgumentNullException.ThrowIfNull(auditEntries);

            var entries = auditEntries.ToList();
            if (entries.Count == 0)
                return;

            Console.WriteLine($"AuditDomainService: Salvando {entries.Count} logs de auditoria");

            // Salva em lote usando o repositório
            await _auditRepository.AddRangeAsync(entries);
            await _unitOfWork.SaveChangesAsync();

            Console.WriteLine($"AuditDomainService: Logs de auditoria salvos com sucesso");
        }

        /// <summary>
        /// Verifica se a auditoria está habilitada para a entidade especificada
        /// </summary>
        public bool IsAuditEnabled(AuditableEntity entity)
        {
            var isEnabled = _auditEnabledEntities.Contains(entity);
            Console.WriteLine($"AuditDomainService: Verificando auditoria para '{entity}' = {isEnabled}");
            return isEnabled;
        }

        /// <summary>
        /// Verifica se a auditoria está habilitada para a entidade especificada (sobrecarga para compatibilidade)
        /// </summary>
        public bool IsAuditEnabled(string entityName)
        {
            if (string.IsNullOrEmpty(entityName))
                return false;

            if (AuditableEntityExtensions.TryParseEntityName(entityName, out var entity))
            {
                return IsAuditEnabled(entity);
            }

            Console.WriteLine($"AuditDomainService: Entidade '{entityName}' não reconhecida como auditável");
            return false;
        }

        /// <summary>
        /// Obtém o ID do usuário atual
        /// </summary>
        public string? GetCurrentUserId()
        {
            // Por enquanto, retorna null
            // Na implementação real, isso viria do contexto de autenticação
            // Ex: HttpContext.User.Identity.Name ou ClaimsPrincipal
            return null;
        }

        /// <summary>
        /// Obtém o nome do usuário atual
        /// </summary>
        public string? GetCurrentUserName()
        {
            // Por enquanto, retorna null
            // Na implementação real, isso viria do contexto de autenticação
            return null;
        }

        /// <summary>
        /// Habilita auditoria para uma entidade específica
        /// </summary>
        public void EnableAuditForEntity(AuditableEntity entity)
        {
            _auditEnabledEntities.Add(entity);
            Console.WriteLine($"AuditDomainService: Auditoria habilitada para '{entity}'");
        }

        /// <summary>
        /// Desabilita auditoria para uma entidade específica
        /// </summary>
        public void DisableAuditForEntity(AuditableEntity entity)
        {
            _auditEnabledEntities.Remove(entity);
            Console.WriteLine($"AuditDomainService: Auditoria desabilitada para '{entity}'");
        }

        /// <summary>
        /// Habilita auditoria para uma entidade específica (sobrecarga para compatibilidade)
        /// </summary>
        public void EnableAuditForEntity(string entityName)
        {
            if (!string.IsNullOrEmpty(entityName) &&
                AuditableEntityExtensions.TryParseEntityName(entityName, out var entity))
            {
                EnableAuditForEntity(entity);
            }
            else
            {
                Console.WriteLine($"AuditDomainService: Entidade '{entityName}' não reconhecida como auditável");
            }
        }

        /// <summary>
        /// Desabilita auditoria para uma entidade específica (sobrecarga para compatibilidade)
        /// </summary>
        public void DisableAuditForEntity(string entityName)
        {
            if (!string.IsNullOrEmpty(entityName) &&
                AuditableEntityExtensions.TryParseEntityName(entityName, out var entity))
            {
                DisableAuditForEntity(entity);
            }
            else
            {
                Console.WriteLine($"AuditDomainService: Entidade '{entityName}' não reconhecida como auditável");
            }
        }

        /// <summary>
        /// Cria entrada de auditoria para request de integração (workflow de aprovação)
        /// </summary>
        public async Task CreateIntegrationRequestAuditAsync(int integrationControlId, string entityName, string eventType, string status, object? proposedData = null, int? userId = null)
        {
            if (!IsAuditEnabled(AuditableEntity.IntegrationControl))
            {
                Console.WriteLine($"AuditDomainService: Auditoria para IntegrationControl está desabilitada");
                return;
            }

            var auditEntry = new AuditEntry
            {
                Action = eventType == AuditAction.Create.ToDescription() ? AuditAction.Create : AuditAction.Update,
                EntityName = AuditableEntity.IntegrationControl.ToEntityName(),
                EntityId = integrationControlId.ToString(),
                NewValues = System.Text.Json.JsonSerializer.Serialize(new
                {
                    EntityName = entityName,
                    EventType = eventType,
                    Status = status,
                    ProposedData = proposedData
                }),
                OldValues = null, // Para requests novos
                UserId = userId,
                UserName = GetCurrentUserName(),
                Timestamp = DateTime.UtcNow,
            };

            await _auditRepository.AddAsync(auditEntry);
            await _unitOfWork.SaveChangesAsync();

            Console.WriteLine($"AuditDomainService: Auditoria de request de integração criada - ID: {integrationControlId}, Entidade: {entityName}, Evento: {eventType}");
        }

        /// <summary>
        /// Atualiza auditoria quando status do workflow muda
        /// </summary>
        public async Task CreateStatusChangeAuditAsync(int integrationControlId, string entityName, string oldStatus, string newStatus, string? reason = null, int? userId = null)
        {
            if (!IsAuditEnabled(AuditableEntity.IntegrationControl))
            {
                return;
            }

            var auditEntry = new AuditEntry
            {
                Action = AuditAction.Update,
                EntityName = AuditableEntity.IntegrationControl.ToEntityName(),
                EntityId = integrationControlId.ToString(),
                OldValues = System.Text.Json.JsonSerializer.Serialize(new { Status = oldStatus }),
                NewValues = System.Text.Json.JsonSerializer.Serialize(new
                {
                    Status = newStatus,
                    Reason = reason,
                    EntityName = entityName
                }),
                UserId = userId,
                UserName = GetCurrentUserName(),
                Timestamp = DateTime.UtcNow,
            };

            await _auditRepository.AddAsync(auditEntry);
            await _unitOfWork.SaveChangesAsync();

            Console.WriteLine($"AuditDomainService: Auditoria de mudança de status criada - ID: {integrationControlId}, {oldStatus} → {newStatus}");
        }

        /// <summary>
        /// Sincroniza auditoria baseada nos registros de IntegrationControl
        /// Usado pelo sistema de relatórios
        /// </summary>
        public async Task SyncAuditFromIntegrationControlAsync(IEnumerable<object> integrationControls)
        {
            if (!IsAuditEnabled(AuditableEntity.IntegrationControl))
            {
                Console.WriteLine($"AuditDomainService: Auditoria para IntegrationControl está desabilitada");
                return;
            }

            var auditEntries = new List<AuditEntry>();
            var processedCount = 0;

            foreach (var control in integrationControls)
            {
                try
                {
                    // TODO: Implementar lógica de sincronização real
                    // 1. Verificar se já existe entrada de auditoria para este IntegrationControl
                    // 2. Se não existir, criar
                    // 3. Se existir mas status mudou, criar nova entrada de update

                    processedCount++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"AuditDomainService: Erro ao processar IntegrationControl durante sincronização.");
#if DEBUG
                    Console.WriteLine($"AuditDomainService: Erro Details: {ex.Message}");
#endif
                }
            }

            if (auditEntries.Any())
            {
                await _auditRepository.AddRangeAsync(auditEntries);
                await _unitOfWork.SaveChangesAsync();
            }

            Console.WriteLine($"AuditDomainService: Sincronização de auditoria concluída - {processedCount} registros processados, {auditEntries.Count} novos logs criados");
        }
    }
}