namespace DataEntry.Client.Domain.ValueObjects
{
    /// <summary>
    /// DTO para usuários ativos usado para cross-context (evita referência ambígua)
    /// </summary>
    public class ActiveUserDto
    {
        /// <summary>
        /// ID do usuário
        /// </summary>
        public int UserID { get; set; }

        /// <summary>
        /// Nome do usuário
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Email do usuário
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Função/cargo do usuário
        /// </summary>
        public string? Function { get; set; }

        /// <summary>
        /// Área do usuário
        /// </summary>
        public string? Area { get; set; }

        /// <summary>
        /// Status ativo do usuário
        /// </summary>
        public bool IsActive { get; set; }
    }
}
