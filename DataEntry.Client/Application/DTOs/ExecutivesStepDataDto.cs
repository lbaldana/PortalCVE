using System.ComponentModel.DataAnnotations;

namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para dados de executivos do step de executivos
    /// </summary>
    public class ExecutivesStepDataDto
    {
        /// <summary>
        /// ID do BCKPerson (apenas para retorno)
        /// </summary>
        public int? BCKPersonID { get; set; }

        /// <summary>
        /// ID da pessoa
        /// </summary>
        public int PersonID { get; set; }

        /// <summary>
        /// ID do cliente
        /// </summary>
        public int ClientID { get; set; }

        /// <summary>
        /// ID do tipo de pessoal BCK
        /// </summary>
        public int BCKPersonnelTypeId { get; set; }

        /// <summary>
        /// Descrição do executivo
        /// </summary>
        [StringLength(500, ErrorMessage = "Descrição deve ter no máximo 500 caracteres")]
        public string? Description { get; set; }

        /// <summary>
        /// ID do BCK
        /// </summary>
        public int BCKId { get; set; }

        /// <summary>
        /// Nome do executivo
        /// </summary>
        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(255, ErrorMessage = "Nome deve ter no máximo 255 caracteres")]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Sobrenome do executivo
        /// </summary>
        [StringLength(100, ErrorMessage = "Sobrenome deve ter no máximo 100 caracteres")]
        public string? LastName { get; set; }

        /// <summary>
        /// Nome do meio do executivo
        /// </summary>
        [StringLength(100, ErrorMessage = "Nome do meio deve ter no máximo 100 caracteres")]
        public string? MiddleName { get; set; }

        /// <summary>
        /// Número do documento
        /// </summary>
        [Required(ErrorMessage = "Número do documento é obrigatório")]
        [StringLength(20, ErrorMessage = "Número do documento deve ter no máximo 20 caracteres")]
        public string DocumentNumber { get; set; } = string.Empty;

        /// <summary>
        /// ID do tipo de documento
        /// </summary>
        public int? DocumentTypeID { get; set; }

        /// <summary>
        /// Nome do tipo de pessoal (apenas para retorno)
        /// </summary>
        public string? PersonnelTypeName { get; set; }

        /// <summary>
        /// Código do tipo de pessoal (apenas para retorno)
        /// </summary>
        public string? PersonnelTypeCode { get; set; }

        /// <summary>
        /// Indica se o executivo está ativo
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Data de criação (apenas para retorno)
        /// </summary>
        public DateTime? CreatedDate { get; set; }

        /// <summary>
        /// Data de modificação (apenas para retorno)
        /// </summary>
        public DateTime? ModifiedDate { get; set; }

        /// <summary>
        /// Data de Expiração do BCK Normal
        /// </summary>
        public DateTime? Date_Expiration_BCK_Normal { get; set; }

        /// <summary>
        /// Data de Expiração do BCK Adicional
        /// </summary>
        public DateTime? Date_Expiration_BCK_Adicional { get; set; }

        /// <summary>
        /// Data de Expiração do BCK Sanção
        /// </summary>
        public DateTime? Date_Expiration_BCK_Sancoes { get; set; }

        /// <summary>
        /// Lista de contatos do executivo
        /// </summary>
        public List<PersonContactDto> Contacts { get; set; } = new();
    }
}
