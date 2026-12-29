using System.ComponentModel.DataAnnotations;

namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para contatos do pessoal responsável pelo cliente
    /// </summary>
    public class ClientResponsiblePersonnelContactsDto
    {
        /// <summary>
        /// ID único do contato do pessoal responsável
        /// </summary>
        public int ClientResponsiblePersonnelContactID { get; set; }

        /// <summary>
        /// ID da pessoa responsável
        /// </summary>
        [Required(ErrorMessage = "ID da pessoa responsável é obrigatório")]
        public int ClientResponsiblePersonnelID { get; set; }

        /// <summary>
        /// ID do tipo de contato
        /// </summary>
        [Required(ErrorMessage = "Tipo de contato é obrigatório")]
        public int ContactsTypeID { get; set; }

        /// <summary>
        /// Nome do tipo de contato (para exibição)
        /// </summary>
        public string? ContactsTypeName { get; set; }

        /// <summary>
        /// Código do tipo de contato
        /// </summary>
        public string? ContactsTypeCode { get; set; }

        /// <summary>
        /// Valor do contato (email, telefone, etc.)
        /// </summary>
        [Required(ErrorMessage = "Valor do contato é obrigatório")]
        [StringLength(255, ErrorMessage = "Valor do contato deve ter no máximo 255 caracteres")]
        public string ContactValue { get; set; } = string.Empty;

        /// <summary>
        /// Descrição adicional do contato
        /// </summary>
        [StringLength(500, ErrorMessage = "Descrição deve ter no máximo 500 caracteres")]
        public string? Description { get; set; }

        /// <summary>
        /// Indica se o contato está ativo
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Data de criação do contato
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Data da última modificação do contato
        /// </summary>
        public DateTime ModifiedDate { get; set; }

        /// <summary>
        /// ID do usuário que criou o contato
        /// </summary>
        public int CreatedByUserID { get; set; }

        /// <summary>
        /// ID do usuário que fez a última modificação
        /// </summary>
        public int ChangedByUserID { get; set; }

        /// <summary>
        /// Nome do usuário que criou o contato
        /// </summary>
        public string? CreatedByUserName { get; set; }

        /// <summary>
        /// Nome do usuário que fez a última modificação
        /// </summary>
        public string? ChangedByUserName { get; set; }
    }
}
