namespace DataEntry.Presentation.MVC.ViewModels
{
    public class ClientSearchPageViewModel
    {
        public ClientSearchViewModel Search { get; set; } = new ClientSearchViewModel();
        public List<ClientViewModel> Results { get; set; } = new List<ClientViewModel>();
    }
}
