namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Campos que só o perfil HUB (Central de Cadastro e Administrador) grava. Para os demais perfis a API mantém o valor salvo.
// Lista única usada pela entidade (HUBOpportunity.Alterar); a tela só reflete (data-perfil-edicao="central").
public static class HUBCamposRestritos
{
    public static readonly IReadOnlyList<(string Campo, Func<HUBOpportunity, string?> Ler, Action<HUBOpportunity, string?> Gravar)> Campos =
    [
        (nameof(HUBOpportunity.AnalistaAtendimentoNome), o => o.AnalistaAtendimentoNome, (o, v) => o.AnalistaAtendimentoNome = v),
        (nameof(HUBOpportunity.AnalistaAtendimentoEmail), o => o.AnalistaAtendimentoEmail, (o, v) => o.AnalistaAtendimentoEmail = v),
        (nameof(HUBOpportunity.StatusAtendimento), o => o.StatusAtendimento, (o, v) => o.StatusAtendimento = v),
        (nameof(HUBOpportunity.ValidacaoDrmsHub), o => o.ValidacaoDrmsHub, (o, v) => o.ValidacaoDrmsHub = v),
        (nameof(HUBOpportunity.StatusCriacaoOportunidade), o => o.StatusCriacaoOportunidade, (o, v) => o.StatusCriacaoOportunidade = v),
        (nameof(HUBOpportunity.StatusTextoBck), o => o.StatusTextoBck, (o, v) => o.StatusTextoBck = v),
        (nameof(HUBOpportunity.StatusTextoIndependencia), o => o.StatusTextoIndependencia, (o, v) => o.StatusTextoIndependencia = v),
        (nameof(HUBOpportunity.StatusTextoRisco), o => o.StatusTextoRisco, (o, v) => o.StatusTextoRisco = v),
        (nameof(HUBOpportunity.StatusTextoOrcamento), o => o.StatusTextoOrcamento, (o, v) => o.StatusTextoOrcamento = v),
        (nameof(HUBOpportunity.StatusBck), o => o.StatusBck, (o, v) => o.StatusBck = v),
        (nameof(HUBOpportunity.StatusDesc), o => o.StatusDesc, (o, v) => o.StatusDesc = v),
        (nameof(HUBOpportunity.StatusSrm), o => o.StatusSrm, (o, v) => o.StatusSrm = v),
        (nameof(HUBOpportunity.StatusDccs), o => o.StatusDccs, (o, v) => o.StatusDccs = v),
        (nameof(HUBOpportunity.StatusPmr), o => o.StatusPmr, (o, v) => o.StatusPmr = v),
        (nameof(HUBOpportunity.StatusDrms), o => o.StatusDrms, (o, v) => o.StatusDrms = v),
        (nameof(HUBOpportunity.StatusProposta), o => o.StatusProposta, (o, v) => o.StatusProposta = v),
        (nameof(HUBOpportunity.StatusPaf), o => o.StatusPaf, (o, v) => o.StatusPaf = v),
        (nameof(HUBOpportunity.StatusEngagement), o => o.StatusEngagement, (o, v) => o.StatusEngagement = v),
        (nameof(HUBOpportunity.ResponsavelCelula), o => o.ResponsavelCelula, (o, v) => o.ResponsavelCelula = v),
        (nameof(HUBOpportunity.ResponsavelCSC), o => o.ResponsavelCSC, (o, v) => o.ResponsavelCSC = v),
        (nameof(HUBOpportunity.NumeroEngagementCriado), o => o.NumeroEngagementCriado, (o, v) => o.NumeroEngagementCriado = v),
        // Dados da solicitação BCK: preenchimento manual do HUB até a automação
        (nameof(HUBOpportunity.SolicitacaoBCK), o => o.SolicitacaoBCK, (o, v) => o.SolicitacaoBCK = v),
        (nameof(HUBOpportunity.AnalistaResponsavel), o => o.AnalistaResponsavel, (o, v) => o.AnalistaResponsavel = v),
        (nameof(HUBOpportunity.DataInicio), o => Data(o.DataInicio), (o, v) => o.DataInicio = Data(v)),
        (nameof(HUBOpportunity.DataFim), o => Data(o.DataFim), (o, v) => o.DataFim = Data(v)),
        // Independência: Ação a ser tomada (consulta do Desk) e Dados DCCS, preenchidos pelo HUB
        (nameof(HUBOpportunity.AcaoASerTomada), o => o.AcaoASerTomada, (o, v) => o.AcaoASerTomada = v),
        // "DCCS existente?" (24/11): liberada, exceto quando gravada Não com o Número DCCS gravado. Antes do Número, que lê a resposta restaurada
        (nameof(HUBOpportunity.DccsExistente), o => o.DccsExistente, (o, v) => o.DccsExistente = v),
        (nameof(HUBOpportunity.NumeroDCCs), o => o.NumeroDCCs?.ToString(System.Globalization.CultureInfo.InvariantCulture),
            (o, v) => o.NumeroDCCs = v is null ? null : long.Parse(v, System.Globalization.CultureInfo.InvariantCulture)),
        (nameof(HUBOpportunity.DataInicioDCCs), o => Data(o.DataInicioDCCs), (o, v) => o.DataInicioDCCs = Data(v)),
        (nameof(HUBOpportunity.DataFimDCCs), o => Data(o.DataFimDCCs), (o, v) => o.DataFimDCCs = Data(v)),
        (nameof(HUBOpportunity.AnalistaDCCs), o => o.AnalistaDCCs, (o, v) => o.AnalistaDCCs = v),
        // Link do DCCS: só a Central (24/11), salvo o estado do cliente no DESC (LiberadoParaTodos, 25/11)
        (nameof(HUBOpportunity.LinkDccs), o => o.LinkDccs, (o, v) => o.LinkDccs = v),
        // Risco-DRMS: comentário da validação do DRMS existente
        (nameof(HUBOpportunity.ComentarioValidacaoDrms), o => o.ComentarioValidacaoDrms, (o, v) => o.ComentarioValidacaoDrms = v),
        // Risco-DRMS: Dados do DRMS, preenchidos pela Central (homologação de 16/11)
        (nameof(HUBOpportunity.NumeroDMRs), o => o.NumeroDMRs?.ToString(System.Globalization.CultureInfo.InvariantCulture),
            (o, v) => o.NumeroDMRs = v is null ? null : long.Parse(v, System.Globalization.CultureInfo.InvariantCulture)),
        (nameof(HUBOpportunity.DataInicioDRMs), o => Data(o.DataInicioDRMs), (o, v) => o.DataInicioDRMs = Data(v)),
        (nameof(HUBOpportunity.DataFimDRMs), o => Data(o.DataFimDRMs), (o, v) => o.DataFimDRMs = Data(v)),
        (nameof(HUBOpportunity.ReservadoTextoDRMs), o => o.ReservadoTextoDRMs, (o, v) => o.ReservadoTextoDRMs = v),
        // Case continuance e Número do DRMS anterior: também o Executivo (homologação de 27/11)
    ];

    public static string?[] Ler(HUBOpportunity o) => Campos.Select(c => c.Ler(o)).ToArray();

    private static string? Data(DateTime? valor) => valor?.ToString("o", System.Globalization.CultureInfo.InvariantCulture);

    private static DateTime? Data(string? valor) => valor is null ? null
        : DateTime.Parse(valor, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.RoundtripKind);

    public static void Restaurar(HUBOpportunity o, string?[] valores)
    {
        for (var i = 0; i < Campos.Count; i++)
            if (!LiberadoParaTodos(Campos[i].Campo, o, valores))
                Campos[i].Gravar(o, valores[i]);
    }

    // Número DCCS (18/11): com "DCCS existente?" = Sim neste salvar, o Executivo informa o número, até a Central marcar o DCCS como
    // Finalizado ou N/A. Com Não ou sem resposta continua só da Central; trocar a resposta não apaga o gravado. A resposta (24/11): gravada
    // Não com o Número DCCS gravado, só a Central troca (sem registro de quem gravou o número, vale também para o número do Executivo).
    // Cliente no DESC, "DCCS existente?" = Não e condição marcada neste salvar (25/11): o Executivo edita os cinco dados do DCCS até a Central
    // marcar o DCCS como Finalizado ou N/A, sem apagar um valor gravado (vazio enviado sobre valor gravado: a API mantém o gravado). Fora desse
    // estado o campo volta a ser só da Central e o gravado fica.
    private static readonly string[] DadosDccs =
    [
        nameof(HUBOpportunity.NumeroDCCs), nameof(HUBOpportunity.DataInicioDCCs), nameof(HUBOpportunity.DataFimDCCs),
        nameof(HUBOpportunity.AnalistaDCCs), nameof(HUBOpportunity.LinkDccs),
    ];

    private static bool LiberadoParaTodos(string campo, HUBOpportunity o, string?[] valores)
    {
        if (campo == nameof(HUBOpportunity.DccsExistente))
            return !(HUBIndependencia.DccsNao(valores[Indice(nameof(HUBOpportunity.DccsExistente))]) && valores[Indice(nameof(HUBOpportunity.NumeroDCCs))] is not null);
        if (DadosDccs.Contains(campo) && HUBIndependencia.DccsPeloExecutivo(o.ClienteConstaDesc, o.DccsExistente, o.CondicoesIndependencia))
            return !DccsEncerrado(valores) && (!string.IsNullOrWhiteSpace(Campos[Indice(campo)].Ler(o)) || string.IsNullOrWhiteSpace(valores[Indice(campo)]));
        if (campo != nameof(HUBOpportunity.NumeroDCCs) || !HUBIndependencia.DccsSim(o.DccsExistente))
            return false;
        return !DccsEncerrado(valores);
    }

    private static bool DccsEncerrado(string?[] valores)
        => HUBIndependencia.DccsEncerrado(valores[Indice(nameof(HUBOpportunity.StatusDccs))]);

    private static int Indice(string campo)
    {
        for (var i = 0; i < Campos.Count; i++)
            if (Campos[i].Campo == campo)
                return i;
        throw new InvalidOperationException(campo);
    }
}
