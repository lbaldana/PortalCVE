using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Enums.HUB;

namespace DataEntry.HUB.Features.Opportunity;

public partial record OpportunityResponse
{
    public long Id { get; init; }
    public string? CriadoPorEmail { get; init; }
    public int StatusSolicitacao { get; init; }
    public string? ModificadoPorEmail { get; init; }
    public DateTime? DataSubmissao { get; init; }
    public bool ExclusaoLogica { get; init; }
    public DateTime CreatedDate { get; init; }
    public DateTime? ModifiedDate { get; init; }

    public string? TipoRequisicao { get; init; }
    public string? TipoDocumento { get; init; }
    public string? Documento { get; init; }
    public string? Cliente { get; init; }
    public string? GUP { get; init; }
    public string? TituloOportunidade { get; init; }
    public string? DescricaoOportunidade { get; init; }
    public string? OrigemOportunidade { get; init; }
    public decimal? ExpectedAmountBRL { get; init; }
    public string? OpportunityStatus { get; init; }
    public DateTime? OpportunityCloseDate { get; init; }
    public DateTime? ExpectedStartDate { get; init; }
    public DateTime? ProjectedCloseDate { get; init; }
    public bool? EngagementCriado { get; init; }
    public string? OpportunityType { get; init; }
    public string? GerenteSuplente { get; init; }
    public string? SalesManager { get; init; }
    public decimal? PercentualSalesManager { get; init; }
    public string? SalesPartner { get; init; }
    public decimal? PercentualSalesPartner { get; init; }
    public string? ResponsavelCelula { get; init; }
    public string? ResponsavelCSC { get; init; }
    public DateTime? DataInicio { get; init; }
    public DateTime? DataFim { get; init; }
    public string? SolicitacaoBCK { get; init; }
    public string? AnalistaResponsavel { get; init; }
    public string? ReservadoTextoBCK { get; init; }
    public DateTime? DataPesquisa { get; init; }
    public DateTime? DataEnvioSRM { get; init; }
    public string? ReservadoTextoDESCSRM { get; init; }
    public long? NumeroDCCs { get; init; }
    public DateTime? DataInicioDCCs { get; init; }
    public DateTime? DataFimDCCs { get; init; }
    public string? AnalistaDCCs { get; init; }
    public string? ReservaTextoDCCs { get; init; }
    public long? NumeroDMRs { get; init; }
    public DateTime? DataInicioDRMs { get; init; }
    public DateTime? DataFimDRMs { get; init; }
    public string? ReservadoTextoDRMs { get; init; }
    public string? OpportunityLeaderNome { get; init; }
    public string? OpportunityLeaderEmail { get; init; }
    public string? JupiterOpportunityId { get; init; }
    public string? Stage { get; init; }
    public int? Probability { get; init; }
    public string? PrimaryGeography { get; init; }
    public string? EnglishAccountName { get; init; }
    public string? ContractingCurrency { get; init; }
    public string? ImoSgo { get; init; }
    public string? Recurring { get; init; }
    public string? EligibleForRenewal { get; init; }
    public DateTime? ExpectedCloseDate { get; init; }
    public decimal? GrossMargin { get; init; }
    public string? AlternativeDeliveryModels { get; init; }
    public string? IsParentFrameworkAgreement { get; init; }
    public string? IsChildFrameworkAgreement { get; init; }
    public string? OfficeLocation { get; init; }
    public string? OpportunityGroupName { get; init; }
    public string? DeloitteLegalEntity { get; init; }
    public string? OralsAnticipated { get; init; }
    public string? RfpProcess { get; init; }
    public DateTime? OpportunityStartDate { get; init; }
    public string? EngagementIndustry { get; init; }
    public string? EngagementSector { get; init; }
    public string? TagAssignments { get; init; }
    public string? G2GOverallRating { get; init; }
    public string? RelationshipsQ1 { get; init; }
    public string? RelationshipsQ2 { get; init; }
    public string? RelationshipsQ3 { get; init; }
    public string? RelationshipsQ4 { get; init; }
    public string? RelationshipsQ5 { get; init; }
    public string? RelationshipsQ6 { get; init; }
    public string? BrandQ1 { get; init; }
    public string? BrandQ2 { get; init; }
    public string? BrandQ3 { get; init; }
    public string? BrandQ4 { get; init; }
    public string? BrandQ5 { get; init; }
    public string? BrandQ6 { get; init; }
    public string? BrandQ7 { get; init; }
    public string? TeamQ1 { get; init; }
    public string? TeamQ2 { get; init; }
    public string? TeamQ3 { get; init; }
    public string? TeamQ4 { get; init; }
    public string? TeamQ5 { get; init; }
    public string? TeamQ6 { get; init; }
    public string? SolutionQ1 { get; init; }
    public string? SolutionQ2 { get; init; }
    public string? SolutionQ3 { get; init; }
    public string? SolutionQ4 { get; init; }
    public string? SolutionQ5 { get; init; }
    public string? SolutionQ6 { get; init; }
    public IReadOnlyList<OpportunitySplitResponse> Splits { get; init; } = [];
    public bool PodeEditar { get; init; }
    public bool PodeEditarAbas { get; init; }
    public string? UtilizarDrmsExistente { get; init; }
    public string? NumeroCaseDrms { get; init; }
    public string? StatusBck { get; init; }
    public string? StatusDesc { get; init; }
    public string? StatusSrm { get; init; }
    public string? StatusDccs { get; init; }
    public string? StatusPmr { get; init; }
    public string? StatusDrms { get; init; }
    public string? StatusProposta { get; init; }
    public string? StatusPaf { get; init; }
    public string? StatusEngagement { get; init; }
    public string? ResponsavelCelulaAlteradoPor { get; init; }
    public DateTime? ResponsavelCelulaAlteradoEm { get; init; }
    public string? ResponsavelCSCAlteradoPor { get; init; }
    public DateTime? ResponsavelCSCAlteradoEm { get; init; }
    public string? MotivoEncerramento { get; init; }
    public string? ComentarioEncerramento { get; init; }
    public decimal? ExpectedFrameworkAmount { get; init; }
    public DateTime? FrameworkStartDate { get; init; }
    public DateTime? FrameworkEndDate { get; init; }
    public string? FrameworkParentOpportunity { get; init; }
    public int? RecurringAnos { get; init; }
    public string? Competidor { get; init; }
    public string? CondicoesIndependencia { get; init; }
    public bool? ClienteConstaDesc { get; init; }
    public string? NomeLcsp { get; init; }
    public string? LinkSrm { get; init; }
    public string? AnalistaDrms { get; init; }
    public string? NumeroEngagementCriado { get; init; }
    public string? ReembolsoDespesas { get; init; }
    public string? ReservadoTextoOrcamento { get; init; }
    public string? StatusCriacaoOportunidade { get; init; }
    public string? NumeroEngagementPai { get; init; }
    public string? NumeroEngagementAditivo { get; init; }
    public string? OportunidadeJaCriada { get; init; }
    public decimal? ValorAnualRecorrente { get; init; }
    public string? ValidacaoDrmsHub { get; init; }
    public string? StatusAtendimento { get; init; }
    public string? AnalistaAtendimentoNome { get; init; }
    public string? AnalistaAtendimentoEmail { get; init; }
    public string? StatusTextoBck { get; init; }
    public string? AberturaNovoEngagement { get; init; }
    public string? NumeroEngagementOrigem { get; init; }
    public string? StatusTextoIndependencia { get; init; }
    public string? StatusTextoRisco { get; init; }
    public string? StatusTextoOrcamento { get; init; }
    public string? IdSrm { get; init; }
    public string? AcaoASerTomada { get; init; }
    public string? DescricaoOportunidadePt { get; init; }
    public string? DescricaoOportunidadeIngles { get; init; }
    public string? LinkDccs { get; init; }
    public string? ComentarioValidacaoDrms { get; init; }
    public string? AlliancePartner { get; init; }
    public string? ReferralSourceCategory { get; init; }
    public string? PrimaryReferralSource { get; init; }
    public string? PrimaryReferralSourceContact { get; init; }
    public string? DccsExistente { get; init; }
    public string? PricingQ1 { get; init; }
    public string? PricingQ2 { get; init; }
    public string? PricingQ3 { get; init; }
    public string? PricingQ4 { get; init; }
    public string? PricingQ5 { get; init; }
    public string? PricingQ6 { get; init; }
    public string? PricingQ7 { get; init; }
    public string? OralsQ1 { get; init; }
    public string? OralsQ2 { get; init; }
    public string? OralsQ3 { get; init; }
    public string? OralsQ4 { get; init; }
    public string? OralsQ5 { get; init; }
    public string? OralsQ6 { get; init; }
    public string? GupInformada { get; init; }
    public string? ConfirmacaoEnvolvidosBck { get; init; }
    public bool? CaseContinuanceDrms { get; init; }
    public string? NumeroDrmsAnterior { get; init; }

    public string StatusSolicitacaoDescricao => Enum.IsDefined(typeof(HUBOpportunityStatusEnum), StatusSolicitacao)
        ? ((HUBOpportunityStatusEnum)StatusSolicitacao).ToString()
        : StatusSolicitacao.ToString();

    public static OpportunityResponse From(HUBOpportunity o)
    {
        var r = Campos(o);
        CompletarResposta(o, ref r);
        return r;
    }

    static partial void CompletarResposta(HUBOpportunity o, ref OpportunityResponse r);

    private static OpportunityResponse Campos(HUBOpportunity o) => new()
    {
        Id = o.Id,
        CriadoPorEmail = o.CriadoPorEmail,
        StatusSolicitacao = o.StatusSolicitacao,
        ModificadoPorEmail = o.ModificadoPorEmail,
        DataSubmissao = o.DataSubmissao,
        ExclusaoLogica = o.ExclusaoLogica,
        CreatedDate = o.CreatedDate,
        ModifiedDate = o.ModifiedDate,
        TipoRequisicao = o.TipoRequisicao,
        TipoDocumento = o.TipoDocumento,
        Documento = o.Documento,
        Cliente = o.Cliente,
        GUP = o.GUP,
        TituloOportunidade = o.TituloOportunidade,
        DescricaoOportunidade = o.DescricaoOportunidade,
        OrigemOportunidade = o.OrigemOportunidade,
        ExpectedAmountBRL = o.ExpectedAmountBRL,
        OpportunityStatus = o.OpportunityStatus,
        OpportunityCloseDate = o.OpportunityCloseDate,
        ExpectedStartDate = o.ExpectedStartDate,
        ProjectedCloseDate = o.ProjectedCloseDate,
        EngagementCriado = o.EngagementCriado,
        OpportunityType = o.OpportunityType,
        GerenteSuplente = o.GerenteSuplente,
        SalesManager = o.SalesManager,
        PercentualSalesManager = o.PercentualSalesManager,
        SalesPartner = o.SalesPartner,
        PercentualSalesPartner = o.PercentualSalesPartner,
        ResponsavelCelula = o.ResponsavelCelula,
        ResponsavelCSC = o.ResponsavelCSC,
        DataInicio = o.DataInicio,
        DataFim = o.DataFim,
        SolicitacaoBCK = o.SolicitacaoBCK,
        AnalistaResponsavel = o.AnalistaResponsavel,
        ReservadoTextoBCK = o.ReservadoTextoBCK,
        DataPesquisa = o.DataPesquisa,
        DataEnvioSRM = o.DataEnvioSRM,
        ReservadoTextoDESCSRM = o.ReservadoTextoDESCSRM,
        NumeroDCCs = o.NumeroDCCs,
        DataInicioDCCs = o.DataInicioDCCs,
        DataFimDCCs = o.DataFimDCCs,
        AnalistaDCCs = o.AnalistaDCCs,
        ReservaTextoDCCs = o.ReservaTextoDCCs,
        NumeroDMRs = o.NumeroDMRs,
        DataInicioDRMs = o.DataInicioDRMs,
        DataFimDRMs = o.DataFimDRMs,
        ReservadoTextoDRMs = o.ReservadoTextoDRMs,
        OpportunityLeaderNome = o.OpportunityLeaderNome,
        OpportunityLeaderEmail = o.OpportunityLeaderEmail,
        JupiterOpportunityId = o.JupiterOpportunityId,
        Stage = o.Stage,
        Probability = o.Probability,
        PrimaryGeography = o.PrimaryGeography,
        EnglishAccountName = o.EnglishAccountName,
        ContractingCurrency = o.ContractingCurrency,
        ImoSgo = o.ImoSgo,
        Recurring = o.Recurring,
        EligibleForRenewal = o.EligibleForRenewal,
        ExpectedCloseDate = o.ExpectedCloseDate,
        GrossMargin = o.GrossMargin,
        AlternativeDeliveryModels = o.AlternativeDeliveryModels,
        IsParentFrameworkAgreement = o.IsParentFrameworkAgreement,
        IsChildFrameworkAgreement = o.IsChildFrameworkAgreement,
        OfficeLocation = o.OfficeLocation,
        OpportunityGroupName = o.OpportunityGroupName,
        DeloitteLegalEntity = o.DeloitteLegalEntity,
        OralsAnticipated = o.OralsAnticipated,
        RfpProcess = o.RfpProcess,
        OpportunityStartDate = o.OpportunityStartDate,
        EngagementIndustry = o.EngagementIndustry,
        EngagementSector = o.EngagementSector,
        TagAssignments = o.TagAssignments,
        G2GOverallRating = o.G2GOverallRating,
        RelationshipsQ1 = o.RelationshipsQ1,
        RelationshipsQ2 = o.RelationshipsQ2,
        RelationshipsQ3 = o.RelationshipsQ3,
        RelationshipsQ4 = o.RelationshipsQ4,
        RelationshipsQ5 = o.RelationshipsQ5,
        RelationshipsQ6 = o.RelationshipsQ6,
        BrandQ1 = o.BrandQ1,
        BrandQ2 = o.BrandQ2,
        BrandQ3 = o.BrandQ3,
        BrandQ4 = o.BrandQ4,
        BrandQ5 = o.BrandQ5,
        BrandQ6 = o.BrandQ6,
        BrandQ7 = o.BrandQ7,
        TeamQ1 = o.TeamQ1,
        TeamQ2 = o.TeamQ2,
        TeamQ3 = o.TeamQ3,
        TeamQ4 = o.TeamQ4,
        TeamQ5 = o.TeamQ5,
        TeamQ6 = o.TeamQ6,
        SolutionQ1 = o.SolutionQ1,
        SolutionQ2 = o.SolutionQ2,
        SolutionQ3 = o.SolutionQ3,
        SolutionQ4 = o.SolutionQ4,
        SolutionQ5 = o.SolutionQ5,
        SolutionQ6 = o.SolutionQ6,
        Splits = o.Splits.OrderBy(s => s.Ordem).Select(OpportunitySplitResponse.From).ToList(),
        PodeEditar = o.PodeEditar,
        PodeEditarAbas = o.PodeEditarAbas,
        UtilizarDrmsExistente = o.UtilizarDrmsExistente,
        NumeroCaseDrms = o.NumeroCaseDrms,
        StatusBck = o.StatusBck,
        StatusDesc = o.StatusDesc,
        StatusSrm = o.StatusSrm,
        StatusDccs = o.StatusDccs,
        StatusPmr = o.StatusPmr,
        StatusDrms = o.StatusDrms,
        StatusProposta = o.StatusProposta,
        StatusPaf = o.StatusPaf,
        StatusEngagement = o.StatusEngagement,
        ResponsavelCelulaAlteradoPor = o.ResponsavelCelulaAlteradoPor,
        ResponsavelCelulaAlteradoEm = o.ResponsavelCelulaAlteradoEm,
        ResponsavelCSCAlteradoPor = o.ResponsavelCSCAlteradoPor,
        ResponsavelCSCAlteradoEm = o.ResponsavelCSCAlteradoEm,
        MotivoEncerramento = o.MotivoEncerramento,
        ComentarioEncerramento = o.ComentarioEncerramento,
        ExpectedFrameworkAmount = o.ExpectedFrameworkAmount,
        FrameworkStartDate = o.FrameworkStartDate,
        FrameworkEndDate = o.FrameworkEndDate,
        FrameworkParentOpportunity = o.FrameworkParentOpportunity,
        RecurringAnos = o.RecurringAnos,
        Competidor = o.Competidor,
        CondicoesIndependencia = o.CondicoesIndependencia,
        ClienteConstaDesc = o.ClienteConstaDesc,
        NomeLcsp = o.NomeLcsp,
        LinkSrm = o.LinkSrm,
        AnalistaDrms = o.AnalistaDrms,
        NumeroEngagementCriado = o.NumeroEngagementCriado,
        ReembolsoDespesas = o.ReembolsoDespesas,
        ReservadoTextoOrcamento = o.ReservadoTextoOrcamento,
        StatusCriacaoOportunidade = o.StatusCriacaoOportunidade,
        NumeroEngagementPai = o.NumeroEngagementPai,
        NumeroEngagementAditivo = o.NumeroEngagementAditivo,
        OportunidadeJaCriada = o.OportunidadeJaCriada,
        ValorAnualRecorrente = o.ValorAnualRecorrente,
        ValidacaoDrmsHub = o.ValidacaoDrmsHub,
        StatusAtendimento = o.StatusAtendimento,
        AnalistaAtendimentoNome = o.AnalistaAtendimentoNome,
        AnalistaAtendimentoEmail = o.AnalistaAtendimentoEmail,
        StatusTextoBck = o.StatusTextoBck,
        AberturaNovoEngagement = o.AberturaNovoEngagement,
        NumeroEngagementOrigem = o.NumeroEngagementOrigem,
        StatusTextoIndependencia = o.StatusTextoIndependencia,
        StatusTextoRisco = o.StatusTextoRisco,
        StatusTextoOrcamento = o.StatusTextoOrcamento,
        IdSrm = o.IdSrm,
        AcaoASerTomada = o.AcaoASerTomada,
        DescricaoOportunidadePt = o.DescricaoOportunidadePt,
        DescricaoOportunidadeIngles = o.DescricaoOportunidadeIngles,
        LinkDccs = o.LinkDccs,
        ComentarioValidacaoDrms = o.ComentarioValidacaoDrms,
        AlliancePartner = o.AlliancePartner,
        ReferralSourceCategory = o.ReferralSourceCategory,
        PrimaryReferralSource = o.PrimaryReferralSource,
        PrimaryReferralSourceContact = o.PrimaryReferralSourceContact,
        DccsExistente = o.DccsExistente,
        PricingQ1 = o.PricingQ1,
        PricingQ2 = o.PricingQ2,
        PricingQ3 = o.PricingQ3,
        PricingQ4 = o.PricingQ4,
        PricingQ5 = o.PricingQ5,
        PricingQ6 = o.PricingQ6,
        PricingQ7 = o.PricingQ7,
        OralsQ1 = o.OralsQ1,
        OralsQ2 = o.OralsQ2,
        OralsQ3 = o.OralsQ3,
        OralsQ4 = o.OralsQ4,
        OralsQ5 = o.OralsQ5,
        OralsQ6 = o.OralsQ6,
        GupInformada = o.GupInformada,
        ConfirmacaoEnvolvidosBck = o.ConfirmacaoEnvolvidosBck,
        CaseContinuanceDrms = o.CaseContinuanceDrms,
        NumeroDrmsAnterior = o.NumeroDrmsAnterior
    };
}
