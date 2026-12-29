namespace DataEntry.Presentation.MVC.ViewModels
{
    public class PrivateClientCategoryViewModel
    {
        /// <summary>
        /// Identificador único da categoria de cliente privado
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nome da categoria de cliente privado
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Descrição da categoria de cliente privado
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Código da categoria de cliente privado
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// Indica se a categoria está ativa
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Data de criação do registro
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Data da última modificação
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}
