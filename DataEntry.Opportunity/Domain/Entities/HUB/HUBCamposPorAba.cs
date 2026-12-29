// Gerado por gerar_api_campos.py poraba a partir do dicionário. Não editar à mão.
namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Campos gravados de cada aba (etapa de HUBEtapas). Aba não aplicável: quem não é HUB não altera estes campos.
public static class HUBCamposPorAba
{
    public static readonly IReadOnlyDictionary<int, string[]> Campos = new Dictionary<int, string[]>
    {
        [HUBEtapas.KycBck] =
        [
            nameof(HUBOpportunity.StatusBck),
            nameof(HUBOpportunity.GupInformada),
            nameof(HUBOpportunity.ClientesAdicionaisJson),
            nameof(HUBOpportunity.PesquisasAdicionaisJson),
            nameof(HUBOpportunity.ConfirmacaoEnvolvidosBck),
            nameof(HUBOpportunity.SolicitacaoBCK),
            nameof(HUBOpportunity.DataInicio),
            nameof(HUBOpportunity.DataFim),
            nameof(HUBOpportunity.AnalistaResponsavel),
        ],
        [HUBEtapas.Independencia] =
        [
            nameof(HUBOpportunity.StatusDesc),
            nameof(HUBOpportunity.StatusSrm),
            nameof(HUBOpportunity.StatusDccs),
            nameof(HUBOpportunity.CondicoesIndependencia),
            nameof(HUBOpportunity.ClienteConstaDesc),
            nameof(HUBOpportunity.DataPesquisa),
            nameof(HUBOpportunity.LinkSrm),
            nameof(HUBOpportunity.IdSrm),
            nameof(HUBOpportunity.NomeLcsp),
            nameof(HUBOpportunity.AcaoASerTomada),
            nameof(HUBOpportunity.ReservadoTextoDESCSRM),
            nameof(HUBOpportunity.DataEnvioSRM),
            nameof(HUBOpportunity.DccsExistente),
            nameof(HUBOpportunity.DescricaoOportunidadePt),
            nameof(HUBOpportunity.DescricaoOportunidadeIngles),
            nameof(HUBOpportunity.NumeroDCCs),
            nameof(HUBOpportunity.DataInicioDCCs),
            nameof(HUBOpportunity.DataFimDCCs),
            nameof(HUBOpportunity.AnalistaDCCs),
            nameof(HUBOpportunity.LinkDccs),
        ],
        [HUBEtapas.Riscos] =
        [
            nameof(HUBOpportunity.StatusPmr),
            nameof(HUBOpportunity.StatusDrms),
            nameof(HUBOpportunity.CaseContinuanceDrms),
            nameof(HUBOpportunity.NumeroDrmsAnterior),
            nameof(HUBOpportunity.RiscoCliente),
            nameof(HUBOpportunity.RiscoTrabalho),
            nameof(HUBOpportunity.NumeroDMRs),
            nameof(HUBOpportunity.DataInicioDRMs),
            nameof(HUBOpportunity.DataFimDRMs),
            nameof(HUBOpportunity.ReservadoTextoDRMs),
        ],
        [HUBEtapas.Orcamento] =
        [
            nameof(HUBOpportunity.StatusProposta),
            nameof(HUBOpportunity.StatusPaf),
            nameof(HUBOpportunity.StatusEngagement),
            nameof(HUBOpportunity.NumEnvioPAF),
            nameof(HUBOpportunity.NumeroEngagementCriado),
            nameof(HUBOpportunity.ReembolsoDespesas),
            nameof(HUBOpportunity.ReservadoTextoOrcamento),
        ],
    };

    // Sub-steps 2 a 4 de Dados para Oportunidade (Basic Information e Opportunity Details) no fluxo reduzido (HUBEtapas.FluxoReduzido)
    public static readonly string[] SubStepsFluxoReduzido =
    [
        nameof(HUBOpportunity.OpportunityLeaderNome),
        nameof(HUBOpportunity.OpportunityLeaderEmail),
        nameof(HUBOpportunity.TituloOportunidade),
        nameof(HUBOpportunity.DescricaoOportunidade),
        nameof(HUBOpportunity.Stage),
        nameof(HUBOpportunity.Probability),
        nameof(HUBOpportunity.MotivoEncerramento),
        nameof(HUBOpportunity.ComentarioEncerramento),
        nameof(HUBOpportunity.OrigemOportunidade),
        nameof(HUBOpportunity.OpportunityType),
        nameof(HUBOpportunity.OportunidadePredecessora),
        nameof(HUBOpportunity.AlliancePartner),
        nameof(HUBOpportunity.ReferralSourceCategory),
        nameof(HUBOpportunity.PrimaryReferralSource),
        nameof(HUBOpportunity.PrimaryReferralSourceContact),
        nameof(HUBOpportunity.PrimaryGeography),
        nameof(HUBOpportunity.EnglishAccountName),
        nameof(HUBOpportunity.ContractingCurrency),
        nameof(HUBOpportunity.ExpectedAmountBRL),
        nameof(HUBOpportunity.BillingArrangementJson),
        nameof(HUBOpportunity.ImoSgo),
        nameof(HUBOpportunity.Recurring),
        nameof(HUBOpportunity.RecurringAnos),
        nameof(HUBOpportunity.ValorAnualRecorrente),
        nameof(HUBOpportunity.ExpectedCloseDate),
        nameof(HUBOpportunity.ExpectedStartDate),
        nameof(HUBOpportunity.OpportunityCloseDate),
        nameof(HUBOpportunity.ProjectedCloseDate),
        nameof(HUBOpportunity.EligibleForRenewal),
        nameof(HUBOpportunity.GrossMargin),
        nameof(HUBOpportunity.AlternativeDeliveryModels),
        nameof(HUBOpportunity.IsParentFrameworkAgreement),
        nameof(HUBOpportunity.IsChildFrameworkAgreement),
        nameof(HUBOpportunity.ExpectedFrameworkAmount),
        nameof(HUBOpportunity.FrameworkStartDate),
        nameof(HUBOpportunity.FrameworkEndDate),
        nameof(HUBOpportunity.FrameworkParentOpportunity),
        nameof(HUBOpportunity.OfficeLocation),
        nameof(HUBOpportunity.OpportunityGroupName),
        nameof(HUBOpportunity.DeloitteLegalEntity),
        nameof(HUBOpportunity.OralsAnticipated),
        nameof(HUBOpportunity.RfpProcess),
        nameof(HUBOpportunity.OpportunityStartDate),
        nameof(HUBOpportunity.EngagementIndustry),
        nameof(HUBOpportunity.EngagementSector),
    ];
}
