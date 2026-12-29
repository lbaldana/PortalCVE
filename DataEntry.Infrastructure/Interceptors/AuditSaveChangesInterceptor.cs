using DataEntry.Audit.Domain.Entities;
using DataEntry.Audit.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace DataEntry.Infrastructure.Interceptors
{
    /// <summary>
    /// Interceptor para capturar mudanças do Entity Framework e gerar logs de auditoria
    /// Utiliza EF.Diagnostics para interceptar SaveChanges
    /// </summary>
    public class AuditSaveChangesInterceptor : SaveChangesInterceptor
    {
        private readonly HashSet<AuditableEntity> _auditEnabledEntities = new()
        {
            AuditableEntity.ClientInfo,
            AuditableEntity.User  // Habilita auditoria para usuários
        };

        /// <summary>
        /// Intercepta SaveChanges para capturar mudanças e gerar logs de auditoria
        /// </summary>
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            var context = eventData.Context;
            if (context == null) return result;

            // DEBUG: Log para verificar se o interceptor está sendo chamado
            Console.WriteLine("🔍 AuditSaveChangesInterceptor: Interceptando SaveChanges");

            var auditEntries = new List<AuditEntry>();

            // Captura entidades modificadas
            var modifiedEntries = context.ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || 
                           e.State == EntityState.Modified || 
                           e.State == EntityState.Deleted)
                .ToList();

            Console.WriteLine($"🔍 AuditSaveChangesInterceptor: {modifiedEntries.Count} entidades modificadas");

            // Verifica se há entidades de auditoria sendo processadas para evitar recursão
            var hasAuditEntries = modifiedEntries.Any(e => e.Entity.GetType().Name == "AuditEntry");
            if (hasAuditEntries)
            {
                Console.WriteLine("🔍 AuditSaveChangesInterceptor: Detectadas entidades de auditoria, pulando interceptor para evitar recursão");
                return result;
            }

            foreach (var entry in modifiedEntries)
            {
                var entityName = entry.Entity.GetType().Name;
                Console.WriteLine($"🔍 AuditSaveChangesInterceptor: Processando entidade: {entityName}");
                
                // Verifica se a auditoria está habilitada para esta entidade
                if (!IsAuditEnabled(entityName))
                {
                    Console.WriteLine($"🔍 AuditSaveChangesInterceptor: Auditoria desabilitada para {entityName}");
                    continue;
                }

                Console.WriteLine($"🔍 AuditSaveChangesInterceptor: Auditoria habilitada para {entityName}");
                var auditEntry = CreateAuditEntryAsync(entry);
                if (auditEntry != null)
                {
                    auditEntries.Add(auditEntry);
                    Console.WriteLine($"🔍 AuditSaveChangesInterceptor: AuditEntry criado para {entityName}");
                }
            }

            // Salva os logs de auditoria diretamente no contexto
            if (auditEntries.Any())
            {
                Console.WriteLine($"🔍 AuditSaveChangesInterceptor: Salvando {auditEntries.Count} logs de auditoria");
                context.Set<AuditEntry>().AddRange(auditEntries);
            }
            else
            {
                Console.WriteLine("🔍 AuditSaveChangesInterceptor: Nenhum log de auditoria para salvar");
            }

            // Satisfaz o compilador com uma operação assíncrona
            await Task.CompletedTask;

            return result;
        }

        /// <summary>
        /// Verifica se a auditoria está habilitada para a entidade especificada
        /// </summary>
        private bool IsAuditEnabled(string entityName)
        {
            if (string.IsNullOrEmpty(entityName))
                return false;

            if (AuditableEntityExtensions.TryParseEntityName(entityName, out var entity))
            {
                return _auditEnabledEntities.Contains(entity);
            }

            return false;
        }

        /// <summary>
        /// Cria um log de auditoria baseado na entrada do ChangeTracker
        /// </summary>
        private AuditEntry? CreateAuditEntryAsync(EntityEntry entry)
        {
            var entityName = entry.Entity.GetType().Name;
            var tableName = GetTableName(entry);
            var entityId = GetEntityId(entry);
            var action = GetAction(entry.State);

            var auditEntry = new AuditEntry
            {
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                TableName = tableName,
                Timestamp = DateTime.UtcNow,
                UserId = null, // Será implementado quando tivermos autenticação
                UserName = null // Será implementado quando tivermos autenticação
            };

            // Captura valores antigos e novos baseado no tipo de ação
            switch (entry.State)
            {
                case EntityState.Added:
                    auditEntry.NewValues = JsonSerializer.Serialize(entry.CurrentValues.ToObject());
                    break;

                case EntityState.Modified:
                    auditEntry.OldValues = JsonSerializer.Serialize(entry.OriginalValues.ToObject());
                    auditEntry.NewValues = JsonSerializer.Serialize(entry.CurrentValues.ToObject());
                    auditEntry.ChangedProperties = JsonSerializer.Serialize(GetChangedProperties(entry));
                    break;

                case EntityState.Deleted:
                    auditEntry.OldValues = JsonSerializer.Serialize(entry.OriginalValues.ToObject());
                    break;
            }

            return auditEntry;
        }

        /// <summary>
        /// Obtém o nome da tabela da entidade
        /// </summary>
        private static string GetTableName(EntityEntry entry)
        {
            var entityType = entry.Entity.GetType();
            var tableAttribute = entityType.GetCustomAttributes(typeof(TableAttribute), false)
                .FirstOrDefault() as TableAttribute;

            return tableAttribute?.Name ?? entityType.Name;
        }

        /// <summary>
        /// Obtém o ID da entidade
        /// </summary>
        private static string? GetEntityId(EntityEntry entry)
        {
            var primaryKey = entry.Properties
                .Where(p => p.Metadata.IsPrimaryKey())
                .FirstOrDefault();

            return primaryKey?.CurrentValue?.ToString();
        }

        /// <summary>
        /// Obtém a ação baseada no estado da entidade
        /// </summary>
        private static AuditAction GetAction(EntityState state)
        {
            return state switch
            {
                EntityState.Added => AuditAction.Create,
                EntityState.Modified => AuditAction.Update,
                EntityState.Deleted => AuditAction.Delete,
                _ => AuditAction.Unknown
            };
        }

        /// <summary>
        /// Obtém as propriedades que foram modificadas
        /// </summary>
        private static List<string> GetChangedProperties(EntityEntry entry)
        {
            return entry.Properties
                .Where(p => p.IsModified)
                .Select(p => p.Metadata.Name)
                .ToList();
        }
    }
}