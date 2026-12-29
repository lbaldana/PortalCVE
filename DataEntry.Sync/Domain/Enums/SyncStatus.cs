namespace DataEntry.Sync.Domain.Enums
{
    /// <summary>
    /// Status de sincronização
    /// </summary>
    public enum SyncStatus
    {
        /// <summary>
        /// Pendente - Aguardando processamento
        /// </summary>
        Pending = 1,
        
        /// <summary>
        /// Processando - Sincronização em andamento
        /// </summary>
        Processing = 2,
        
        /// <summary>
        /// Sincronizado - Concluído com sucesso
        /// </summary>
        Synced = 3,
        
        /// <summary>
        /// Erro - Falha na sincronização
        /// </summary>
        Error = 4,
        
        /// <summary>
        /// Cancelado - Sincronização cancelada
        /// </summary>
        Cancelled = 5,
        
        /// <summary>
        /// Tentativa - Nova tentativa de sincronização
        /// </summary>
        Retry = 6
    }
} 