namespace DataEntry.Sync.Domain.Enums;

/// <summary>
/// Tipos de eventos de sincronização
/// </summary>
public enum SyncEventType
{
    /// <summary>
    /// Sincronização iniciada
    /// </summary>
    SyncStarted = 1,
    
    /// <summary>
    /// Sincronização concluída com sucesso
    /// </summary>
    SyncCompleted = 2,
    
    /// <summary>
    /// Erro durante sincronização
    /// </summary>
    SyncError = 3,
    
    /// <summary>
    /// Tentativa de retry
    /// </summary>
    SyncRetry = 4,
    
    /// <summary>
    /// Sincronização cancelada
    /// </summary>
    SyncCancelled = 5,
    
    /// <summary>
    /// Validação de campos
    /// </summary>
    FieldValidation = 6,
    
    /// <summary>
    /// Atualização de status
    /// </summary>
    StatusUpdate = 7
} 