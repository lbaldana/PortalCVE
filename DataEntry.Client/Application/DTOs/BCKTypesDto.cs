namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para tipos de BCK (Business Continuity & Key Personnel)
    /// </summary>
    public class BCKTypesDto
    {
        // ===== CHAVE PRIMÁRIA =====
        public int BCKTypeId { get; set; }
        
        // ===== INFORMAÇÕES BÁSICAS =====
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        // ===== STATUS =====
        public bool IsActive { get; set; }
        
        // ===== AUDITORIA =====
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
