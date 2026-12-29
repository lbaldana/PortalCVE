namespace DataEntry.Client.Application.DTOs
{
    public class BCKBusinessTypeDto
    {
        // ===== CHAVE PRIMÁRIA =====
        public int BCKBusinessTypeId { get; set; }

        // ===== INFORMAÇÕES BÁSICAS =====
        public string Business { get; set; } = string.Empty;
        public int Code { get; set; }

        // ===== AUDITORIA =====
        public DateTime CreatedDate { get; set; }
    }
}
