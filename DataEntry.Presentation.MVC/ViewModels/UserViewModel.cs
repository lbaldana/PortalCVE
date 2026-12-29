namespace DataEntry.Presentation.MVC.ViewModels
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class UserViewModel
    {
        [Display(Name = "ID do Usuário")]
        public int UserID { get; set; }

        [Display(Name = "ID Smartnet")]
        public string? UserSmartnetId { get; set; }

        [Display(Name = "ID Jupiter")]
        public string? UserJupiterId { get; set; }

        [Display(Name = "GUID do Usuário")]
        public string? UserGuid { get; set; }

        [Display(Name = "Código Global do Funcionário")]
        public string? GlobalEmployeeCode { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório")]
        [StringLength(255, ErrorMessage = "O e-mail deve ter no máximo 255 caracteres")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O nome é obrigatório")]
        [StringLength(200, ErrorMessage = "O nome deve ter no máximo 200 caracteres")]
        [Display(Name = "Nome")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "ID da Área")]
        public int? AreaID { get; set; }

        [Display(Name = "Função")]
        [StringLength(100, ErrorMessage = "A função deve ter no máximo 100 caracteres")]
        public string? Function { get; set; }

        [Display(Name = "Criado em")]
        public DateTime CreatedAt { get; set; }

        [Display(Name = "Último Login")]
        public DateTime? LastLoginAt { get; set; }

        [Display(Name = "Ativo")]
        public bool IsActive { get; set; }

        // Propriedade de exibição adicional
        [Display(Name = "Área")]
        public string? AreaName { get; set; }
    }

}
