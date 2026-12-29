namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para criar/atualizar pessoas responsáveis pelo cliente
    /// </summary>
    public class CreateClientResponsiblePersonnelDto
    {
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
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// ID do usuário que criou/alterou o registro
        /// </summary>
        public int ChangedByUserID { get; set; }
    }
}
