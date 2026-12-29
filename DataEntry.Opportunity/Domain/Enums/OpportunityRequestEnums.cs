namespace DataEntry.Opportunity.Domain.Enums
{
    /// <summary>
    /// Etapas do fluxo de criação de oportunidade (HUB).
    /// 1 a 5 = sub-etapas de "Dados para Oportunidade"; 6 a 9 = abas principais seguintes.
    /// </summary>
    public enum OpportunityRequestStepEnum
    {
        DadosGerais = 1,
        BasicInformation = 2,
        SplitInformation = 3,
        OpportunityDetails = 4,
        RelatedDetails = 5,
        KycBck = 6,
        Independencia = 7,
        RiscoDrms = 8,
        OrcamentoPaf = 9
    }

    public enum OpportunityRequestStatusEnum
    {
        Rascunho = 1,
        EmAndamento = 2,
        Concluida = 3
    }

    /// <summary>
    /// Resultado da consulta ao Portal de Clientes. A indisponibilidade/erro técnico
    /// NUNCA deve ser tratada como "cliente não localizado" (CA-12).
    /// </summary>
    public enum ClientLookupResultEnum
    {
        NaoConsultado = 0,
        Localizado = 1,
        NaoLocalizado = 2,
        DocumentoInvalido = 3,
        PortalIndisponivel = 4,
        TempoExcedido = 5,
        ErroIntegracao = 6
    }

    public enum ClientConfirmationEnum
    {
        Pendente = 0,
        Confirmado = 1,
        AtualizacaoSolicitada = 2,
        NovoCadastroSolicitado = 3
    }

    /// <summary>Tipos de documento (mesmos IDs de Identity.DocumentsType / Client.DocumentTypeEnum).</summary>
    public enum OpportunityDocumentTypeEnum
    {
        CPF = 1,
        CNPJ = 2,
        NIF = 3
    }

    /// <summary>
    /// Estágios da oportunidade (regras do Jupiter).
    /// Os estágios Closed além de Won/Lost devem ser conferidos com a lista do Jupiter.
    /// </summary>
    public enum OpportunityStageEnum
    {
        Identified = 1,
        Contacted = 2,
        Qualified = 3,
        RequestToPropose = 4,
        ProposalSubmitted = 5,
        Orals = 6,
        VerbalCommit = 7,
        ClosedWon = 8,
        ClosedLost = 9,
        ClosedNotPursued = 10,
        ClosedClientCancelled = 11
    }

    public enum OpportunityTypeEnum
    {
        New = 1,
        Renew = 2,
        Expand = 3
    }

    /// <summary>
    /// Status de acompanhamento preenchidos exclusivamente pelo HUB / Central de Cadastro.
    /// O subconjunto permitido por campo fica em <see cref="Rules.HubStatusCatalog"/>.
    /// </summary>
    public enum HubWorkflowStatusEnum
    {
        Inicial = 1,
        Hub = 2,
        Gerente = 3,
        Emissao = 4,
        Finalizado = 5,
        NA = 6,
        Lcsp = 7,
        Rework = 8,
        Socio = 9,
        CaseAtivo = 10,
        ErroDrms = 11,
        DraftProposta = 12,
        DraftPaf = 13,
        Qrm = 14
    }

    /// <summary>Campos que usam <see cref="HubWorkflowStatusEnum"/>.</summary>
    public enum HubStatusFieldEnum
    {
        Bck = 1,
        Desc = 2,
        Srm = 3,
        Dccs = 4,
        Pmr = 5,
        Drms = 6,
        Proposta = 7,
        Paf = 8,
        Engagement = 9
    }

    public enum RiskLevelEnum
    {
        Normal = 1,
        MaiorQueNormal = 2,
        MuitoMaiorQueNormal = 3
    }

    public enum IndependenceConditionEnum
    {
        AuditoriaOuAsseguracao = 1,
        BeneficiariosIndiretos = 2,
        FalenciaRecuperacaoReestruturacao = 3,
        LitigioOuDisputa = 4,
        ClienteEstrangeiroNaoReferido = 5,
        OtherSideEntities = 6,
        NenhumaSeAplica = 99
    }

    public enum ExpenseReimbursementEnum
    {
        TransferenciaParaHonorarios = 1,
        FaturamentoDeDespesas = 2
    }

    public enum OpportunityAttachmentTypeEnum
    {
        Bck = 1,
        Qsa = 2,
        DescPesquisa = 3,
        SrmAprovado = 4,
        DccsResultado = 5,
        DccsAcoes = 6,
        Pmr = 7,
        PropostaDraft = 8,
        PafDraft = 9,
        Memorando = 10,
        DrmsAprovado = 11,
        PropostaFinal = 12,
        AceiteCliente = 13
    }
}
