using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class PersonViewModel
    {
        public int PersonID { get; set; }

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

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

    }
}
