using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class SystemProfileViewModel
    {
        [Display(Name = "ID do Perfil")]
        public int Id { get; set; }

        [Display(Name = "Nome do Perfil")]
        public string Name { get; set; }

    }
}
