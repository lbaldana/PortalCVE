using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class BackgroundCheckExpirationViewModel 
    {
        public string NormalExpirationDate { get; set; }
        public string AdditionalExpirationDate { get; set; }
        public string SanctionExpirationDate { get; set; }
    }
}
