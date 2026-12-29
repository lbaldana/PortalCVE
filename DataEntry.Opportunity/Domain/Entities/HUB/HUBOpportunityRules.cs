using DataEntry.Opportunity.Domain.Exceptions;

namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Obrigatórios para submeter: coluna "Obrigatório no submit" do dicionário de campos.
public static partial class HUBOpportunityRules
{
    private static readonly (string Campo, string Rotulo, Func<HUBOpportunity, bool> Preenchido)[] Obrigatorios =
    [
        (nameof(HUBOpportunity.TipoRequisicao), "Tipo de solicitação", o => Tem(o.TipoRequisicao)),
        (nameof(HUBOpportunity.TipoDocumento), "Tipo de documento", o => Tem(o.TipoDocumento)),
        (nameof(HUBOpportunity.Documento), "Número do documento", o => Tem(o.Documento)),
        (nameof(HUBOpportunity.Cliente), "Nome do cliente", o => Tem(o.Cliente)),
        (nameof(HUBOpportunity.UtilizarDrmsExistente), "Será utilizado um DRMS existente?", o => Tem(o.UtilizarDrmsExistente)),
        (nameof(HUBOpportunity.OpportunityLeaderEmail), "Opportunity Leader", o => Tem(o.OpportunityLeaderEmail)),
        (nameof(HUBOpportunity.TituloOportunidade), "Opportunity Name", o => Tem(o.TituloOportunidade)),
        (nameof(HUBOpportunity.DescricaoOportunidade), "Opportunity Description", o => Tem(o.DescricaoOportunidade)),
        (nameof(HUBOpportunity.Stage), "Stage", o => Tem(o.Stage)),
        (nameof(HUBOpportunity.Probability), "Probability (%)", o => o.Probability.HasValue),
        (nameof(HUBOpportunity.OpportunityType), "Opportunity Type", o => Tem(o.OpportunityType)),
        (nameof(HUBOpportunity.PrimaryGeography), "Primary Geography", o => Tem(o.PrimaryGeography)),
        (nameof(HUBOpportunity.ContractingCurrency), "Contracting Currency", o => Tem(o.ContractingCurrency)),
        (nameof(HUBOpportunity.ExpectedAmountBRL), "Total Global Opportunity Amount", o => o.ExpectedAmountBRL.HasValue),
        (nameof(HUBOpportunity.Recurring), "Recurring", o => Tem(o.Recurring)),
        (nameof(HUBOpportunity.ExpectedCloseDate), "Expected Close Date", o => o.ExpectedCloseDate.HasValue),
        (nameof(HUBOpportunity.OralsAnticipated), "Orals Anticipated?", o => Tem(o.OralsAnticipated)),
        (nameof(HUBOpportunity.RfpProcess), "Will there be a RFP Process?", o => Tem(o.RfpProcess)),
    ];

    private static readonly (string Campo, string Rotulo, Func<HUBOpportunitySplit, bool> Preenchido)[] ObrigatoriosSplit =
    [
        (nameof(HUBOpportunitySplit.AreAssetsInvolved), "Are Assets Involved?", s => Tem(s.AreAssetsInvolved)),
        (nameof(HUBOpportunitySplit.IncludesGrowthPlatforms), "Includes Growth Platforms (Alliance/TR)?", s => Tem(s.IncludesGrowthPlatforms)),
        (nameof(HUBOpportunitySplit.SplitLeaderEmail), "Split Leader", s => Tem(s.SplitLeaderEmail)),
        (nameof(HUBOpportunitySplit.SplitManagerEmail), "Split Manager", s => Tem(s.SplitManagerEmail)),
        (nameof(HUBOpportunitySplit.SplitAmount), "Split Amount", s => s.SplitAmount.HasValue),
        (nameof(HUBOpportunitySplit.SplitGeography), "Split Geography", s => Tem(s.SplitGeography)),
        (nameof(HUBOpportunitySplit.ClientServiceLevel1), "Client Service Level 1", s => Tem(s.ClientServiceLevel1)),
        (nameof(HUBOpportunitySplit.ClientServiceLevel2), "Client Service Level 2", s => Tem(s.ClientServiceLevel2)),
        (nameof(HUBOpportunitySplit.ClientServiceLevel3), "Client Service Level 3", s => Tem(s.ClientServiceLevel3)),
        (nameof(HUBOpportunitySplit.ClientServiceLevel4), "Client Service Level 4", s => Tem(s.ClientServiceLevel4)),
        (nameof(HUBOpportunitySplit.LocalClientServiceLevel), "Local Client Service Level", s => Tem(s.LocalClientServiceLevel)),
        (nameof(HUBOpportunitySplit.ContractingEntity), "Contracting Entity", s => Tem(s.ContractingEntity)),
        (nameof(HUBOpportunitySplit.OperatePercent), "Operate %", s => s.OperatePercent.HasValue),
    ];

    public static IReadOnlyCollection<CampoErro> CamposObrigatoriosPendentes(HUBOpportunity oportunidade)
    {
        var erros = Obrigatorios
            .Where(r => ExigidoNoFluxo(r.Campo, oportunidade) && !r.Preenchido(oportunidade))
            .Select(r => new CampoErro(r.Campo, $"O campo '{r.Rotulo}' é obrigatório para submeter a solicitação."))
            .ToList();

        if (oportunidade.Probability is < 0 or > 100)
            erros.Add(new CampoErro(nameof(HUBOpportunity.Probability), "Probability deve estar entre 0 e 100."));

        // Oportunidade já criada ou Client retention: sub-steps 2 a 5 opcionais (HUBOpportunityRules.Extras.cs)
        if (HUBEtapas.FluxoReduzido(oportunidade.TipoRequisicao, oportunidade.OportunidadeJaCriada, oportunidade.AberturaNovoEngagement))
        {
            ValidarExtra(oportunidade, erros);
            return erros;
        }

        var splits = oportunidade.Splits.OrderBy(s => s.Ordem).ToList();
        if (splits.Count == 0)
            erros.Add(new CampoErro(nameof(HUBOpportunity.Splits), "Informe pelo menos uma split."));

        for (var i = 0; i < splits.Count; i++)
        {
            var indice = i;
            erros.AddRange(ObrigatoriosSplit
                .Where(r => !r.Preenchido(splits[indice]))
                .Select(r => new CampoErro($"{nameof(HUBOpportunity.Splits)}[{indice}].{r.Campo}",
                    $"O campo '{r.Rotulo}' da split {indice + 1} é obrigatório para submeter a solicitação.")));
            ValidarSplitExtra(splits[indice], indice, erros);
        }

        // Soma das splits = total [VALIDAR] com o arquiteto
        if (splits.Count > 0 && oportunidade.ExpectedAmountBRL.HasValue && splits.All(s => s.SplitAmount.HasValue)
            && splits.Sum(s => s.SplitAmount!.Value) != oportunidade.ExpectedAmountBRL.Value)
            erros.Add(new CampoErro(nameof(HUBOpportunity.Splits), "A soma dos Split Amount deve ser igual ao Total Global Opportunity Amount."));

        ValidarExtra(oportunidade, erros);
        return erros;
    }

    private static bool Tem(string? valor) => !string.IsNullOrWhiteSpace(valor);

    static partial void ValidarSplitExtra(HUBOpportunitySplit split, int indice, List<CampoErro> erros);

    // Regras do submit entre campos (arquivo partial HUBOpportunityRules.Extras.cs)
    static partial void ValidarExtra(HUBOpportunity oportunidade, List<CampoErro> erros);
}
