using System.Collections.Generic;

namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO de resposta para validação de documento
    /// </summary>
    public class DocumentValidationResponseDto
    {
        /// <summary>
        /// TaxID limpo (sem máscara)
        /// </summary>
        public string TaxId { get; set; } = string.Empty;

        /// <summary>
        /// Indica se o documento já existe no banco
        /// </summary>
        public bool Exists { get; set; }

        /// <summary>
        /// Mensagem descritiva do resultado
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Lista de clientes encontrados (se existir)
        /// </summary>
        public List<ClientInfoDto> FoundClients { get; set; } = new List<ClientInfoDto>();
    }
}
