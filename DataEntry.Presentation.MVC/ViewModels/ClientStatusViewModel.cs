namespace DataEntry.Presentation.MVC.ViewModels
{
    public class ClientStatusViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Code { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }


        // Construtor padrão obrigatório para desserialização
        public ClientStatusViewModel() { }
    }
}
