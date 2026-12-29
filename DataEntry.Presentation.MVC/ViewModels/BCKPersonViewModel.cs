using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class BCKPersonViewModel
    {
        public int BCKPersonID { get; set; }
        public int PersonID { get; set; }
        public int ClientID { get; set; }
        [Display(Name = "Tipo")]
        public int BCKPersonnelTypeId { get; set; }
        [Display(Name = "Descrição")]
        public string? Description { get; set; }

        public int BCKId { get; set; }
        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public DateTime? Date_Expiration_BCK_Normal { get; set; }
        public DateTime? Date_Expiration_BCK_Adicional { get; set; }
        public DateTime? Date_Expiration_BCK_Sancoes { get; set; }

        // Dados da Person (preenchidos via relacionamento)

        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        [StringLength(255, ErrorMessage = "O nome deve ter no máximo 255 caracteres.")]
        [Display(Name = "Nome")]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Sobrenome")]
        public string? LastName { get; set; }

        [StringLength(100)]
        [Display(Name = "Nome do Meio")]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "O número do documento é obrigatório.")]
        [Display(Name = "Número do Documento")]
        public string DocumentNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "O tipo de documento é obrigatório.")]
        [Display(Name = "Tipo de Documento")]
        public int? DocumentTypeID { get; set; }

        // Dados do tipo de pessoal (preenchidos via relacionamento)

        [Display(Name = "Tipo de Executivo")]
        public string PersonnelTypeName { get; set; } = string.Empty;

        public string PersonnelTypeCode { get; set; } = string.Empty;

        // Contatos da pessoa (preenchidos via relacionamento)

        public List<PersonContactViewModel> Contacts { get; set; } = new();

        
    }
}
