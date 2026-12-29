using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Sync.Domain.Entities;

/// <summary>
/// Status atual de sincronização por entidade e sistema
/// </summary>
public class SyncStatus
{
    [Key]
    public int SyncStatusID { get; set; }

    // ===== IDENTIFICAÇÃO DA ENTIDADE =====
    // Campos nullable - FK para Client ou Opportunity
    public int? ClientID { get; set; }
    public int? OpportunityID { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string System { get; set; } = string.Empty;

    // ===== STATUS ATUAL =====
    public int SyncStatusTypeID { get; set; }
    
    public DateTime? LastSyncDate { get; set; }
    
    [MaxLength(1000)]
    public string? ErrorMessage { get; set; }
    
    public int RetryCount { get; set; } = 0;

    // ===== AUDITORIA =====
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;

    // ===== NAVIGATION PROPERTIES =====
    [ForeignKey(nameof(SyncStatusTypeID))]
    public virtual SyncStatusTypes SyncStatusType { get; set; } = null!;
} 