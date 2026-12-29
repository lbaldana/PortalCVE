namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para pessoas responsáveis pelo cliente (LCSP, Partner, Ownership, etc.)
    /// </summary>
    public class ClientResponsiblePersonnelDto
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
        public DateTime CreatedDate
        { get; set; }

        /// <summary>
        /// Data da última modificação
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}
