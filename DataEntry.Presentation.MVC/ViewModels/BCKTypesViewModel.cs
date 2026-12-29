namespace DataEntry.Presentation.MVC.ViewModels
{
    public class BCKTypesViewModel
    {
        public int BCKTypeId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
