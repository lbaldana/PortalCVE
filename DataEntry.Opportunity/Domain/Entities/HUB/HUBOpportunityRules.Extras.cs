using DataEntry.Opportunity.Domain.Exceptions;

namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Regras do submit entre campos (os obrigatórios simples vêm do dicionário, em HUBOpportunityRules.cs)
public static partial class HUBOpportunityRules
{
    static partial void ValidarExtra(HUBOpportunity oportunidade, List<CampoErro> erros)
    {
        ValidarDrms(oportunidade, erros);
        ValidarEngagementDoTipo(oportunidade, erros);
        ValidarReavaliacao(oportunidade, erros);
        ValidarOportunidadeJaCriada(oportunidade, erros);
        ValidarDocumento(oportunidade, erros);
        ValidarCpfsDoKyc(oportunidade, erros);
        ValidarTeamMemberRepetido(oportunidade, erros);
        if (HUBEtapas.FluxoReduzido(oportunidade.TipoRequisicao, oportunidade.OportunidadeJaCriada, oportunidade.AberturaNovoEngagement))
            return;
        ValidarDatasDoProjeto(oportunidade, erros);
        ValidarEncerramento(oportunidade, erros);
        ValidarFramework(oportunidade, erros);
        ValidarPredecessora(oportunidade, erros);
        ValidarAlliancePartner(oportunidade, erros);
        ValidarRecurring(oportunidade, erros);
        ValidarCompetidor(oportunidade, erros);
        ValidarGip(oportunidade, erros);
    }

    // Cliente no DESC, "DCCS existente?" = Não e condição marcada (validação de 25/11): quem preenche o DCCS é o Executivo, então Número, datas,
    // Analista e as descrições PT e EN (27/11: Número obrigatório exige as descrições; Link opcional) são obrigatórios no envio. Só no submit
    // (não ao a Central alterar a aba 1 de uma submetida), com a aba Independência aplicável e o DCCS não Finalizado nem N/A
    private static readonly (string Campo, string Rotulo, Func<HUBOpportunity, bool> Preenchido)[] DadosDccsDoExecutivo =
    [
        (nameof(HUBOpportunity.NumeroDCCs), "Número DCCS", o => o.NumeroDCCs.HasValue),
        (nameof(HUBOpportunity.DataInicioDCCs), "Data Início - DCCS", o => o.DataInicioDCCs.HasValue),
        (nameof(HUBOpportunity.DataFimDCCs), "Data Fim - DCCS", o => o.DataFimDCCs.HasValue),
        (nameof(HUBOpportunity.AnalistaDCCs), "Analista DCCS", o => Tem(o.AnalistaDCCs)),
        (nameof(HUBOpportunity.DescricaoOportunidadePt), "Descrição da oportunidade em português", o => Tem(o.DescricaoOportunidadePt)),
        (nameof(HUBOpportunity.DescricaoOportunidadeIngles), "Descrição da oportunidade em inglês", o => Tem(o.DescricaoOportunidadeIngles)),
    ];

    public static IReadOnlyCollection<CampoErro> DccsDoExecutivoPendentes(HUBOpportunity o)
    {
        if (!HUBIndependencia.DccsPeloExecutivo(o.ClienteConstaDesc, o.DccsExistente, o.CondicoesIndependencia)
            || HUBIndependencia.DccsEncerrado(o.StatusDccs) || !HUBEtapas.Aplicavel(HUBEtapas.Independencia, o))
            return [];
        return DadosDccsDoExecutivo.Where(c => !c.Preenchido(o))
            .Select(c => new CampoErro(c.Campo, $"O campo '{c.Rotulo}' é obrigatório para submeter a solicitação (cliente no DESC, sem DCCS existente e com condição marcada)."))
            .ToList();
    }

    // Expected Close <= Project Start <= Project End (Proposal Due só é avisada na tela)
    private static void ValidarDatasDoProjeto(HUBOpportunity o, List<CampoErro> erros)
    {
        if (o.ExpectedCloseDate.HasValue && o.ExpectedStartDate.HasValue && o.ExpectedStartDate.Value.Date < o.ExpectedCloseDate.Value.Date)
            erros.Add(new CampoErro(nameof(HUBOpportunity.ExpectedStartDate), "Project Start Date não pode ser antes da Expected Close Date."));
        if (o.ExpectedStartDate.HasValue && o.ProjectedCloseDate.HasValue && o.ProjectedCloseDate.Value.Date < o.ExpectedStartDate.Value.Date)
            erros.Add(new CampoErro(nameof(HUBOpportunity.ProjectedCloseDate), "Project End Date não pode ser antes da Project Start Date."));
    }

    // Um papel por usuário
    private static void ValidarTeamMemberRepetido(HUBOpportunity o, List<CampoErro> erros)
    {
        if (o.TeamMembers.GroupBy(m => m.UsuarioEmail.Trim(), StringComparer.OrdinalIgnoreCase).Any(g => g.Count() > 1))
            erros.Add(new CampoErro(nameof(HUBOpportunity.TeamMembers), "O mesmo usuário não pode aparecer mais de uma vez em Team Member."));
    }

    // Tag GIP exige um membro com papel Referred by
    private static void ValidarGip(HUBOpportunity o, List<CampoErro> erros)
    {
        var gip = Tem(o.TagAssignments) && System.Text.RegularExpressions.Regex.IsMatch(o.TagAssignments!, @"\bGIP\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        if (gip && !o.TeamMembers.Any(m => string.Equals(m.PapelOportunidade?.Trim(), "Referred by", StringComparison.OrdinalIgnoreCase)))
            erros.Add(new CampoErro(nameof(HUBOpportunity.TeamMembers), "Com a tag GIP, informe em Team Member um membro com o papel Referred by."));
    }

    // Campos sempre cobrados, em qualquer fluxo
    private static readonly HashSet<string> ObrigatoriosDoFluxoReduzido =
    [
        nameof(HUBOpportunity.TipoRequisicao), nameof(HUBOpportunity.UtilizarDrmsExistente),
    ];

    // Dados do Cliente: cobrados no fluxo completo, em Client retention e em Reavaliação sem novo engagement; oportunidade já criada dispensa
    private static readonly HashSet<string> DadosDoCliente =
    [
        nameof(HUBOpportunity.TipoDocumento), nameof(HUBOpportunity.Documento), nameof(HUBOpportunity.Cliente),
    ];

    private static bool ExigidoNoFluxo(string campo, HUBOpportunity o)
    {
        if (!HUBEtapas.FluxoReduzido(o.TipoRequisicao, o.OportunidadeJaCriada, o.AberturaNovoEngagement) || ObrigatoriosDoFluxoReduzido.Contains(campo))
            return true;
        return !HUBEtapas.PerguntaOportunidadeJaCriada(o.TipoRequisicao, o.AberturaNovoEngagement) && DadosDoCliente.Contains(campo);
    }

    // Reavaliação do DRMS: Abertura de novo engagement obrigatória; Não exige o número do engagement de origem
    private static void ValidarReavaliacao(HUBOpportunity o, List<CampoErro> erros)
    {
        if (!HUBEtapas.EhTipo(o.TipoRequisicao, HUBEtapas.TipoReavaliacaoDrms))
            return;
        if (!Tem(o.AberturaNovoEngagement))
            erros.Add(new CampoErro(nameof(HUBOpportunity.AberturaNovoEngagement), "O campo 'Abertura de novo engagement?' é obrigatório para submeter a solicitação (Tipo de solicitação = Reavaliação do DRMS)."));
        else if (HUBEtapas.ReavaliacaoSemNovoEngagement(o.TipoRequisicao, o.AberturaNovoEngagement) && !Tem(o.NumeroEngagementOrigem))
            erros.Add(new CampoErro(nameof(HUBOpportunity.NumeroEngagementOrigem), "Informe o Número do engagement de origem (Abertura de novo engagement? = Não)."));
    }

    // Pergunta obrigatória, exceto em Client retention e Reavaliação sem novo engagement (e opcional no Engagement filho, 24/11); Sim exige o
    // número (mesmo dado do ID Oportunidade)
    private static void ValidarOportunidadeJaCriada(HUBOpportunity o, List<CampoErro> erros)
    {
        if (!HUBEtapas.PerguntaOportunidadeJaCriada(o.TipoRequisicao, o.AberturaNovoEngagement))
            return;
        if (!Tem(o.OportunidadeJaCriada) && !HUBEtapas.JaCriadaOpcional(o.TipoRequisicao))
            erros.Add(new CampoErro(nameof(HUBOpportunity.OportunidadeJaCriada), "O campo 'A oportunidade já foi criada?' é obrigatório para submeter a solicitação."));
        else if (HUBEtapas.OportunidadeJaCriada(o.OportunidadeJaCriada) && !Tem(o.JupiterOpportunityId))
            erros.Add(new CampoErro("NumeroOportunidade", "Informe o Número da Oportunidade (A oportunidade já foi criada? = Sim)."));
    }

    // Engagement filho e Aditivo: número do engagement de origem
    private static void ValidarEngagementDoTipo(HUBOpportunity o, List<CampoErro> erros)
    {
        if (HUBEtapas.EhTipo(o.TipoRequisicao, HUBEtapas.TipoEngagementFilho) && !Tem(o.NumeroEngagementPai))
            erros.Add(new CampoErro(nameof(HUBOpportunity.NumeroEngagementPai), "Informe o Número do engagement pai (Tipo de solicitação = Engagement filho)."));
        if (HUBEtapas.EhTipo(o.TipoRequisicao, HUBEtapas.TipoAditivo) && !Tem(o.NumeroEngagementAditivo))
            erros.Add(new CampoErro(nameof(HUBOpportunity.NumeroEngagementAditivo), "Informe o Número do engagement a ser aditivado (Tipo de solicitação = Aditivo)."));
    }

    // Recurring = Yes: anos de 1 a 10 e Valor anual (o total é calculado ao gravar)
    private static void ValidarRecurring(HUBOpportunity o, List<CampoErro> erros)
    {
        if (!HUBBasicInformation.EhYes(o.Recurring))
            return;
        if (o.RecurringAnos is null or < 1 or > HUBBasicInformation.RecurringAnosMaximo)
        {
            erros.Add(new CampoErro(nameof(HUBOpportunity.RecurringAnos), "Informe o Estimated Recurring Number of Years (1 a 10; Recurring = Yes)."));
            return;
        }
        if (!o.ValorAnualRecorrente.HasValue)
            erros.Add(new CampoErro(nameof(HUBOpportunity.ValorAnualRecorrente), "Informe o Estimated Global Annual Fees (Recurring = Yes)."));
    }

    // Closed Won ou Closed Lost: Competidor obrigatório (RN-10, RN-11, RN-REL-01 a 04)
    private static void ValidarCompetidor(HUBOpportunity o, List<CampoErro> erros)
    {
        if (HUBBasicInformation.ExigeCompetidor(o.Stage) && !Tem(o.Competidor))
            erros.Add(new CampoErro(nameof(HUBOpportunity.Competidor), "Informe o Competidor (Stage Closed Won ou Closed Lost)."));
    }

    private static void ValidarPredecessora(HUBOpportunity o, List<CampoErro> erros)
    {
        if (HUBBasicInformation.ExigePredecessora(o.OpportunityType) && !Tem(o.OportunidadePredecessora))
            erros.Add(new CampoErro(nameof(HUBOpportunity.OportunidadePredecessora), "Informe a Predecessor Opportunity (Opportunity Type Renew ou Expand)."));
    }

    private static void ValidarAlliancePartner(HUBOpportunity o, List<CampoErro> erros)
    {
        if (HUBBasicInformation.ExigeAlliancePartner(o.OrigemOportunidade) && !Tem(o.AlliancePartner))
            erros.Add(new CampoErro(nameof(HUBOpportunity.AlliancePartner), "Informe o Alliance Partner (Source of Opportunity = Alliance Partner Sourced)."));
    }

    // CPF e CNPJ com dígitos verificadores; NIF livre. O tipo é reconhecido pelo começo do texto da opção.
    private static void ValidarDocumento(HUBOpportunity o, List<CampoErro> erros)
    {
        var tipo = HUBDocumento.Tipo(o.TipoDocumento);
        if (!Tem(o.Documento) || tipo is null or HUBDocumento.Nif)
            return;
        if (!HUBDocumento.Valido(tipo, o.Documento))
            erros.Add(new CampoErro(nameof(HUBOpportunity.Documento), $"Número do documento inválido para {tipo}."));
    }

    // Engagement filho (validação de 24/11): Dados Gerais que o Executivo não vê (mesma lista do dicionário, OCULTO_EXECUTIVO); no submit
    // dele não são exigidos nem conferidos. Central de Cadastro e Administrador: regras inteiras. Na submetida com o status Pendente Engagement
    // Team (26/11), o Alterar do executivo também os dispensa e os mantém como a Central gravou.
    public static readonly IReadOnlySet<string> OcultosDoExecutivoNoFilho = new HashSet<string>
    {
        nameof(HUBOpportunity.TipoDocumento), nameof(HUBOpportunity.Documento), nameof(HUBOpportunity.Cliente),
        nameof(HUBOpportunity.UtilizarDrmsExistente), nameof(HUBOpportunity.NumeroCaseDrms), nameof(HUBOpportunity.NumeroEngagementPai),
    };

    public static bool DispensaOcultosDoExecutivo(string? tipo, bool perfilHub) => !perfilHub && HUBEtapas.EhTipo(tipo, HUBEtapas.TipoEngagementFilho);

    // CPF das grades do KYC-BCK (Pesquisas adicionais e Pesquisa QSA): a regra e a mensagem do documento, no submit do rascunho, em qualquer
    // fluxo (25/11). A submetida é conferida no salvar (GravacaoOportunidade); vazio passa (a QSA cobra no salvar).
    private sealed record CpfDaLista(string? Cpf);

    private static void ValidarCpfsDoKyc(HUBOpportunity o, List<CampoErro> erros)
    {
        if (!o.PodeEditar)
            return;
        var mensagem = $"Número do documento inválido para {HUBDocumento.Cpf}.";
        var adicionais = HUBSplitColecoesJson.Ler<CpfDaLista>(o.PesquisasAdicionaisJson);
        for (var i = 0; i < adicionais.Count; i++)
            if (CpfComDigitoErrado(adicionais[i]?.Cpf))
                erros.Add(new CampoErro($"PesquisasAdicionais[{i}].Cpf", mensagem));
        var qsa = o.PesquisasQsa.OrderBy(p => p.Ordem).ToList();
        for (var i = 0; i < qsa.Count; i++)
            if (CpfComDigitoErrado(qsa[i].Cpf))
                erros.Add(new CampoErro($"{nameof(HUBOpportunity.PesquisasQsa)}[{i}].Cpf", mensagem));
    }

    private static bool CpfComDigitoErrado(string? cpf)
        => Tem(cpf) && !HUBDocumento.CpfMascarado(cpf) && !HUBDocumento.Valido(HUBDocumento.Cpf, cpf);

    // Parent e Child são excludentes; Parent exige valor e datas; Child exige a oportunidade Parent
    private static void ValidarFramework(HUBOpportunity o, List<CampoErro> erros)
    {
        var parent = HUBBasicInformation.EhYes(o.IsParentFrameworkAgreement);
        var child = HUBBasicInformation.EhYes(o.IsChildFrameworkAgreement);
        if (parent && child)
        {
            erros.Add(new CampoErro(nameof(HUBOpportunity.IsChildFrameworkAgreement), "Parent e Child não podem ser Yes ao mesmo tempo."));
            return;
        }
        if (parent)
        {
            if (!o.ExpectedFrameworkAmount.HasValue)
                erros.Add(new CampoErro(nameof(HUBOpportunity.ExpectedFrameworkAmount), "Informe o Expected Framework Amount (Parent Framework Agreement = Yes)."));
            if (!o.FrameworkStartDate.HasValue)
                erros.Add(new CampoErro(nameof(HUBOpportunity.FrameworkStartDate), "Informe a Framework Duration Start Date (Parent Framework Agreement = Yes)."));
            if (!o.FrameworkEndDate.HasValue)
                erros.Add(new CampoErro(nameof(HUBOpportunity.FrameworkEndDate), "Informe a Framework Duration End Date (Parent Framework Agreement = Yes)."));
        }
        if (child && !Tem(o.FrameworkParentOpportunity))
            erros.Add(new CampoErro(nameof(HUBOpportunity.FrameworkParentOpportunity), "Informe a Framework Parent Opportunity (Child Framework Agreement = Yes)."));
    }

    // Stage Closed: motivo (lista já carregada no banco) e comentário obrigatórios
    private static void ValidarEncerramento(HUBOpportunity o, List<CampoErro> erros)
    {
        if (!HUBBasicInformation.EhClosed(o.Stage))
            return;
        if (!Tem(o.MotivoEncerramento))
            erros.Add(new CampoErro(nameof(HUBOpportunity.MotivoEncerramento), "Informe o motivo do encerramento (Stage Closed)."));
        if (!Tem(o.ComentarioEncerramento))
            erros.Add(new CampoErro(nameof(HUBOpportunity.ComentarioEncerramento), "Informe o comentário do encerramento (Stage Closed)."));
    }

    private static void ValidarDrms(HUBOpportunity o, List<CampoErro> erros)
    {
        if (string.Equals(o.UtilizarDrmsExistente?.Trim(), HUBEtapas.DrmsExistenteSim, StringComparison.OrdinalIgnoreCase) && !Tem(o.NumeroCaseDrms))
            erros.Add(new CampoErro(nameof(HUBOpportunity.NumeroCaseDrms), "Informe o Número do DRMS: foi indicado que será utilizado um DRMS existente."));
    }
}
