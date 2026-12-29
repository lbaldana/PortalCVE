using DataEntry.Opportunity.Domain.Exceptions;

namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Regra Finalizado das abas 2 a 5: os obrigatórios da aba são cobrados quando o HUB marca o status principal como Finalizado.
// Salvar e submeter não cobram estes campos (exceção: os dados do DCCS do Executivo, em HUBOpportunityRules.DccsDoExecutivoPendentes).
// Aba não aplicável não é cobrada. Os asteriscos da tela vêm do dicionário
// (coluna "Obrigatório ao finalizar"); esta lista é a regra e precisa acompanhar o dicionário.
public static class HUBFinalizacao
{
    public sealed record Exigencia(string Campo, string Rotulo, Func<HUBOpportunity, bool> Preenchido, Func<HUBOpportunity, bool>? Quando = null);

    // Anexo exigido: código da categoria; "ou não aplicável" aceita a marcação do HUB (BCK e QSA)
    public sealed record AnexoExigido(string Codigo, string Rotulo, bool AceitaNaoAplicavel, Func<HUBOpportunity, bool>? Quando = null);

    public sealed record Regra(string StatusPrincipal, string Sigla, IReadOnlyList<Exigencia> Campos, IReadOnlyList<AnexoExigido> Anexos);

    private static bool Tem(string? v) => !string.IsNullOrWhiteSpace(v);

    private static bool NaoEhFilho(HUBOpportunity o) => !HUBEtapas.EhTipo(o.TipoRequisicao, HUBEtapas.TipoEngagementFilho);

    public static readonly IReadOnlyDictionary<int, Regra> PorEtapa = new Dictionary<int, Regra>
    {
        [HUBEtapas.KycBck] = new(nameof(HUBOpportunity.StatusBck), "BCK",
        [
            new(nameof(HUBOpportunity.SolicitacaoBCK), "Número da solicitação BCK", o => Tem(o.SolicitacaoBCK)),
            new(nameof(HUBOpportunity.DataInicio), "Data da solicitação", o => o.DataInicio.HasValue),
            new(nameof(HUBOpportunity.DataFim), "Data de conclusão do BCK", o => o.DataFim.HasValue),
            new(nameof(HUBOpportunity.AnalistaResponsavel), "Analista responsável", o => Tem(o.AnalistaResponsavel)),
        ],
        [new("BCK_BCKS", "BCK", true), new("BCK_QSA_EMPRESAS", "QSA", true)]),

        [HUBEtapas.Independencia] = new(nameof(HUBOpportunity.StatusDccs), "DCCS",
        [
            new(nameof(HUBOpportunity.StatusDesc), "DESC", o => Tem(o.StatusDesc)),
            new(nameof(HUBOpportunity.StatusSrm), "SRM", o => Tem(o.StatusSrm)),
            new(nameof(HUBOpportunity.CondicoesIndependencia), "Alguma das condições abaixo se aplica à oportunidade/serviço proposto?", o => Tem(o.CondicoesIndependencia)),
            new(nameof(HUBOpportunity.ClienteConstaDesc), "Cliente consta no DESC?", o => o.ClienteConstaDesc.HasValue),
            // Com condição marcada (exceto Nenhuma), o DCCS é obrigatório; "DCCS existente?" = Sim também exige o Número DCCS (17/11)
            new(nameof(HUBOpportunity.NumeroDCCs), "Número DCCS", o => o.NumeroDCCs.HasValue,
                o => HUBIndependencia.ExigeNumero(o.CondicoesIndependencia, o.DccsExistente)),
            new(nameof(HUBOpportunity.DataInicioDCCs), "Data Início - DCCS", o => o.DataInicioDCCs.HasValue, o => HUBIndependencia.ExigeDccs(o.CondicoesIndependencia)),
            new(nameof(HUBOpportunity.DataFimDCCs), "Data Fim - DCCS", o => o.DataFimDCCs.HasValue, o => HUBIndependencia.ExigeDccs(o.CondicoesIndependencia)),
            new(nameof(HUBOpportunity.AnalistaDCCs), "Analista DCCS", o => Tem(o.AnalistaDCCs), o => HUBIndependencia.ExigeDccs(o.CondicoesIndependencia)),
            // Link do DCCS (27/11): editável, não obrigatório
            // Descrições PT e EN: "DCCS existente?" = Não fora do DESC (17/11) e sempre que o Número DCCS for obrigatório (27/11)
            new(nameof(HUBOpportunity.DescricaoOportunidadePt), "Descrição da oportunidade em português", o => Tem(o.DescricaoOportunidadePt),
                o => HUBIndependencia.ExigeDescricoes(o.ClienteConstaDesc, o.DccsExistente, o.CondicoesIndependencia)),
            new(nameof(HUBOpportunity.DescricaoOportunidadeIngles), "Descrição da oportunidade em inglês", o => Tem(o.DescricaoOportunidadeIngles),
                o => HUBIndependencia.ExigeDescricoes(o.ClienteConstaDesc, o.DccsExistente, o.CondicoesIndependencia)),
        ],
        [new("IND_DCCS_RESULTADO", "DCCS - Resultado", false, o => HUBIndependencia.DccsSim(o.DccsExistente))]),

        [HUBEtapas.Riscos] = new(nameof(HUBOpportunity.StatusDrms), "DRMS",
        [
            new(nameof(HUBOpportunity.StatusPmr), "PMR", o => Tem(o.StatusPmr)),
            new(nameof(HUBOpportunity.RiscoCliente), "Risco do cliente", o => Tem(o.RiscoCliente)),
            new(nameof(HUBOpportunity.RiscoTrabalho), "Risco do trabalho", o => Tem(o.RiscoTrabalho)),
            // DRMS existente nos tipos em que Riscos segue aplicável (Aditivo e Engagement filho): só finaliza com a Validação do HUB respondida
            new(nameof(HUBOpportunity.ValidacaoDrmsHub), "Validação do HUB (Aprovado ou Reprovado)",
                o => !HUBEtapas.AguardaVinculoDrms(o.UtilizarDrmsExistente, o.ValidacaoDrmsHub),
                o => string.Equals(o.UtilizarDrmsExistente?.Trim(), HUBEtapas.DrmsExistenteSim, StringComparison.OrdinalIgnoreCase)),
        ],
        [new("RSC_PMR", "PMR", false, o => HUBRiscos.ExigePmr(o.Riscofinal))]),

        [HUBEtapas.Orcamento] = new(nameof(HUBOpportunity.StatusEngagement), "Engagement",
        [
            new(nameof(HUBOpportunity.ReembolsoDespesas), "Reembolso das despesas", o => Tem(o.ReembolsoDespesas)),
        ],
        // Engagement filho (27/11): Proposta Final e Aceite do cliente opcionais (valem os do engagement pai)
        [new("ORC_PROPOSTA_FINAL", "Proposta Final", false, NaoEhFilho), new("ORC_ACEITE_CLIENTE", "Aceite do cliente", false, NaoEhFilho)]),
    };

    public static string? Status(HUBOpportunity o, int etapa) => etapa switch
    {
        HUBEtapas.KycBck => o.StatusBck,
        HUBEtapas.Independencia => o.StatusDccs,
        HUBEtapas.Riscos => o.StatusDrms,
        HUBEtapas.Orcamento => o.StatusEngagement,
        _ => null
    };

    // Pendências da etapa. anexados/naoAplicaveis: códigos das categorias; ativos: categorias ativas no ambiente (inativa não é cobrada).
    public static List<CampoErro> Pendencias(int etapa, HUBOpportunity o, IReadOnlySet<string> ativos, IReadOnlySet<string> anexados, IReadOnlySet<string> naoAplicaveis)
    {
        var regra = PorEtapa[etapa];
        var erros = regra.Campos
            .Where(c => (c.Quando is null || c.Quando(o)) && !c.Preenchido(o))
            .Select(c => new CampoErro(c.Campo, $"'{c.Rotulo}' é obrigatório para finalizar o {regra.Sigla}."))
            .ToList();
        erros.AddRange(regra.Anexos
            .Where(a => ativos.Contains(a.Codigo) && (a.Quando is null || a.Quando(o)) && !anexados.Contains(a.Codigo) && !(a.AceitaNaoAplicavel && naoAplicaveis.Contains(a.Codigo)))
            .Select(a => new CampoErro("Anexos", $"Anexo '{a.Rotulo}' é obrigatório para finalizar o {regra.Sigla}{(a.AceitaNaoAplicavel ? " (anexe ou marque como não aplicável)" : "")}.")));
        return erros;
    }
}
