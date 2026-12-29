namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para dados básicos de uma pessoa
    /// </summary>
    public class PersonDto
    {
        /// <summary>
        /// Identificador único da pessoa
        /// </summary>
        public int PersonID { get; set; }

        /// <summary>
        /// Primeiro nome da pessoa
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Nome do meio da pessoa
        /// </summary>
        public string? MiddleName { get; set; }

        /// <summary>
        /// Sobrenome da pessoa
        /// </summary>
        public string? LastName { get; set; }

        /// <summary>
        /// Número do documento de identificação
        /// </summary>
        public string DocumentNumber { get; set; } = string.Empty;

        /// <summary>
        /// Tipo do documento de identificação
        /// </summary>
        public int? DocumentTypeID { get; set; }

        /// <summary>
        /// Indica se a pessoa está ativa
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

        /// <summary>
        /// Nome completo da pessoa (calculado)
        /// </summary>
        public string FullName => $"{FirstName} {MiddleName} {LastName}".Trim();

        /// <summary>
        /// Lista de contatos da pessoa
        /// </summary>
        public List<PersonContactDto> Contacts { get; set; } = new();
    }
}
