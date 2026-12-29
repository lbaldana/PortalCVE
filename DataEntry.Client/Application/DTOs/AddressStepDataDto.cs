using System.ComponentModel.DataAnnotations;

namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para dados de endereço do step de endereço
    /// </summary>
    public class AddressStepDataDto
    {
        /// <summary>
        /// ID do endereço (apenas para retorno)
        /// </summary>
        public int? AddressID { get; set; }

        /// <summary>
        /// Endereço (logradouro)
        /// </summary>
        [Required(ErrorMessage = "Endereço é obrigatório")]
        [StringLength(200, ErrorMessage = "Endereço deve ter no máximo 200 caracteres")]
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Número do endereço
        /// </summary>
        [StringLength(20, ErrorMessage = "Número deve ter no máximo 20 caracteres")]
        public string? Number { get; set; }

        /// <summary>
        /// Complemento do endereço
        /// </summary>
        [StringLength(100, ErrorMessage = "Complemento deve ter no máximo 100 caracteres")]
        public string? Complement { get; set; }

        /// <summary>
        /// Bairro
        /// </summary>
        [StringLength(100, ErrorMessage = "Bairro deve ter no máximo 100 caracteres")]
        public string? Neighborhood { get; set; }

        /// <summary>
        /// Cidade
        /// </summary>
        [Required(ErrorMessage = "Cidade é obrigatória")]
        [StringLength(100, ErrorMessage = "Cidade deve ter no máximo 100 caracteres")]
        public string City { get; set; } = string.Empty;

        /// <summary>
        /// Estado/UF
        /// </summary>
        [Required(ErrorMessage = "Estado é obrigatório")]
        [StringLength(2, ErrorMessage = "Estado deve ter exatamente 2 caracteres")]
        public string State { get; set; } = string.Empty;

        /// <summary>
        /// CEP do endereço
        /// </summary>
        [Required(ErrorMessage = "CEP é obrigatório")]
        [StringLength(9, ErrorMessage = "CEP deve ter no máximo 9 caracteres")]
        public string PostalCode { get; set; } = string.Empty;

        /// <summary>
        /// ID do país
        /// </summary>
        public int CountryId { get; set; } = 1; // Brasil por padrão

        /// <summary>
        /// Nome do país (apenas para retorno)
        /// </summary>
        public string? CountryName { get; set; }

        /// <summary>
        /// Indica se é o endereço principal
        /// </summary>
        public bool IsPrimary { get; set; } = true;

        /// <summary>
        /// Indica se o endereço está ativo
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
