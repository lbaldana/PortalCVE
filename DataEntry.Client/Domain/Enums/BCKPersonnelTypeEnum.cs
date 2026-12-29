namespace DataEntry.Client.Domain.Enums
{
    /// <summary>
    /// Enum para tipos de Key Personnel do BCK
    /// Baseado no diagrama ER - Executivos que precisam de Background Check
    /// </summary>
    public enum BCKPersonnelTypeEnum
    {
        /// <summary>
        /// Chief Executive Officer
        /// </summary>
        CEO = 1,

        /// <summary>
        /// Chief Financial Officer
        /// </summary>
        CFO = 2,

        /// <summary>
        /// Chief Information Officer
        /// </summary>
        CIO = 3,

        /// <summary>
        /// Chief Operating Officer
        /// </summary>
        COO = 4,

        /// <summary>
        /// Presidente do Conselho de Administração
        /// </summary>
        PresConsAdm = 5,

        /// <summary>
        /// Conselheiro do Conselho de Administração
        /// </summary>
        ConsConsAdm = 6,

        /// <summary>
        /// Presidente do Conselho Fiscal
        /// </summary>
        PresConsFiscal = 7,

        /// <summary>
        /// Administrador do Conselho Fiscal
        /// </summary>
        AdmConsFiscal = 8,

        /// <summary>
        /// Presidente do Comitê de Auditoria
        /// </summary>
        PresComAud = 9,

        /// <summary>
        /// Conselheiro do Comitê de Auditoria
        /// </summary>
        ConsComAud = 10,

        /// <summary>
        /// Administrador
        /// </summary>
        Administrator = 11,

        /// <summary>
        /// Sócio
        /// </summary>
        Partner = 12,

        /// <summary>
        /// Contador
        /// </summary>
        Accountant = 13,

        /// <summary>
        /// Outros
        /// </summary>
        Other = 14
    }
} 