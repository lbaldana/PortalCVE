using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Sync.Domain.Entities;

/// <summary>
/// Histórico de sincronização para auditoria e tracking
/// </summary>
public class SyncHistory
{
    [Key]
    public int SyncHistoryID { get; set; }

    // ===== IDENTIFICAÇÃO DA ENTIDADE =====
    // Campos nullable - FK para Client ou Opportunity
    public int? ClientID { get; set; }
    public int? OpportunityID { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string System { get; set; } = string.Empty;

    // ===== STATUS DO EVENTO =====
    public int SyncStatusTypeID { get; set; }
    
    public DateTime SyncDate { get; set; } = DateTime.UtcNow;
    
    [MaxLength(1000)]
    public string? ErrorMessage { get; set; }
    
    public int RetryCount { get; set; } = 0;

    // ===== DETALHES DO EVENTO =====
    [Required]
    [MaxLength(50)]
    public string EventType { get; set; } = string.Empty; // "Sync", "Error", "Retry", etc.
    
    [MaxLength(2000)]
    public string? Details { get; set; }

    // ===== AUDITORIA =====
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    // ===== NAVIGATION PROPERTIES =====
    [ForeignKey(nameof(SyncStatusTypeID))]
    public virtual SyncStatusTypes SyncStatusType { get; set; } = null!;
} 