namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para resposta de clientes responsáveis
    /// </summary>
    public class ResponsibleClientsResponseDto
    {
        /// <summary>
        /// Lista de clientes responsáveis
        /// </summary>
        public List<ClientInfoDto> Clients { get; set; } = new List<ClientInfoDto>();

        /// <summary>
        /// Total de clientes encontrados
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Mensagem de resposta
        /// </summary>
        public string Message { get; set; } = string.Empty;

        public required CurrentUserDto CurrentUser { get; set; }
    }
}
