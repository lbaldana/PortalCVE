namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para opções de dropdown de localização
    /// </summary>
    public class LocalizationOptionDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? IsoCode { get; set; }
    }
}
