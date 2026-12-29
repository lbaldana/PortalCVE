namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para requisição de consulta de clientes
    /// </summary>
    public class ClientSearchRequestDto
    {
        /// <summary>
        /// Identificador SmartNet ou Jupiter para busca
        /// </summary>
        public string? OrgRegNumber { get; set; }

        /// <summary>
        /// Número do documento (CNPJ ou CPF)
        /// </summary>
        public string? TaxID { get; set; }

        /// <summary>   
        /// Razão Social da empresa
        /// </summary>
        public string? CompanyName { get; set; }

        /// <summary>   
        /// Nome da Empresa (Nome Fantasia)
        /// </summary>
        public string? EntityName { get; set; }

        /// <summary>   
        /// Status do Cadastro do Cliente
        /// </summary>
        public int? StatusID { get; set; }

        /// <summary>   
        /// Endereço do Cliente
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Usuário logado fazendo a busca
        /// </summary>
        public int? UserID { get; set; }

    }
}