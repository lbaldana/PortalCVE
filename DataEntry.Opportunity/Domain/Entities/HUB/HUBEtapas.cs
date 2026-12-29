using System.Linq.Expressions;
using DataEntry.Opportunity.Domain.Enums.HUB;

namespace DataEntry.Opportunity.Domain.Entities.HUB;

public sealed record StatusEtapa(int Codigo, string Etapa, string Situacao, string Detalhe, bool Atual);

// Etapas do fluxo e status de cada aba. As opções seguem a ordem das listas (MUD-85 e MUD-87).
public static class HUBEtapas
{
    public const int DadosOportunidade = 0, KycBck = 1, Independencia = 2, Riscos = 3, Orcamento = 4, Concluida = 5;

    public static readonly IReadOnlyDictionary<int, string> Nomes = new Dictionary<int, string>
    {
        [DadosOportunidade] = "Dados para Oportunidade",
        [KycBck] = "KYC-BCK",
        [Independencia] = "Independência & Conflitos",
        [Riscos] = "Riscos",
        [Orcamento] = "PAF-Engagement",
        [Concluida] = "Concluída"
    };

    public static readonly IReadOnlyDictionary<string, string[]> Opcoes = new Dictionary<string, string[]>
    {
        [nameof(HUBOpportunity.StatusAtendimento)] = [AtendimentoAguardando, AtendimentoEmAndamento, "Suspensa", "Cancelada", "Concluída", AtendimentoPendenteEngagementTeam],
        [nameof(HUBOpportunity.ValidacaoDrmsHub)] = [ValidacaoDrmsAprovado, ValidacaoDrmsReprovado],
        [nameof(HUBOpportunity.StatusCriacaoOportunidade)] = [StatusCriacaoInicial, "Hub", "Gerente", "Emissão", StatusCriacaoFinalizado, NaoAplicavel],
        [nameof(HUBOpportunity.StatusBck)] = ["Inicial", "Hub", "Gerente", "Emissão", "Finalizado", "N/A"],
        [nameof(HUBOpportunity.StatusDesc)] = ["Inicial", "Hub", "Gerente", "Emissão", "Finalizado", "N/A"],
        [nameof(HUBOpportunity.StatusSrm)] = ["Inicial", "Hub", "Gerente", "LCSP", "Finalizado", "N/A"],
        [nameof(HUBOpportunity.StatusDccs)] = ["Inicial", "Hub", "Gerente", "Emissão", "Rework", "Finalizado", "N/A"],
        [nameof(HUBOpportunity.StatusPmr)] = ["Inicial", "Hub", "Gerente", "Emissão", "Finalizado", "N/A"],
        [nameof(HUBOpportunity.StatusDrms)] = ["Inicial", "Hub", "Gerente", "Case Ativo", "Erro DRMS", "Draft proposta", "Draft PAF", "QRM", "Sócio", "Rework", "Finalizado", "N/A"],
        [nameof(HUBOpportunity.StatusProposta)] = ["Inicial", "Hub", "Gerente", "Finalizado", "N/A"],
        [nameof(HUBOpportunity.StatusPaf)] = ["Inicial", "Hub", "Gerente", "Sócio", "Finalizado", "N/A"],
        [nameof(HUBOpportunity.StatusEngagement)] = ["Inicial", "Hub", "Gerente", "Sócio", "Finalizado", "N/A"],
    };

    // Status de cada aba, na ordem da aba
    public static readonly IReadOnlyDictionary<int, string[]> StatusDaAba = new Dictionary<int, string[]>
    {
        [KycBck] = [nameof(HUBOpportunity.StatusBck)],
        [Independencia] = [nameof(HUBOpportunity.StatusDesc), nameof(HUBOpportunity.StatusSrm), nameof(HUBOpportunity.StatusDccs)],
        [Riscos] = [nameof(HUBOpportunity.StatusPmr), nameof(HUBOpportunity.StatusDrms)],
        [Orcamento] = [nameof(HUBOpportunity.StatusProposta), nameof(HUBOpportunity.StatusPaf), nameof(HUBOpportunity.StatusEngagement)],
    };

    public const string DrmsExistenteSim = "Sim";

    public const string StatusCriacaoInicial = "Inicial", StatusCriacaoFinalizado = "Finalizado";

    // Status da solicitação (atendimento do HUB): só informativo, não trava nada
    public const string AtendimentoAguardando = "Aguardando atendimento", AtendimentoEmAndamento = "Em atendimento";

    // Devolvida ao Engagement Team (MUD-130, última da lista): o Executivo altera o que a Central pediu e registra nos Comentários; só a
    // Central muda o status
    public const string AtendimentoPendenteEngagementTeam = "Pendente Engagement Team";

    // Validação do HUB para DRMS existente (aba Dados para Oportunidade, desde 16/11). Vazio = aguardando a validação.
    // Valores antigos: "Vinculado" (MUD-111) vale como Aprovado; "Pendente" vale como vazio (a MUD-120 converte os dois).
    public const string ValidacaoDrmsAprovado = "Aprovado", ValidacaoDrmsReprovado = "Reprovado", ValidacaoDrmsVinculadoAntigo = "Vinculado";

    // Tipos de solicitação com regra própria. Tipo vazio ou valor antigo segue o fluxo completo.
    public const string TipoClientRetention = "Client retention", TipoReavaliacaoDrms = "Reavaliação do DRMS", TipoEngagementFilho = "Engagement filho", TipoAditivo = "Aditivo";

    // Tipo diferencia maiúsculas: valores antigos parecidos ("Client Retention", "Engagement Filho") seguem o fluxo completo
    public static bool EhTipo(string? tipo, string esperado) => string.Equals(tipo?.Trim(), esperado, StringComparison.Ordinal);

    private static bool Igual(string? valor, string esperado) => string.Equals(valor?.Trim(), esperado, StringComparison.OrdinalIgnoreCase);

    public static bool EhClientRetention(string? tipo) => EhTipo(tipo, TipoClientRetention);

    public const string SimTexto = "Sim", NaoTexto = "Não";

    public static bool OportunidadeJaCriada(string? resposta) => Igual(resposta, SimTexto);

    // Reavaliação do DRMS sem abertura de novo engagement: só Dados para Oportunidade e Riscos
    public static bool ReavaliacaoSemNovoEngagement(string? tipo, string? abertura) => EhTipo(tipo, TipoReavaliacaoDrms) && Igual(abertura, NaoTexto);

    // Pergunta "A oportunidade já foi criada?": não existe em Client retention nem em Reavaliação sem novo engagement
    public static bool PerguntaOportunidadeJaCriada(string? tipo, string? abertura) => !EhClientRetention(tipo) && !ReavaliacaoSemNovoEngagement(tipo, abertura);

    // Fluxo reduzido (sub-steps 2 a 5 não aplicáveis): sem a pergunta acima ou oportunidade já criada
    public static bool FluxoReduzido(string? tipo, string? oportunidadeJaCriada, string? abertura = null)
        => !PerguntaOportunidadeJaCriada(tipo, abertura) || OportunidadeJaCriada(oportunidadeJaCriada);

    // Status da criação da oportunidade automático = Não aplicável
    public static bool StatusCriacaoNaoAplicavel(string? tipo, string? abertura) => !PerguntaOportunidadeJaCriada(tipo, abertura);

    // Engagement filho (24/11): a Central cria a oportunidade do filho; a pergunta "A oportunidade já foi criada?" fica opcional e a tela só a
    // mostra quando já foi respondida Sim. Sem resposta, o filho segue o fluxo completo (sem mudar o fluxo reduzido nem o status da criação).
    public static bool JaCriadaOpcional(string? tipo) => EhTipo(tipo, TipoEngagementFilho);

    // Engagement filho e Aditivo (24/11): Opportunity Type é sempre Expand (gravado no rascunho; a submetida mantém o valor gravado)
    public const string OpportunityTypeExpand = "Expand";
    public static bool OpportunityTypeSempreExpand(string? tipo) => EhTipo(tipo, TipoEngagementFilho) || EhTipo(tipo, TipoAditivo);

    // Ponto único de "etapa aplicável": etapa atual, faróis, listagem e regra Finalizado. Espelho na tela: hub-form.js (aplicabilidade).
    // Tipo vazio ou antigo tem todas as etapas.
    //  KYC-BCK: não com Reavaliação sem novo engagement ou DRMS existente (exceto Validação do HUB Reprovado e os tipos Aditivo e Engagement
    //  filho, em que o escopo pode mudar e as avaliações continuam aplicáveis, 12/11)
    //  Independência: idem e Client retention
    //  Riscos: não com DRMS existente, com as mesmas exceções (16/11: aguardando ou Aprovado, Riscos é Não aplicável)
    //  Orçamento: não com Client retention ou Reavaliação sem resposta Sim (Reavaliação antiga, sem resposta, segue sem Orçamento); a
    //  Validação do HUB não muda o Orçamento
    public static bool DrmsDesliga(int etapa, string? tipo, string? utilizarDrmsExistente, string? validacaoDrms)
        => etapa is KycBck or Independencia or Riscos && Igual(utilizarDrmsExistente, DrmsExistenteSim) && !Igual(validacaoDrms, ValidacaoDrmsReprovado)
           && !EhTipo(tipo, TipoAditivo) && !EhTipo(tipo, TipoEngagementFilho);

    public static bool TipoPermite(int etapa, string? tipo, string? abertura = null) => etapa switch
    {
        KycBck => !ReavaliacaoSemNovoEngagement(tipo, abertura),
        Independencia => !EhClientRetention(tipo) && !ReavaliacaoSemNovoEngagement(tipo, abertura),
        Orcamento => !EhClientRetention(tipo) && !(EhTipo(tipo, TipoReavaliacaoDrms) && !Igual(abertura, SimTexto)),
        _ => true
    };

    public static bool Aplicavel(int etapa, string? tipo, string? utilizarDrmsExistente, string? validacaoDrms, string? abertura = null)
        => TipoPermite(etapa, tipo, abertura) && !DrmsDesliga(etapa, tipo, utilizarDrmsExistente, validacaoDrms);

    public static bool Aplicavel(int etapa, HUBOpportunity o)
        => Aplicavel(etapa, o.TipoRequisicao, o.UtilizarDrmsExistente, o.ValidacaoDrmsHub, o.AberturaNovoEngagement);

    // DRMS existente sem a Validação do HUB: a etapa fica em Riscos (mesmo Não aplicável) e não passa para Orçamento
    public static bool AguardaVinculoDrms(string? utilizarDrmsExistente, string? validacaoDrms)
        => Igual(utilizarDrmsExistente, DrmsExistenteSim)
           && !(Igual(validacaoDrms, ValidacaoDrmsAprovado) || Igual(validacaoDrms, ValidacaoDrmsVinculadoAntigo) || Igual(validacaoDrms, ValidacaoDrmsReprovado));

    public const string AguardandoValidacaoHub = "Aguardando a validação do HUB";

    // Valores antigos da validação (antes da MUD-120): Vinculado vale Aprovado; Pendente vale vazio (aguardando)
    public const string ValidacaoDrmsPendenteAntigo = "Pendente";

    public static bool ValidacaoDrmsAntiga(string? valor) => Igual(valor, ValidacaoDrmsVinculadoAntigo) || Igual(valor, ValidacaoDrmsPendenteAntigo);

    public static string? NormalizarValidacaoDrms(string? valor)
        => Igual(valor, ValidacaoDrmsVinculadoAntigo) ? ValidacaoDrmsAprovado : Igual(valor, ValidacaoDrmsPendenteAntigo) ? null : valor;

    // Etapa atual: primeira aba aplicável com algum status diferente de Finalizado e N/A (vazio conta como pendente).
    // Rascunho sem nenhum status preenchido: Dados para Oportunidade; depois do submit essa etapa está concluída.
    // Etapas não aplicáveis (Aplicavel) são puladas; Riscos com DRMS existente sem a Validação do HUB continua pendente.
    // Expressão única: usada no filtro (SQL) e na coluna da listagem.
    // compararTipo: o repositório aplica collation que diferencia maiúsculas (a do banco não diferencia)
    public static Expression<Func<HUBOpportunity, int>> MontarCodigo(Func<Expression, Expression>? compararTipo = null)
    {
        var o = Expression.Parameter(typeof(HUBOpportunity), "o");
        Expression Campo(string nome) => nome == nameof(HUBOpportunity.TipoRequisicao) && compararTipo is not null
            ? compararTipo(Expression.Property(o, nome))
            : Expression.Property(o, nome);
        Expression Igual(string nome, string valor) => Expression.Equal(Campo(nome), Expression.Constant(valor, typeof(string)));
        Expression Diferente(string nome, string valor) => Expression.NotEqual(Campo(nome), Expression.Constant(valor, typeof(string)));

        Expression Ou(params Expression[] e) => e.Aggregate(Expression.OrElse);
        Expression E(params Expression[] e) => e.Aggregate(Expression.AndAlso);
        var reavaliacao = Igual(nameof(HUBOpportunity.TipoRequisicao), TipoReavaliacaoDrms);
        var clientRetention = Igual(nameof(HUBOpportunity.TipoRequisicao), TipoClientRetention);
        var reavaliacaoNao = E(reavaliacao, Igual(nameof(HUBOpportunity.AberturaNovoEngagement), NaoTexto));
        var drmsSim = Igual(nameof(HUBOpportunity.UtilizarDrmsExistente), DrmsExistenteSim);
        // Tipo nulo conta como vazio (COALESCE): só Aditivo e Engagement filho, com a mesma comparação do tipo, ficam fora do desligamento
        var tipoOuVazio = Expression.Coalesce(Campo(nameof(HUBOpportunity.TipoRequisicao)), Expression.Constant(string.Empty, typeof(string)));
        var tipoMantemAvaliacoes = Expression.OrElse(Expression.Equal(tipoOuVazio, Expression.Constant(TipoAditivo, typeof(string))),
            Expression.Equal(tipoOuVazio, Expression.Constant(TipoEngagementFilho, typeof(string))));
        var drmsDesliga = E(drmsSim, Diferente(nameof(HUBOpportunity.ValidacaoDrmsHub), ValidacaoDrmsReprovado), Expression.Not(tipoMantemAvaliacoes));
        var naoAplicavel = new Dictionary<int, Expression>
        {
            [KycBck] = Ou(reavaliacaoNao, drmsDesliga),
            [Independencia] = Ou(clientRetention, reavaliacaoNao, drmsDesliga),
            [Riscos] = drmsDesliga,
            [Orcamento] = Ou(clientRetention, E(reavaliacao, Diferente(nameof(HUBOpportunity.AberturaNovoEngagement), SimTexto))),
        };
        // DRMS existente sem a Validação do HUB (Aprovado, Vinculado antigo ou Reprovado): a etapa fica em Riscos, mesmo Não aplicável
        var aguardaVinculo = E(drmsSim, Diferente(nameof(HUBOpportunity.ValidacaoDrmsHub), ValidacaoDrmsAprovado),
            Diferente(nameof(HUBOpportunity.ValidacaoDrmsHub), ValidacaoDrmsVinculadoAntigo), Diferente(nameof(HUBOpportunity.ValidacaoDrmsHub), ValidacaoDrmsReprovado));

        var codigo = (Expression)Expression.Constant(Concluida);
        foreach (var etapa in StatusDaAba.Keys.OrderByDescending(k => k))
        {
            var concluida = StatusDaAba[etapa]
                .Select(s => (Expression)Expression.OrElse(Igual(s, "Finalizado"), Igual(s, "N/A")))
                .Aggregate(Expression.AndAlso);
            Expression pendente = Expression.Not(concluida);
            if (naoAplicavel.TryGetValue(etapa, out var na))
                pendente = Expression.AndAlso(Expression.Not(na), pendente);
            if (etapa == Riscos)
                pendente = Expression.OrElse(pendente, aguardaVinculo);
            codigo = Expression.Condition(pendente, Expression.Constant(etapa), codigo);
        }

        var rascunhoSemStatus = StatusDaAba.Values.SelectMany(s => s)
            .Select(s => (Expression)Expression.Equal(Campo(s), Expression.Constant(null, typeof(string))))
            .Aggregate((Expression)Expression.Equal(Campo(nameof(HUBOpportunity.StatusSolicitacao)), Expression.Constant((int)HUBOpportunityStatusEnum.Rascunho)), Expression.AndAlso);

        return Expression.Lambda<Func<HUBOpportunity, int>>(Expression.Condition(rascunhoSemStatus, Expression.Constant(DadosOportunidade), codigo), o);
    }

    // "<Aba>: <status mais atrasado da aba>", entre os status ainda pendentes; vazio é o mais atrasado ("Não iniciado").
    // Riscos Não aplicável por DRMS existente sem a Validação do HUB: "Riscos: Aguardando a validação do HUB".
    public static string Descricao(int codigo, IReadOnlyDictionary<string, string?> status, string? tipo, string? utilizarDrmsExistente, string? validacaoDrms, string? abertura = null)
        => codigo == Riscos && AguardaVinculoDrms(utilizarDrmsExistente, validacaoDrms)
           && (!Aplicavel(Riscos, tipo, utilizarDrmsExistente, validacaoDrms, abertura) || StatusDaAba[Riscos].All(c => Concluido(status.TryGetValue(c, out var v) ? v : null)))
            ? $"{Nomes[Riscos]}: {AguardandoValidacaoHub}"
            : Descricao(codigo, status);

    public static string Descricao(int codigo, IReadOnlyDictionary<string, string?> status)
    {
        var nome = Nomes.TryGetValue(codigo, out var n) ? n : codigo.ToString();
        if (!StatusDaAba.TryGetValue(codigo, out var campos))
            return nome;

        var atrasado = campos
            .Select(c => (Campo: c, Valor: status.TryGetValue(c, out var v) ? v : null))
            .Where(x => !Concluido(x.Valor))
            .OrderBy(x => Posicao(x.Campo, x.Valor))
            .Select(x => x.Valor)
            .FirstOrDefault();
        return $"{nome}: {(string.IsNullOrWhiteSpace(atrasado) ? "Não iniciado" : atrasado)}";
    }

    public const string SituacaoConcluida = "Concluída", EmAndamento = "Em andamento", NaoIniciado = "Não iniciado", NaoAplicavel = "Não aplicável";

    private static readonly IReadOnlyDictionary<string, string> Siglas = new Dictionary<string, string>
    {
        [nameof(HUBOpportunity.StatusBck)] = "BCK", [nameof(HUBOpportunity.StatusDesc)] = "DESC", [nameof(HUBOpportunity.StatusSrm)] = "SRM",
        [nameof(HUBOpportunity.StatusDccs)] = "DCCS", [nameof(HUBOpportunity.StatusPmr)] = "PMR", [nameof(HUBOpportunity.StatusDrms)] = "DRMS",
        [nameof(HUBOpportunity.StatusProposta)] = "Proposta", [nameof(HUBOpportunity.StatusPaf)] = "PAF", [nameof(HUBOpportunity.StatusEngagement)] = "Engagement",
    };

    // Situação de cada etapa para a faixa da listagem (Dados para Oportunidade a Orçamento), com os mesmos critérios da etapa atual:
    // Finalizado e N/A concluem; vazio é "não iniciado"; o detalhe da etapa em andamento mostra o status mais atrasado.
    // Dados para Oportunidade: concluída quando a solicitação foi submetida. Etapa fora de Aplicavel: não aplicável.
    public static IReadOnlyList<StatusEtapa> Status(int etapaAtual, bool submetida, string? tipo, string? utilizarDrmsExistente, string? validacaoDrms, IReadOnlyDictionary<string, string?> status, string? abertura = null)
    {
        var lista = new List<StatusEtapa>
        {
            new(DadosOportunidade, Nomes[DadosOportunidade], submetida ? SituacaoConcluida : EmAndamento, submetida ? "Submetida" : "Rascunho", etapaAtual == DadosOportunidade)
        };
        foreach (var (codigo, campos) in StatusDaAba)
        {
            var atual = etapaAtual == codigo;
            if (!Aplicavel(codigo, tipo, utilizarDrmsExistente, validacaoDrms, abertura))
            {
                // Riscos Não aplicável por DRMS existente ainda sem a Validação do HUB: a etapa espera a resposta do HUB
                if (codigo == Riscos && AguardaVinculoDrms(utilizarDrmsExistente, validacaoDrms))
                    lista.Add(new(codigo, Nomes[codigo], EmAndamento, AguardandoValidacaoHub, atual));
                else
                    lista.Add(new(codigo, Nomes[codigo], NaoAplicavel, TipoPermite(codigo, tipo, abertura) ? "DRMS existente" : "Tipo de solicitação", atual));
                continue;
            }
            var valores = campos.Select(c => (Campo: c, Valor: status.TryGetValue(c, out var v) && !string.IsNullOrWhiteSpace(v) ? v!.Trim() : null)).ToList();
            var detalhe = string.Join("; ", valores.Select(x => $"{Siglas[x.Campo]}: {x.Valor ?? NaoIniciado.ToLowerInvariant()}"));
            var travaVinculo = codigo == Riscos && AguardaVinculoDrms(utilizarDrmsExistente, validacaoDrms);
            var situacao = valores.All(x => Concluido(x.Valor)) ? SituacaoConcluida
                : valores.All(x => x.Valor is null) ? NaoIniciado
                : EmAndamento;
            if (situacao == EmAndamento)
            {
                var atrasado = valores.Where(x => !Concluido(x.Valor)).OrderBy(x => Posicao(x.Campo, x.Valor)).First();
                detalhe = $"{Siglas[atrasado.Campo]}: {atrasado.Valor ?? NaoIniciado.ToLowerInvariant()} ({detalhe})";
            }
            if (travaVinculo && valores.All(x => Concluido(x.Valor)))
                (situacao, detalhe) = (EmAndamento, $"{AguardandoValidacaoHub} ({detalhe})");
            lista.Add(new(codigo, Nomes[codigo], situacao, detalhe, atual));
        }
        return lista;
    }

    private static bool Concluido(string? valor) => valor is "Finalizado" or "N/A";

    private static int Posicao(string campo, string? valor)
        => string.IsNullOrWhiteSpace(valor) ? -1 : Array.IndexOf(Opcoes[campo], valor) is var i and >= 0 ? i : int.MaxValue;
}
