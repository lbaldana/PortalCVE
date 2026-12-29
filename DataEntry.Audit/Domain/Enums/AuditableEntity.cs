namespace DataEntry.Audit.Domain.Enums
{
    /// <summary>
    /// Enum que define quais entidades podem ser auditadas
    /// Garante type-safety ao configurar auditoria
    /// </summary>
    public enum AuditableEntity
    {
        /// <summary>
        /// Entidade ClientInfo - informações de clientes
        /// </summary>
        ClientInfo = 1,

        /// <summary>
        /// Entidade User - usuários do sistema
        /// </summary>
        User = 2,

        /// <summary>
        /// Entidade Category - categorias
        /// </summary>
        Category = 3,

        /// <summary>
        /// Entidade BCK - informações BCK
        /// </summary>
        BCK = 4,

        /// <summary>
        /// Entidade Person - pessoas
        /// </summary>
        Person = 5,

        /// <summary>
        /// Entidade IntegrationControl - controle de integrações e workflow de aprovação
        /// </summary>
        IntegrationControl = 6
    }

    /// <summary>
    /// Extensões para o enum AuditableEntity
    /// </summary>
    public static class AuditableEntityExtensions
    {
        /// <summary>
        /// Converte o enum para o nome da entidade (string)
        /// </summary>
        public static string ToEntityName(this AuditableEntity entity)
        {
            return entity.ToString();
        }

        /// <summary>
        /// Obtém todas as entidades auditáveis
        /// </summary>
        public static IEnumerable<AuditableEntity> GetAll()
        {
            return Enum.GetValues<AuditableEntity>();
        }

        /// <summary>
        /// Tenta converter uma string para AuditableEntity
        /// </summary>
        public static bool TryParseEntityName(string entityName, out AuditableEntity entity)
        {
            return Enum.TryParse(entityName, true, out entity);
        }
    }
}