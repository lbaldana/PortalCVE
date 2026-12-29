namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para dados de endereço de cliente
    /// </summary>
    public class ClientAddressDto
    {
        /// <summary>
        /// Endereço (logradouro)
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Cidade
        /// </summary>
        public string? City { get; set; }

        /// <summary>
        /// Estado/UF
        /// </summary>
        public string? State { get; set; }

        /// <summary>
        /// CEP do endereço
        /// </summary>
        public string? PostalCode { get; set; }

        /// <summary>
        /// ID do país
        /// </summary>
        public int? CountryId { get; set; }
    }
}
