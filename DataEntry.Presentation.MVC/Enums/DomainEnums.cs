using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.Enums
{
    public enum UserProfileEnum
    {
        /// <summary>
        /// Usuário Administrador
        /// </summary>
        Administrador = 1,

        /// <summary>
        /// Usuário Executivo
        /// </summary>
        Executivo = 2,

        /// <summary>
        /// Usuário Central de Cadastro
        /// </summary>
        CentralCadastro = 3
    }


    public enum ResponsibleTypeEnum
    {
        /// <summary>
        /// Executivo
        /// </summary>
        Executive = 1,

        /// <summary>
        /// LCSP (Local Client Service Partner)
        /// </summary>
        LCSP = 2,

        /// <summary>
        /// Líder do Cliente
        /// </summary>
        ClientLeader = 3,

        /// <summary>
        /// Risco do Cliente
        /// </summary>
        ClientRisk = 4,

        /// <summary>
        /// Propriedade da Empresa Nível 1
        /// </summary>
        CompanyOwnership1 = 5,

        /// <summary>
        /// Propriedade da Empresa Nível 2
        /// </summary>
        CompanyOwnership2 = 6,

        /// <summary>
        /// Propriedade da Empresa Nível 3
        /// </summary>
        CompanyOwnership3 = 7,

        /// <summary>
        /// Primeiro Check
        /// </summary>
        FirstCheck = 8,

        /// <summary>
        /// Sócio
        /// </summary>
        Partner = 9,

        /// <summary>
        /// Sócio Revisor
        /// </summary>
        ReviewingPartner = 10,

        /// <summary>
        /// Risco GMBRL
        /// </summary>
        RiskGMBRL = 11,

        /// <summary>
        /// Risco MBL
        /// </summary>
        RiskMBL = 12,

        /// <summary>
        /// Risco MCRO
        /// </summary>
        RiskMCRO = 13,

        /// <summary>
        /// Registration Central
        /// </summary>
        RegistrationCentral = 14
    }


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

    public enum DocumentTypeEnum
    {
        [Description("CPF")]
        CPF = 1,

        [Description("CNPJ")]
        CNPJ = 2,

        [Description("NIF")]
        NIF = 3

    }

    public enum BCKApprovalStatusEnum
    {
        [Description("Pending")]
        Pending = 1,

        [Description("Approved")]
        Approved = 2,

        [Description("Rejected")]
        Rejected = 3
    }
}
