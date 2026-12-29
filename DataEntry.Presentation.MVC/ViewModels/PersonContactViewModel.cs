using System;
using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class PersonContactViewModel
    {
        public int PersonContactID { get; set; }

        public int PersonID { get; set; }

        [Display(Name = "Tipo de Contato")]
        public int ContactsTypeID { get; set; }


        [StringLength(150, ErrorMessage = "O valor do contato deve ter no máximo 150 caracteres.")]
        [Display(Name = "Valor do Contato")]
        public string? ContactValue { get; set; }

        [StringLength(250, ErrorMessage = "A descrição deve ter no máximo 250 caracteres.")]
        [Display(Name = "Descrição")]
        public string? Description { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        // Dados do tipo de contato (preenchidos via relacionamento)

        [Display(Name = "Tipo de Contato")]
        public string ContactTypeName { get; set; } = string.Empty;

        public string ContactTypeCode { get; set; } = string.Empty;

        // Indica se o contato veio do backend (somente leitura) ou foi adicionado pelo usuário
        public bool isFromBackend { get; set; } = false;
    }
}
