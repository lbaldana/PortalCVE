using System.Reflection;

namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Aba não aplicável pela matriz (HUBEtapas.Aplicavel) e sub-steps 2 a 4 no fluxo reduzido (HUBEtapas.FluxoReduzido): quem não é HUB
// não altera os campos deles e o valor gravado fica. As splits (Split Information) ficam em HUBOpportunity.Alterar.
// A aplicabilidade é a do estado resultante do salvar: aba que passa a aplicável no mesmo salvar já aceita dados.
public static class HUBAbaNaoAplicavel
{
    private static readonly Dictionary<string, PropertyInfo> Propriedades = HUBCamposPorAba.Campos.Values.SelectMany(c => c).Concat(HUBCamposPorAba.SubStepsFluxoReduzido).Distinct()
        .ToDictionary(c => c, c => typeof(HUBOpportunity).GetProperty(c) ?? throw new InvalidOperationException($"Campo sem propriedade: {c}"));

    public static Dictionary<string, object?> Ler(HUBOpportunity o) => Propriedades.ToDictionary(p => p.Key, p => p.Value.GetValue(o));

    public static void Restaurar(HUBOpportunity o, IReadOnlyDictionary<string, object?> antes)
    {
        foreach (var (etapa, campos) in HUBCamposPorAba.Campos)
            if (!HUBEtapas.Aplicavel(etapa, o))
                foreach (var c in campos)
                    Propriedades[c].SetValue(o, antes[c]);
        if (SubStepsNaoAplicaveis(o))
            foreach (var c in HUBCamposPorAba.SubStepsFluxoReduzido)
                Propriedades[c].SetValue(o, antes[c]);
    }

    // Sub-steps 2 a 4 (Basic Information, Split Information, Opportunity Details) não aplicáveis; Related Details segue aplicável (R8-6)
    public static bool SubStepsNaoAplicaveis(HUBOpportunity o) => HUBEtapas.FluxoReduzido(o.TipoRequisicao, o.OportunidadeJaCriada, o.AberturaNovoEngagement);

    // Etapa da aba de um tipo de anexo (HUBOpportunityAnexoCategoria.Aba); null = KYC-BCK
    public static int Etapa(string? abaDoAnexo) => abaDoAnexo switch
    {
        "INDEPENDENCIA" => HUBEtapas.Independencia,
        "RISCO" => HUBEtapas.Riscos,
        "ORCAMENTO" => HUBEtapas.Orcamento,
        _ => HUBEtapas.KycBck
    };
}
