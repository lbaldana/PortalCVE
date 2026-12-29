using System.ComponentModel.DataAnnotations;

namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para dados de contatos do step de contatos
    /// </summary>
    public class ContactsStepDataDto
    {
        /// <summary>
        /// ID do contato (apenas para retorno)
        /// </summary>
        public int? ClientContactID { get; set; }

        /// <summary>
        /// ID do cliente
        /// </summary>
        public int ClientID { get; set; }

        /// <summary>
        /// ID do tipo de contato
        /// </summary>
        public int ContactsTypeID { get; set; }

        /// <summary>
        /// Valor do contato (email, telefone, etc.)
        /// </summary>
        [Required(ErrorMessage = "Valor do contato é obrigatório")]
        [StringLength(200, ErrorMessage = "Valor do contato deve ter no máximo 200 caracteres")]
        public string ContactValue { get; set; } = string.Empty;


        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }

        /// <summary>
        /// Descrição do contato
        /// </summary>
        [StringLength(500, ErrorMessage = "Descrição deve ter no máximo 500 caracteres")]
        public string? Description { get; set; }

        /// <summary>
        /// Indica se é o contato principal
        /// </summary>
        public bool IsPrimary { get; set; } = false;

        /// <summary>
        /// Indica se o contato está ativo
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Nome do tipo de contato (apenas para retorno)
        /// </summary>
        public string? ContactTypeName { get; set; }

        /// <summary>
        /// Código do tipo de contato (apenas para retorno)
        /// </summary>
        public string? ContactTypeCode { get; set; }

        /// <summary>
        /// Data de criação (apenas para retorno)
        /// </summary>
        public DateTime? CreatedDate { get; set; }

        /// <summary>
        /// Data de modificação (apenas para retorno)
        /// </summary>
        public DateTime? ModifiedDate { get; set; }
    }
}
