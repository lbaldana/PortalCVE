namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para contatos da pessoa com informações do tipo de contato
    /// </summary>
    public class PersonContactWithTypeDto
    {
        /// <summary>
        /// Identificador único do contato da pessoa
        /// </summary>
        public int PersonContactID { get; set; }

        /// <summary>
        /// Identificador da pessoa
        /// </summary>
        public int PersonID { get; set; }

        /// <summary>
        /// Identificador do tipo de contato
        /// </summary>
        public int ContactsTypeID { get; set; }

        /// <summary>
        /// Nome do tipo de contato (ex: "Email", "Telefone", "LinkedIn")
        /// </summary>
        public string ContactTypeName { get; set; } = string.Empty;

        /// <summary>
        /// Código do tipo de contato (ex: "EMAIL", "PHONE", "LINKEDIN")
        /// </summary>
        public string ContactTypeCode { get; set; } = string.Empty;

        /// <summary>
        /// Valor do contato (ex: "joao@email.com", "+5511999999999")
        /// </summary>
        public string ContactValue { get; set; } = string.Empty;

        /// <summary>
        /// Descrição adicional do contato (ex: "Contato principal", "WhatsApp pessoal")
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Indica se o contato está ativo
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Data de criação do registro
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Data da última modificação
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}
