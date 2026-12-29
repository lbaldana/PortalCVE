using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace DataEntry.HUB.Features.Opportunity;

// Grava os campos da tela aplicando o perfil (HUBCamposRestritos) e confere as pessoas escolhidas.
// Pessoas e status das abas: só o valor que mudou em relação ao salvo é conferido; o valor antigo igual ao salvo passa.
// Listas: no rascunho o valor antigo fica; no submit, valor fora da lista é erro (ConferirListasAsync).
// Submetida: a entidade grava só as abas depois de Dados para Oportunidade; o HUB também grava essa aba, com os obrigatórios e as listas do submit,
// e o executivo também, com o status Pendente Engagement Team (HUBOpportunity.Aba1PeloEngagementTeam).
public sealed class GravacaoOportunidade(IPerfilUsuario perfil, IDiretorioPessoas diretorio, ICurrentUser usuario, IHUBListasRepository listas, IHUBAnexoRepository anexos, IHUBOpportunityRepository oportunidades, IClienteCadastro cadastro, ILogger<GravacaoOportunidade> logger)
{
    private const string MensagemOpcao = "Escolha uma opção da lista.";
    private const string StatusFinalizado = "Finalizado";

    private static readonly (string Campo, Func<OpportunityFields, string?> Novo, Func<HUBOpportunity, string?> Salvo)[] Status =
    [
        (nameof(HUBOpportunity.StatusAtendimento), c => c.StatusAtendimento, o => o.StatusAtendimento),
        (nameof(HUBOpportunity.ValidacaoDrmsHub), c => c.ValidacaoDrmsHub, o => o.ValidacaoDrmsHub),
        (nameof(HUBOpportunity.StatusCriacaoOportunidade), c => c.StatusCriacaoOportunidade, o => o.StatusCriacaoOportunidade),
        (nameof(HUBOpportunity.StatusBck), c => c.StatusBck, o => o.StatusBck),
        (nameof(HUBOpportunity.StatusDesc), c => c.StatusDesc, o => o.StatusDesc),
        (nameof(HUBOpportunity.StatusSrm), c => c.StatusSrm, o => o.StatusSrm),
        (nameof(HUBOpportunity.StatusDccs), c => c.StatusDccs, o => o.StatusDccs),
        (nameof(HUBOpportunity.StatusPmr), c => c.StatusPmr, o => o.StatusPmr),
        (nameof(HUBOpportunity.StatusDrms), c => c.StatusDrms, o => o.StatusDrms),
        (nameof(HUBOpportunity.StatusProposta), c => c.StatusProposta, o => o.StatusProposta),
        (nameof(HUBOpportunity.StatusPaf), c => c.StatusPaf, o => o.StatusPaf),
        (nameof(HUBOpportunity.StatusEngagement), c => c.StatusEngagement, o => o.StatusEngagement),
    ];

    private const string MensagemPessoa = "Escolha uma pessoa da pesquisa (nome ou e-mail); texto livre não é aceito.";

    // Pessoas de Dados Gerais: só aceitam quem existe no cadastro de usuários (texto livre é recusado)
    private static readonly (string Campo, Func<HUBOpportunity, string?> Ler)[] Pessoas =
    [
        (nameof(HUBOpportunity.GerenteSuplente), o => o.GerenteSuplente),
        (nameof(HUBOpportunity.SalesManager), o => o.SalesManager),
        (nameof(HUBOpportunity.SalesPartner), o => o.SalesPartner),
        (nameof(HUBOpportunity.ResponsavelCelula), o => o.ResponsavelCelula),
        (nameof(HUBOpportunity.ResponsavelCSC), o => o.ResponsavelCSC),
        (nameof(HUBOpportunity.AnalistaAtendimentoEmail), o => o.AnalistaAtendimentoEmail),
    ];

    // Pessoas com nome e e-mail em colunas separadas: só o formato do e-mail é conferido
    private static readonly (string Campo, Func<HUBOpportunity, string?> Ler)[] SoFormato =
    [
        (nameof(HUBOpportunity.OpportunityLeaderEmail), o => o.OpportunityLeaderEmail),
    ];

    public async Task AlterarAsync(HUBOpportunity oportunidade, OpportunityFields campos, DateTime agoraUtc, CancellationToken cancellationToken)
    {
        var statusInvalidos = Status
            .Where(s => !string.IsNullOrWhiteSpace(s.Novo(campos)) && !HUBEtapas.Opcoes[s.Campo].Contains(s.Novo(campos))
                        && !string.Equals(s.Novo(campos), s.Salvo(oportunidade), StringComparison.OrdinalIgnoreCase))
            .Select(s => new CampoErro(s.Campo, MensagemOpcao))
            .ToList();
        statusInvalidos.AddRange(DatasInvertidas(campos, oportunidade, soKyc: oportunidade.PodeEditarAbas));
        if (statusInvalidos.Count > 0)
            throw new RequestValidationException(statusInvalidos);

        var antes = Pessoas.Select(p => p.Ler(oportunidade)).ToArray();
        var antesFormato = SoFormato.Select(p => p.Ler(oportunidade)).ToArray();
        var hub = await perfil.EhHubAsync(cancellationToken);
        // Submetida (não há submit depois): CPF das grades com dígito errado é recusado ao salvar, antes de trocar a máscara pelo CPF gravado
        if (oportunidade.PodeEditarAbas)
            ConferirCpfsRecebidos(campos);
        campos = ManterCpfsMascarados(oportunidade, campos);
        ConferirLinhasNovasDoKyc(oportunidade, campos);
        var (gupAntes, documentoAntes) = (oportunidade.GUP, oportunidade.Documento);

        // Regra Finalizado (abas 2 a 5): o status principal de cada aba, antes de gravar
        var finalizadoAntes = HUBFinalizacao.PorEtapa.Keys.ToDictionary(e => e, e => HUBFinalizacao.Status(oportunidade, e));

        await ConferirNumeroOportunidadeAsync(oportunidade, campos, hub, cancellationToken);
        await ConferirTeamMembersAsync(oportunidade, campos, hub, cancellationToken);
        // Aba Dados de uma submetida conferida como no submit (HUB que a alterou ou executivo com Pendente Engagement Team): os obrigatórios
        // já foram cobrados na entidade; aqui, as listas
        if (oportunidade.Alterar(campos.AplicarEm, usuario.Email, agoraUtc, hub))
            await ConferirListasAsync(hub ? campos : DoExecutivoNaPendente(oportunidade, campos), cancellationToken, "A solicitação já foi submetida: há valores fora das listas atuais na aba Dados para Oportunidade.",
                hub ? null : NaoConferidosDoExecutivo(oportunidade));
        // Pesquisa QSA: só o HUB inclui e remove; dos demais perfis a lista recebida é ignorada
        if (hub && campos.PesquisasQsa is not null && (oportunidade.PodeEditar || oportunidade.PodeEditarAbas))
            oportunidade.SubstituirPesquisasQsa(campos.PesquisasQsa.Where(p => p is not null).Select(p => new HUBOpportunityPesquisaQsa
            {
                NomeCompleto = p.NomeCompleto!.Trim(), Funcao = p.Funcao!.Trim(), Cpf = HUBDocumento.Digitos(p.Cpf)
            }), usuario.Email, agoraUtc);
        await AtualizarGupAsync(oportunidade, campos.ClienteId, gupAntes, documentoAntes, cancellationToken);
        // Anexos do KYC-BCK marcados como não aplicáveis: só o HUB, só tipos ativos do KYC-BCK
        if (hub && campos.AnexosNaoAplicaveis is not null)
        {
            var doKyc = (await anexos.CategoriasAtivasAsync(cancellationToken)).Where(t => t.Aba is null or "KYC").Select(t => t.Id).ToHashSet();
            oportunidade.DefinirAnexosNaoAplicaveis(campos.AnexosNaoAplicaveis.Where(doKyc.Contains), usuario.Email, agoraUtc);
        }
        if (hub)
            await ConferirFinalizacaoAsync(oportunidade, finalizadoAntes, cancellationToken);
        if (oportunidade.PodeEditar && HUBEtapas.OportunidadeJaCriada(oportunidade.OportunidadeJaCriada)
            && !string.Equals(oportunidade.JupiterOpportunityId ?? string.Empty, campos.NumeroOportunidade?.Trim() ?? string.Empty, StringComparison.Ordinal))
            oportunidade.DefinirIdIntegracao(campos.NumeroOportunidade, usuario.Email, hub, agoraUtc);

        var novos = Mudados(Pessoas, antes, oportunidade);
        var erros = Mudados(SoFormato, antesFormato, oportunidade)
            .Concat(novos)
            .Where(x => !EhEmail(x.Valor))
            .Select(x => new CampoErro(x.Campo, MensagemPessoa))
            .ToList();

        var conferir = novos.Where(x => EhEmail(x.Valor)).ToList();
        if (conferir.Count > 0)
        {
            var existentes = await diretorio.ExistentesAsync(conferir.Select(x => x.Valor).Distinct(StringComparer.OrdinalIgnoreCase).ToList(), cancellationToken);
            erros.AddRange(conferir.Where(x => !existentes.Contains(x.Valor)).Select(x => new CampoErro(x.Campo, MensagemPessoa)));
        }
        if (erros.Count > 0)
            throw new RequestValidationException(erros);
    }

    // Executivo com Pendente Engagement Team (26/11): a conferência a cada salvar só cobra o que ele altera. O Tipo é o gravado pela entidade
    // (Engagement filho continua filho e os Dados Gerais ocultos não são conferidos), as datas do BCK são da Central e as splits com os
    // sub-steps Não aplicável ficam como estavam
    private static OpportunityFields DoExecutivoNaPendente(HUBOpportunity o, OpportunityFields c) => c with
    {
        TipoRequisicao = o.TipoRequisicao, DataInicio = null, DataFim = null,
        Splits = HUBAbaNaoAplicavel.SubStepsNaoAplicaveis(o) ? [] : c.Splits
    };

    // Listas que o executivo não altera nesse estado e que a API mantém como estavam: os sub-steps 2 a 4 no fluxo reduzido e o "DCCS existente?"
    // (aba Independência, conferido no submit como antes)
    private static HashSet<string> NaoConferidosDoExecutivo(HUBOpportunity o)
    {
        var campos = new HashSet<string>(StringComparer.Ordinal) { nameof(OpportunityFields.DccsExistente) };
        if (HUBAbaNaoAplicavel.SubStepsNaoAplicaveis(o))
            campos.UnionWith(HUBCamposPorAba.SubStepsFluxoReduzido);
        return campos;
    }

    // GUP somente leitura na tela: o valor vem do cadastro do cliente (Descrição do Controlador). Sem cadastro, fica o gravado.
    private async Task AtualizarGupAsync(HUBOpportunity o, int? clienteDaTela, string? gupAntes, string? documentoAntes, CancellationToken cancellationToken)
    {
        // Documento trocado: o GUP gravado era de outro cliente e não fica
        var documentoMudou = documentoAntes is not null && HUBDocumento.Digitos(documentoAntes) != HUBDocumento.Digitos(o.Documento);
        if (documentoMudou)
        {
            o.ClienteId = null;
            gupAntes = null;
        }
        var achado = await cadastro.GupAsync(clienteDaTela ?? o.ClienteId, o.Documento, cancellationToken);
        if (achado is null)
        {
            o.GUP = gupAntes;
            return;
        }
        o.ClienteId = achado.ClienteId;
        var gup = achado.Gup?.Trim();
        // Cadastro sem GUP: fica o gravado (valor antigo digitado ou da consulta anterior não se perde)
        o.GUP = string.IsNullOrEmpty(gup) ? gupAntes : gup.Length > 255 ? gup[..255] : gup;
    }

    // CPF volta mascarado para quem não é HUB: a linha com a mesma máscara e o mesmo nome mantém o CPF gravado
    private static OpportunityFields ManterCpfsMascarados(HUBOpportunity o, OpportunityFields c)
    {
        static string? Real(string? cpf, string? nome, IReadOnlyList<(string? Nome, string? Cpf)> salvos, string lista)
        {
            if (!HUBDocumento.CpfMascarado(cpf))
                return cpf;
            var mesmaMascara = salvos.Where(s => HUBDocumento.MascararCpf(s.Cpf) == cpf!.Trim()).ToList();
            var achado = mesmaMascara.Count == 1 ? mesmaMascara[0]
                : mesmaMascara.FirstOrDefault(s => string.Equals(s.Nome?.Trim(), nome?.Trim(), StringComparison.OrdinalIgnoreCase));
            return achado.Cpf ?? throw new RequestValidationException([new CampoErro(lista, "Informe o CPF completo da pessoa incluída ou alterada.")]);
        }
        static bool Igual(string? a, string? b) => string.Equals(a?.Trim() ?? string.Empty, b?.Trim() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        var salvas = ListasKycJson.Ler<PesquisaAdicional>(o.PesquisasAdicionaisJson);
        var adicionais = salvas.Select(p => (p.NomeCompleto, p.Cpf)).ToList();
        // Linha sem CPF com o mesmo nome e a mesma função de uma linha gravada mantém o CPF (tela sem a coluna CPF não apaga o dado)
        string? SemCpf(PesquisaAdicional p) => !string.IsNullOrWhiteSpace(p.Cpf) ? p.Cpf
            : salvas.FirstOrDefault(s => HUBDocumento.Valido(HUBDocumento.Cpf, s.Cpf) && Igual(s.NomeCompleto, p.NomeCompleto) && Igual(s.Funcao, p.Funcao))?.Cpf ?? p.Cpf;
        var qsa = o.PesquisasQsa.Select(p => ((string?)p.NomeCompleto, (string?)p.Cpf)).ToList();
        return c with
        {
            PesquisasAdicionais = c.PesquisasAdicionais?.Select(p => p is null ? p : p with { Cpf = Real(SemCpf(p), p.NomeCompleto, adicionais, nameof(OpportunityFields.PesquisasAdicionais)) }).ToList(),
            PesquisasQsa = c.PesquisasQsa?.Where(p => p is not null).Select(p => p with { Cpf = Real(p.Cpf, p.NomeCompleto, qsa, nameof(OpportunityFields.PesquisasQsa)) }).ToList()
        };
    }

    private static void ConferirCpfsRecebidos(OpportunityFields c)
    {
        var erros = new List<CampoErro>();
        for (var i = 0; i < (c.PesquisasAdicionais?.Count ?? 0); i++)
            if (c.PesquisasAdicionais![i] is { } p && !OpportunityFieldsValidator.CpfAceito(p.Cpf))
                erros.Add(new CampoErro($"{nameof(OpportunityFields.PesquisasAdicionais)}[{i}].Cpf", OpportunityFieldsValidator.MensagemCpfInvalido));
        for (var i = 0; i < (c.PesquisasQsa?.Count ?? 0); i++)
            if (c.PesquisasQsa![i] is { } q && !OpportunityFieldsValidator.CpfAceito(q.Cpf))
                erros.Add(new CampoErro($"{nameof(OpportunityFields.PesquisasQsa)}[{i}].Cpf", OpportunityFieldsValidator.MensagemCpfInvalido));
        if (erros.Count > 0)
            throw new RequestValidationException(erros);
    }

    // Clientes e pesquisas adicionais: linha incluída ou alterada precisa dos dois campos; linha antiga igual à gravada passa como está
    private static void ConferirLinhasNovasDoKyc(HUBOpportunity o, OpportunityFields c)
    {
        static bool Tem(string? v) => !string.IsNullOrWhiteSpace(v);
        static bool Igual(string? a, string? b) => string.Equals(a?.Trim() ?? string.Empty, b?.Trim() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        var erros = new List<CampoErro>();
        var clientes = ListasKycJson.Ler<ClienteAdicional>(o.ClientesAdicionaisJson);
        if (c.ClientesAdicionais?.Any(n => n is not null && (Tem(n.RazaoSocial) || Tem(n.Documento)) && !(Tem(n.RazaoSocial) && Tem(n.Documento))
                && !clientes.Any(s => Igual(s.RazaoSocial, n.RazaoSocial) && Igual(s.Documento, n.Documento))) == true)
            erros.Add(new CampoErro(nameof(OpportunityFields.ClientesAdicionais), "Clientes adicionais: informe a Razão Social e o CNPJ/NIF de cada linha incluída."));
        var pesquisas = ListasKycJson.Ler<PesquisaAdicional>(o.PesquisasAdicionaisJson);
        if (c.PesquisasAdicionais?.Any(n => n is not null && (Tem(n.NomeCompleto) || Tem(n.Funcao) || Tem(n.Cpf)) && !(Tem(n.NomeCompleto) && Tem(n.Funcao))
                && !pesquisas.Any(s => Igual(s.NomeCompleto, n.NomeCompleto) && Igual(s.Funcao, n.Funcao))) == true)
            erros.Add(new CampoErro(nameof(OpportunityFields.PesquisasAdicionais), "Pesquisas adicionais: informe o Nome completo e a Função de cada linha incluída."));
        if (erros.Count > 0)
            throw new RequestValidationException(erros);
    }

    // "A oportunidade já foi criada?" = Sim: o número é o ID Oportunidade; mesma regra do botão Salvar ID (quem altera e sem repetição)
    private async Task ConferirNumeroOportunidadeAsync(HUBOpportunity oportunidade, OpportunityFields campos, bool hub, CancellationToken cancellationToken)
    {
        var numero = string.IsNullOrWhiteSpace(campos.NumeroOportunidade) ? null : campos.NumeroOportunidade.Trim();
        if (!oportunidade.PodeEditar || !HUBEtapas.OportunidadeJaCriada(campos.OportunidadeJaCriada) || numero == oportunidade.JupiterOpportunityId)
            return;
        if (!oportunidade.PodeEditarIdIntegracao(usuario.Email, hub))
            throw new RequestValidationException([new CampoErro(nameof(OpportunityFields.NumeroOportunidade), "Somente o criador da solicitação, a Central de Cadastro e o Administrador alteram o Número da Oportunidade.")]);
        if (numero is not null && await oportunidades.ObterIdComIdIntegracaoAsync(numero, oportunidade.Id, cancellationToken) is { } outra)
            throw new RequestValidationException([new CampoErro(nameof(OpportunityFields.NumeroOportunidade), $"Este número já está em outra solicitação (nº {outra}).")]);
    }

    // Membro novo: e-mail do cadastro de usuários (a tela usa a pesquisa de pessoas); quem já estava gravado não é reconferido
    private async Task ConferirTeamMembersAsync(HUBOpportunity oportunidade, OpportunityFields campos, bool hub, CancellationToken cancellationToken)
    {
        if (!(oportunidade.PodeEditar || (oportunidade.PodeEditarAbas && hub) || oportunidade.Aba1PeloEngagementTeam) || campos.TeamMembers is null)
            return;
        // Um papel por usuário: vale ao gravar, também para o HUB depois do submit
        if (campos.TeamMembers.Where(m => !string.IsNullOrWhiteSpace(m.UsuarioEmail)).GroupBy(m => m.UsuarioEmail!.Trim(), StringComparer.OrdinalIgnoreCase).Any(g => g.Count() > 1))
            throw new RequestValidationException([new CampoErro(nameof(OpportunityFields.TeamMembers), "O mesmo usuário não pode aparecer mais de uma vez em Team Member.")]);
        var novos = campos.TeamMembers.Select(m => m.UsuarioEmail?.Trim()).Where(e => !string.IsNullOrEmpty(e)).Select(e => e!)
            .Except(oportunidade.TeamMembers.Select(m => m.UsuarioEmail), StringComparer.OrdinalIgnoreCase).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var existentes = await diretorio.ExistentesAsync(novos, cancellationToken);
        if (novos.Any(e => !existentes.Contains(e)))
            throw new RequestValidationException([new CampoErro(nameof(OpportunityFields.TeamMembers), MensagemPessoa)]);
    }

    // Status principal que passa a Finalizado numa aba aplicável: cobra os obrigatórios e os anexos da aba (HUBFinalizacao).
    // Tipo de anexo desativado no ambiente não é cobrado (a tela não o oferece).
    private async Task ConferirFinalizacaoAsync(HUBOpportunity o, IReadOnlyDictionary<int, string?> antes, CancellationToken cancellationToken)
    {
        var etapas = HUBFinalizacao.PorEtapa.Keys
            .Where(e => HUBFinalizacao.Status(o, e) == StatusFinalizado && antes[e] != StatusFinalizado && HUBEtapas.Aplicavel(e, o))
            .ToList();
        if (etapas.Count == 0)
            return;
        var categorias = await anexos.CategoriasAtivasAsync(cancellationToken);
        var codigo = categorias.ToDictionary(c => c.Id, c => c.Codigo);
        var lista = o.Id > 0 ? await anexos.ListarAsync(o.Id, cancellationToken) : [];
        var anexados = lista.Where(a => a.CategoriaId is { } c && codigo.ContainsKey(c)).Select(a => codigo[a.CategoriaId!.Value]).ToHashSet();
        var naoAplicaveis = o.AnexosNaoAplicaveis.Where(a => codigo.ContainsKey(a.CategoriaId)).Select(a => codigo[a.CategoriaId]).ToHashSet();
        var erros = etapas.SelectMany(e => HUBFinalizacao.Pendencias(e, o, codigo.Values.ToHashSet(), anexados, naoAplicaveis)).ToList();
        if (erros.Count > 0)
            throw new DomainValidationException(
                $"Para marcar {string.Join(" e ", etapas.Select(e => HUBFinalizacao.PorEtapa[e].Sigla))} como Finalizado, resolva as pendências: "
                + string.Join(" ", erros.Select(x => x.Mensagem)), erros);
    }

    private static List<(string Campo, string Valor)> Mudados((string Campo, Func<HUBOpportunity, string?> Ler)[] campos, string?[] antes, HUBOpportunity o)
        => campos
            .Select((p, i) => (p.Campo, Valor: p.Ler(o)?.Trim(), Antes: antes[i]?.Trim()))
            .Where(x => !string.IsNullOrEmpty(x.Valor) && !string.Equals(x.Valor, x.Antes, StringComparison.OrdinalIgnoreCase))
            .Select(x => (x.Campo, x.Valor!))
            .ToList();

    // Um "@" com texto antes e um ponto no domínio, sem espaço
    private static bool EhEmail(string valor)
    {
        var arroba = valor.IndexOf('@');
        return arroba > 0 && arroba == valor.LastIndexOf('@') && valor.IndexOf('.', arroba) > arroba + 1
               && !valor.EndsWith('.') && !valor.Any(char.IsWhiteSpace);
    }

    // Expected Close <= Project Start <= Project End; conclusão do BCK >= solicitação (vazia não valida).
    // Com a solicitação salva, só o par que mudou é conferido; sem ela (submit), todos.
    private static IEnumerable<CampoErro> DatasInvertidas(OpportunityFields c, HUBOpportunity? salvo, bool soKyc = false)
    {
        (string Campo, DateTime? Depois, DateTime? Antes, DateTime? DepoisSalvo, DateTime? AntesSalvo, string Mensagem)[] pares =
        [
            (nameof(HUBOpportunity.ExpectedStartDate), c.ExpectedStartDate, c.ExpectedCloseDate, salvo?.ExpectedStartDate, salvo?.ExpectedCloseDate, "Project Start Date não pode ser antes da Expected Close Date."),
            (nameof(HUBOpportunity.ProjectedCloseDate), c.ProjectedCloseDate, c.ExpectedStartDate, salvo?.ProjectedCloseDate, salvo?.ExpectedStartDate, "Project End Date não pode ser antes da Project Start Date."),
            (nameof(HUBOpportunity.DataFim), c.DataFim, c.DataInicio?.Date, salvo?.DataFim, salvo?.DataInicio?.Date, "A data de conclusão do BCK não pode ser antes da data da solicitação."),
        ];
        return pares
            .Where(p => !soKyc || p.Campo == nameof(HUBOpportunity.DataFim))
            .Where(p => p.Depois.HasValue && p.Antes.HasValue && p.Depois < p.Antes
                        && (salvo is null || p.Depois?.Date != p.DepoisSalvo?.Date || p.Antes?.Date != p.AntesSalvo?.Date))
            .Select(p => new CampoErro(p.Campo, p.Mensagem));
    }

    // Submit: todo valor de lista precisa existir na lista atual. Lista sem opções no ambiente não bloqueia (fica no log).
    public async Task ConferirListasAsync(OpportunityFields campos, CancellationToken cancellationToken, string mensagem = "Há valores fora das listas atuais. Corrija antes de submeter.",
        IReadOnlySet<string>? naoConferir = null)
    {
        var cache = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        var erros = new List<CampoErro>();

        async Task ConferirAsync(string campo, string rotulo, string lista, string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return;
            if (!cache.TryGetValue(lista, out var opcoes))
            {
                var linhas = await listas.ListarOpcoesPorCampoAsync(lista, cancellationToken);
                opcoes = linhas.Select(l => Normalizar(l.Opcao)).ToHashSet(StringComparer.OrdinalIgnoreCase);
                cache[lista] = opcoes;
                if (opcoes.Count == 0)
                    logger.LogWarning("Lista {Lista} sem opções no ambiente: valor de {Campo} não conferido no submit", lista, campo);
            }
            if (opcoes.Count > 0 && !opcoes.Contains(Normalizar(valor)))
                erros.Add(new CampoErro(campo, $"O valor \"{valor}\" não está na lista atual de {rotulo}. Escolha uma opção da lista."));
        }

        var hub = await perfil.EhHubAsync(cancellationToken);
        // Status das abas: só quem pode alterar (perfil HUB) é cobrado pelo valor antigo; para os demais o campo fica bloqueado na tela
        if (hub)
            erros.AddRange(Status
                .Where(s => !string.IsNullOrWhiteSpace(s.Novo(campos)) && !HUBEtapas.Opcoes[s.Campo].Contains(s.Novo(campos)))
                // Validação do HUB com valor antigo (Pendente ou Vinculado, de antes da MUD-120): a entidade converte ao gravar
                .Where(s => !(s.Campo == nameof(HUBOpportunity.ValidacaoDrmsHub) && HUBEtapas.ValidacaoDrmsAntiga(s.Novo(campos))))
                .Select(s => new CampoErro(s.Campo, $"O valor \"{s.Novo(campos)}\" não está na lista atual de status. Escolha uma opção da lista.")));

        // Oportunidade já criada ou Client retention: datas do projeto opcionais
        erros.AddRange(DatasInvertidas(campos, null, soKyc: HUBEtapas.FluxoReduzido(campos.TipoRequisicao, campos.OportunidadeJaCriada, campos.AberturaNovoEngagement)));

        foreach (var (campo, rotulo, lista, ler) in OpportunityListas.Principais)
        {
            if (naoConferir?.Contains(campo) == true)
                continue;
            // Fora de Closed o motivo é apagado ao gravar e o campo some da tela: não pode bloquear o submit
            if (campo == nameof(OpportunityFields.MotivoEncerramento) && !HUBBasicInformation.EhClosed(campos.Stage))
                continue;
            // Referral Source Category fora de Referral - External é apagada ao gravar e some da tela: também não bloqueia
            if (campo == nameof(OpportunityFields.ReferralSourceCategory) && !HUBBasicInformation.TemReferralExterno(campos.OrigemOportunidade))
                continue;
            // Analista do BCK (aba KYC-BCK, só do HUB): valor antigo de antes da lista não pode barrar o submit
            if (campo == nameof(OpportunityFields.AnalistaResponsavel))
                continue;
            // Engagement filho pelo Executivo: Tipo de documento e DRMS existente ficam ocultos; valor antigo fora da lista não bloqueia
            if (HUBOpportunityRules.DispensaOcultosDoExecutivo(campos.TipoRequisicao, hub) && HUBOpportunityRules.OcultosDoExecutivoNoFilho.Contains(campo))
                continue;
            // IMO/SGO no fluxo reduzido: Basic Information fica travada (Não aplicável) e o texto antigo, de antes da lista, não pode barrar o submit
            if (campo == nameof(OpportunityFields.ImoSgo) && HUBEtapas.FluxoReduzido(campos.TipoRequisicao, campos.OportunidadeJaCriada, campos.AberturaNovoEngagement))
                continue;
            await ConferirAsync(campo, rotulo, lista, ler(campos));
        }
        foreach (var item in campos.BillingArrangements ?? [])
            await ConferirAsync(nameof(OpportunityFields.BillingArrangements), "Billing Arrangement", "gCRM_Billing_Arrangement__c", item);
        var splits = campos.Splits ?? [];
        for (var i = 0; i < splits.Count; i++)
            foreach (var (campo, rotulo, lista, ler) in OpportunityListas.Split)
                await ConferirAsync($"Splits[{i}].{campo}", rotulo, lista, ler(splits[i]));

        if (erros.Count > 0)
            throw new DomainValidationException(mensagem, erros);
    }

    // O navegador junta espaços repetidos no valor de <option>: a comparação ignora essa diferença
    private static string Normalizar(string valor) => Regex.Replace(valor.Trim(), @"\s+", " ");

    // Primeiro salvar (rascunho novo ou submit sem id): Stage só até Request to Propose
    public static void ConferirStageNaCriacao(OpportunityFields campos)
    {
        if (!HUBBasicInformation.StagePermitidoNaCriacao(campos.Stage))
            throw new RequestValidationException([new CampoErro(nameof(HUBOpportunity.Stage),
                "Antes do primeiro salvar, o Stage só pode ser Identified, Contacted, Qualified ou Request to Propose.")]);
    }

    public Task<bool> EhHubAsync(CancellationToken cancellationToken) => perfil.EhHubAsync(cancellationToken);
}
