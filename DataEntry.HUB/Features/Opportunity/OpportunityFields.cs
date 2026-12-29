using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.HUB.Features.Opportunity;

// O front envia o formulário completo; campo ausente grava nulo.
public partial record OpportunityFields
{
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
    public IReadOnlyList<OpportunitySplitFields> Splits { get; init; } = [];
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

    public void AplicarEm(HUBOpportunity o)
    {
        o.TipoRequisicao = TipoRequisicao;
        o.TipoDocumento = TipoDocumento;
        o.Documento = Documento;
        o.Cliente = Cliente;
        o.GUP = GUP;
        o.TituloOportunidade = TituloOportunidade;
        o.DescricaoOportunidade = DescricaoOportunidade;
        o.OrigemOportunidade = OrigemOportunidade;
        o.ExpectedAmountBRL = ExpectedAmountBRL;
        o.OpportunityCloseDate = OpportunityCloseDate;
        o.ExpectedStartDate = ExpectedStartDate;
        o.ProjectedCloseDate = ProjectedCloseDate;
        o.OpportunityType = OpportunityType;
        o.GerenteSuplente = GerenteSuplente;
        o.SalesManager = SalesManager;
        o.PercentualSalesManager = PercentualSalesManager;
        o.SalesPartner = SalesPartner;
        o.PercentualSalesPartner = PercentualSalesPartner;
        o.ResponsavelCelula = ResponsavelCelula;
        o.ResponsavelCSC = ResponsavelCSC;
        o.DataInicio = DataInicio;
        o.DataFim = DataFim;
        o.SolicitacaoBCK = SolicitacaoBCK;
        o.AnalistaResponsavel = AnalistaResponsavel;
        o.ReservadoTextoBCK = ReservadoTextoBCK;
        o.DataPesquisa = DataPesquisa;
        o.DataEnvioSRM = DataEnvioSRM;
        o.ReservadoTextoDESCSRM = ReservadoTextoDESCSRM;
        o.NumeroDCCs = NumeroDCCs;
        o.DataInicioDCCs = DataInicioDCCs;
        o.DataFimDCCs = DataFimDCCs;
        o.AnalistaDCCs = AnalistaDCCs;
        o.ReservaTextoDCCs = ReservaTextoDCCs;
        o.NumeroDMRs = NumeroDMRs;
        o.DataInicioDRMs = DataInicioDRMs;
        o.DataFimDRMs = DataFimDRMs;
        o.ReservadoTextoDRMs = ReservadoTextoDRMs;
        o.OpportunityLeaderNome = OpportunityLeaderNome;
        o.OpportunityLeaderEmail = OpportunityLeaderEmail;
        o.Stage = Stage;
        o.Probability = Probability;
        o.PrimaryGeography = PrimaryGeography;
        o.EnglishAccountName = EnglishAccountName;
        o.ContractingCurrency = ContractingCurrency;
        o.ImoSgo = ImoSgo;
        o.Recurring = Recurring;
        o.EligibleForRenewal = EligibleForRenewal;
        o.ExpectedCloseDate = ExpectedCloseDate;
        o.GrossMargin = GrossMargin;
        o.AlternativeDeliveryModels = AlternativeDeliveryModels;
        o.IsParentFrameworkAgreement = IsParentFrameworkAgreement;
        o.IsChildFrameworkAgreement = IsChildFrameworkAgreement;
        o.OfficeLocation = OfficeLocation;
        o.OpportunityGroupName = OpportunityGroupName;
        o.DeloitteLegalEntity = DeloitteLegalEntity;
        o.OralsAnticipated = OralsAnticipated;
        o.RfpProcess = RfpProcess;
        o.OpportunityStartDate = OpportunityStartDate;
        o.EngagementIndustry = EngagementIndustry;
        o.EngagementSector = EngagementSector;
        o.TagAssignments = TagAssignments;
        o.G2GOverallRating = G2GOverallRating;
        o.RelationshipsQ1 = RelationshipsQ1;
        o.RelationshipsQ2 = RelationshipsQ2;
        o.RelationshipsQ3 = RelationshipsQ3;
        o.RelationshipsQ4 = RelationshipsQ4;
        o.RelationshipsQ5 = RelationshipsQ5;
        o.RelationshipsQ6 = RelationshipsQ6;
        o.BrandQ1 = BrandQ1;
        o.BrandQ2 = BrandQ2;
        o.BrandQ3 = BrandQ3;
        o.BrandQ4 = BrandQ4;
        o.BrandQ5 = BrandQ5;
        o.BrandQ6 = BrandQ6;
        o.BrandQ7 = BrandQ7;
        o.TeamQ1 = TeamQ1;
        o.TeamQ2 = TeamQ2;
        o.TeamQ3 = TeamQ3;
        o.TeamQ4 = TeamQ4;
        o.TeamQ5 = TeamQ5;
        o.TeamQ6 = TeamQ6;
        o.SolutionQ1 = SolutionQ1;
        o.SolutionQ2 = SolutionQ2;
        o.SolutionQ3 = SolutionQ3;
        o.SolutionQ4 = SolutionQ4;
        o.SolutionQ5 = SolutionQ5;
        o.SolutionQ6 = SolutionQ6;
        o.SubstituirSplits((Splits ?? Array.Empty<OpportunitySplitFields>()).Select(s => s.ParaEntidade()));
        o.UtilizarDrmsExistente = UtilizarDrmsExistente;
        o.NumeroCaseDrms = NumeroCaseDrms;
        o.StatusBck = StatusBck;
        o.StatusDesc = StatusDesc;
        o.StatusSrm = StatusSrm;
        o.StatusDccs = StatusDccs;
        o.StatusPmr = StatusPmr;
        o.StatusDrms = StatusDrms;
        o.StatusProposta = StatusProposta;
        o.StatusPaf = StatusPaf;
        o.StatusEngagement = StatusEngagement;
        o.MotivoEncerramento = MotivoEncerramento;
        o.ComentarioEncerramento = ComentarioEncerramento;
        o.ExpectedFrameworkAmount = ExpectedFrameworkAmount;
        o.FrameworkStartDate = FrameworkStartDate;
        o.FrameworkEndDate = FrameworkEndDate;
        o.FrameworkParentOpportunity = FrameworkParentOpportunity;
        o.RecurringAnos = RecurringAnos;
        o.Competidor = Competidor;
        o.CondicoesIndependencia = CondicoesIndependencia;
        o.ClienteConstaDesc = ClienteConstaDesc;
        o.NomeLcsp = NomeLcsp;
        o.LinkSrm = LinkSrm;
        o.AnalistaDrms = AnalistaDrms;
        o.NumeroEngagementCriado = NumeroEngagementCriado;
        o.ReembolsoDespesas = ReembolsoDespesas;
        o.ReservadoTextoOrcamento = ReservadoTextoOrcamento;
        o.StatusCriacaoOportunidade = StatusCriacaoOportunidade;
        o.NumeroEngagementPai = NumeroEngagementPai;
        o.NumeroEngagementAditivo = NumeroEngagementAditivo;
        o.OportunidadeJaCriada = OportunidadeJaCriada;
        o.ValorAnualRecorrente = ValorAnualRecorrente;
        o.ValidacaoDrmsHub = ValidacaoDrmsHub;
        o.StatusAtendimento = StatusAtendimento;
        o.AnalistaAtendimentoNome = AnalistaAtendimentoNome;
        o.AnalistaAtendimentoEmail = AnalistaAtendimentoEmail;
        o.StatusTextoBck = StatusTextoBck;
        o.AberturaNovoEngagement = AberturaNovoEngagement;
        o.NumeroEngagementOrigem = NumeroEngagementOrigem;
        o.StatusTextoIndependencia = StatusTextoIndependencia;
        o.StatusTextoRisco = StatusTextoRisco;
        o.StatusTextoOrcamento = StatusTextoOrcamento;
        o.IdSrm = IdSrm;
        o.AcaoASerTomada = AcaoASerTomada;
        o.DescricaoOportunidadePt = DescricaoOportunidadePt;
        o.DescricaoOportunidadeIngles = DescricaoOportunidadeIngles;
        o.LinkDccs = LinkDccs;
        o.ComentarioValidacaoDrms = ComentarioValidacaoDrms;
        o.AlliancePartner = AlliancePartner;
        o.ReferralSourceCategory = ReferralSourceCategory;
        o.PrimaryReferralSource = PrimaryReferralSource;
        o.PrimaryReferralSourceContact = PrimaryReferralSourceContact;
        o.DccsExistente = DccsExistente;
        o.PricingQ1 = PricingQ1;
        o.PricingQ2 = PricingQ2;
        o.PricingQ3 = PricingQ3;
        o.PricingQ4 = PricingQ4;
        o.PricingQ5 = PricingQ5;
        o.PricingQ6 = PricingQ6;
        o.PricingQ7 = PricingQ7;
        o.OralsQ1 = OralsQ1;
        o.OralsQ2 = OralsQ2;
        o.OralsQ3 = OralsQ3;
        o.OralsQ4 = OralsQ4;
        o.OralsQ5 = OralsQ5;
        o.OralsQ6 = OralsQ6;
        o.GupInformada = GupInformada;
        o.ConfirmacaoEnvolvidosBck = ConfirmacaoEnvolvidosBck;
        o.CaseContinuanceDrms = CaseContinuanceDrms;
        o.NumeroDrmsAnterior = NumeroDrmsAnterior;
        CompletarEntidade(o);
    }

    partial void CompletarEntidade(HUBOpportunity o);
}
