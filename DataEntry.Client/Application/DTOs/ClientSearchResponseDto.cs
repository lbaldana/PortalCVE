namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para resposta da consulta de clientes
    /// </summary>
    public class ClientSearchResponseDto
    {
        /// <summary>
        /// Lista de clientes encontrados
        /// </summary>
        public List<ClientInfoDto> Clients { get; set; } = new();

        /// <summary>
        /// Total de clientes encontrados
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Mensagem informativa sobre o resultado
        /// </summary>
        public string Message { get; set; } = string.Empty;
    }
}