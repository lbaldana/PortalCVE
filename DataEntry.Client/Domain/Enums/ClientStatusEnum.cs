namespace DataEntry.Client.Domain.Enums
{
    /// <summary>
    /// Enumeração para status do cliente
    /// </summary>
    public enum ClientStatusEnum
    {
        /// <summary>
        /// Rascunho - Cliente em rascunho - dados incompletos
        /// </summary>
        Draft = 1,

        /// <summary>
        /// Pendente Central de Cadastro - Aguardando aprovação da central de cadastro
        /// </summary>
        PendingCentralCadastro = 2,

        /// <summary>
        /// Em Análise - Cliente em processo de análise
        /// </summary>
        EmAnalise = 3,

        /// <summary>
        /// Validado (Central de Cadastro)
        /// </summary>
        ValidadoCentralCadastro = 4,

        /// <summary>
        /// Cadastrado
        /// </summary>
        Cadastrado = 5,

        /// <summary>
        /// Análise de Risco
        /// </summary>
        AnaliseDeRisco = 6,

        /// <summary>
        /// Finalizado
        /// </summary>
        Finalizado = 7,

        /// <summary>
        /// Descartado (Inativo)
        /// </summary>
        Descartado = 8
    }
}
