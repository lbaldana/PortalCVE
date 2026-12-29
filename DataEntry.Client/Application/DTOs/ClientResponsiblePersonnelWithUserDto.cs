namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO expandido para pessoas responsáveis pelo cliente incluindo informações do usuário
    /// </summary>
    public class ClientResponsiblePersonnelWithUserDto
    {
        /// <summary>
        /// ID único do pessoal responsável
        /// </summary>
        public int ClientResponsiblePersonnelID { get; set; }

        /// <summary>
        /// ID do cliente
        /// </summary>
        public int ClientID { get; set; }

        /// <summary>
        /// ID do usuário responsável
        /// </summary>
        public int UserID { get; set; }

        /// <summary>
        /// ID do tipo de responsabilidade
        /// </summary>
        public int ResponsibilityTypeID { get; set; }

        /// <summary>
        /// Nome do tipo de responsabilidade
        /// </summary>
        public string ResponsibilityTypeName { get; set; } = string.Empty;

        /// <summary>
        /// Código do tipo de responsabilidade
        /// </summary>
        public string ResponsibilityTypeCode { get; set; } = string.Empty;

        /// <summary>
        /// Status ativo/inativo
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// ID do usuário que Criou/Alterou o registro
        /// </summary>
        public int ChangedByUserID { get; set; }

        /// <summary>
        /// Data de criação
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Data da última modificação
        /// </summary>
        public DateTime ModifiedDate { get; set; }

        // ===== INFORMAÇÕES DO USUÁRIO =====

        /// <summary>
        /// Nome do usuário responsável
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Email do usuário responsável
        /// </summary>
        public string UserEmail { get; set; } = string.Empty;

        /// <summary>
        /// Função/cargo do usuário responsável
        /// </summary>
        public string? UserFunction { get; set; }

        /// <summary>
        /// Área do usuário responsável
        /// </summary>
        public string? UserArea { get; set; }

        /// <summary>
        /// Status ativo do usuário
        /// </summary>
        public bool UserIsActive { get; set; }
    }
}
