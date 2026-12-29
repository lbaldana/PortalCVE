using DataEntry.Auditing.Common;
using DataEntry.Opportunity.Domain.Enums.HUB;
using DataEntry.Opportunity.Domain.Exceptions;

namespace DataEntry.Opportunity.Domain.Entities.HUB;

public class HUBOpportunity : BaseEntity
{
    #region properties

    public string? TipoRequisicao { get; set; }
    public string? TipoTarget { get; set; }
    public string? NivelSuporte { get; set; }
    public string? TipoDocumento { get; set; }
    public string? Documento { get; set; }
    public string? Cliente { get; set; }
    public string? GUP { get; set; }
    public string? OutrasServiceLines { get; set; }
    public string? ServiceLinesAdicionais { get; set; }
    public string? OutrasEmpresasEnvolvidas { get; set; }
    public string? TituloOportunidade { get; set; }
    public string? DescricaoOportunidade { get; set; }
    public string? DescricaoOportunidadeIngles { get; set; }
    public string? TipoEngagement { get; set; }
    public string? OrigemOportunidade { get; set; }
    public long? NumeroApjnet { get; set; }
    public int? ExpectedHours { get; set; }
    public decimal? ExpectedAmountBRL { get; set; }
    public string? OpportunityStatus { get; set; }
    public DateTime? OpportunityCloseDate { get; set; }
    public DateTime? ExpectedStartDate { get; set; }
    public DateTime? ProjectedCloseDate { get; set; }
    public bool? EngagementCriado { get; set; }
    public string? EngagementOrigem { get; set; }
    public string? OportunidadePredecessora { get; set; }
    public string? OpportunityType { get; set; }
    public string? BillingArrangement { get; set; }
    public string? HaveraInteracaoEntidadeLocal { get; set; }
    public string? ServiceLineL3 { get; set; }
    public string? ServiceLineL4 { get; set; }
    public string? LocalClientServiceLevel { get; set; }
    public string? DeloitteparaoFaturamento { get; set; }
    public string? CidadedeEmissaodoFaturamento { get; set; }
    public string? ServiceClassifiedAsInnovation { get; set; }
    public string? OfferClassifiedAsNonTraditionalBM { get; set; }
    public string? InvestorDevelopInnovationEngagement { get; set; }
    public string? Oralliance { get; set; }
    public string? StrategicGrowthOffering { get; set; }
    public string? Operate { get; set; }
    public decimal? PercentualOperate { get; set; }
    public string? OperateType { get; set; }
    public string? HonorariosContingentes { get; set; }
    public string? PDD { get; set; }
    public string? UtilizacaoTerceiros { get; set; }
    public string? RiscoCliente { get; set; }
    public string? RiscoTrabalho { get; set; }
    public string? Riscofinal { get; set; }
    public string? AreaDetalhamentoDespesas { get; set; }
    public string? Socio { get; set; }
    public string? GerenteOwner { get; set; }
    public string? Diretor { get; set; }
    public string? GerenteSuplente { get; set; }
    public string? SalesManager { get; set; }
    public decimal? PercentualSalesManager { get; set; }
    public string? SalesPartner { get; set; }
    public decimal? PercentualSalesPartner { get; set; }
    public string? PON { get; set; }
    public string? ResponsavelCelula { get; set; }
    public string? ResponsavelCSC { get; set; }
    public string? PessoaNoCliente { get; set; }
    public string? EmailContato { get; set; }
    public string? TelefoneContato { get; set; }
    public string? PosicaoEmpresa { get; set; }
    public string? FinalidadedoContato { get; set; }
    public DateTime? DataEnvioDraft { get; set; }
    public DateTime? DataEnvioFinal { get; set; }
    public DateTime? DataAceite { get; set; }
    public string? LinkdoCLM { get; set; }
    public long? NumEnvioPAF { get; set; }
    public bool? GerenteOptouSolicitar { get; set; }
    public DateTime? DataInicio { get; set; }
    public DateTime? DataFim { get; set; }
    public string? SolicitacaoBCK { get; set; }
    public string? AnalistaResponsavel { get; set; }
    public string? ReservadoTextoBCK { get; set; }
    public DateTime? DataPesquisa { get; set; }
    public DateTime? DataEnvioSRM { get; set; }
    public string? ReservadoTextoDESCSRM { get; set; }
    public long? NumeroDCCs { get; set; }
    public DateTime? DataInicioDCCs { get; set; }
    public DateTime? DataFimDCCs { get; set; }
    public string? AnalistaDCCs { get; set; }
    public string? ReservaTextoDCCs { get; set; }
    public long? NumeroDMRs { get; set; }
    public DateTime? DataInicioDRMs { get; set; }
    public DateTime? DataFimDRMs { get; set; }
    public string? ReservadoTextoDRMs { get; set; }
    public string? CidadeEmissaoFaturamento { get; set; }
    public string? Deloitte_Para_Faturamento { get; set; }
    public string? Business { get; set; }
    public string? OpportunityLeaderNome { get; set; }
    public string? OpportunityLeaderEmail { get; set; }
    public bool? DespesasTransferenciaHonorarios { get; set; }
    public bool? DespesasFaturamento { get; set; }
    public string? Stage { get; set; }
    public int? Probability { get; set; }
    public string? PrimaryGeography { get; set; }
    public string? EnglishAccountName { get; set; }
    public string? ContractingCurrency { get; set; }
    public string? ImoSgo { get; set; }
    public string? Recurring { get; set; }
    public string? EligibleForRenewal { get; set; }
    public DateTime? ExpectedCloseDate { get; set; }
    public decimal? GrossMargin { get; set; }
    public string? AlternativeDeliveryModels { get; set; }
    public string? IsParentFrameworkAgreement { get; set; }
    public string? IsChildFrameworkAgreement { get; set; }
    public string? OfficeLocation { get; set; }
    public string? OpportunityGroupName { get; set; }
    public string? DeloitteLegalEntity { get; set; }
    public string? OralsAnticipated { get; set; }
    public string? RfpProcess { get; set; }
    public DateTime? OpportunityStartDate { get; set; }
    public string? EngagementIndustry { get; set; }
    public string? EngagementSector { get; set; }
    public string? TagAssignments { get; set; }
    public string? G2GOverallRating { get; set; }
    public string? RelationshipsQ1 { get; set; }
    public string? RelationshipsQ2 { get; set; }
    public string? RelationshipsQ3 { get; set; }
    public string? RelationshipsQ4 { get; set; }
    public string? RelationshipsQ5 { get; set; }
    public string? RelationshipsQ6 { get; set; }
    public string? BrandQ1 { get; set; }
    public string? BrandQ2 { get; set; }
    public string? BrandQ3 { get; set; }
    public string? BrandQ4 { get; set; }
    public string? BrandQ5 { get; set; }
    public string? BrandQ6 { get; set; }
    public string? BrandQ7 { get; set; }
    public string? TeamQ1 { get; set; }
    public string? TeamQ2 { get; set; }
    public string? TeamQ3 { get; set; }
    public string? TeamQ4 { get; set; }
    public string? TeamQ5 { get; set; }
    public string? TeamQ6 { get; set; }
    public string? SolutionQ1 { get; set; }
    public string? SolutionQ2 { get; set; }
    public string? SolutionQ3 { get; set; }
    public string? SolutionQ4 { get; set; }
    public string? SolutionQ5 { get; set; }
    public string? SolutionQ6 { get; set; }

    private readonly List<HUBOpportunitySplit> _splits = [];
    public IReadOnlyCollection<HUBOpportunitySplit> Splits => _splits;
    private readonly List<HUBOpportunityTeamMember> _teamMembers = [];
    public IReadOnlyCollection<HUBOpportunityTeamMember> TeamMembers => _teamMembers;
    private bool _teamMembersRecebidos;
    private readonly List<HUBOpportunityPesquisaQsa> _pesquisasQsa = [];
    public IReadOnlyCollection<HUBOpportunityPesquisaQsa> PesquisasQsa => _pesquisasQsa;
    private readonly List<HUBOpportunityAnexoNaoAplicavel> _anexosNaoAplicaveis = [];
    public IReadOnlyCollection<HUBOpportunityAnexoNaoAplicavel> AnexosNaoAplicaveis => _anexosNaoAplicaveis;

    // Cadastro do cliente (Client.ClientID) achado pela consulta da aba Dados; fonte do GUP. Gravado pela API, não pela tela.
    public int? ClienteId { get; set; }
    public string? UtilizarDrmsExistente { get; set; }
    public string? NumeroCaseDrms { get; set; }
    public string? StatusBck { get; set; }
    public string? ClientesAdicionaisJson { get; set; }
    public string? PesquisasAdicionaisJson { get; set; }
    public string? StatusDesc { get; set; }
    public string? StatusSrm { get; set; }
    public string? StatusDccs { get; set; }
    public string? StatusPmr { get; set; }
    public string? StatusDrms { get; set; }
    public string? StatusProposta { get; set; }
    public string? StatusPaf { get; set; }
    public string? StatusEngagement { get; set; }
    public string? MotivoEncerramento { get; set; }
    public string? ComentarioEncerramento { get; set; }
    public string? BillingArrangementJson { get; set; }
    public decimal? ExpectedFrameworkAmount { get; set; }
    public DateTime? FrameworkStartDate { get; set; }
    public DateTime? FrameworkEndDate { get; set; }
    public string? FrameworkParentOpportunity { get; set; }
    public int? RecurringAnos { get; set; }
    public string? RecurringValoresJson { get; set; }
    public string? Competidor { get; set; }
    public string? CondicoesIndependencia { get; set; }
    public bool? ClienteConstaDesc { get; set; }
    public string? NomeLcsp { get; set; }
    public string? LinkSrm { get; set; }
    public string? AnalistaDrms { get; set; }
    public string? NumeroEngagementCriado { get; set; }
    public string? ReembolsoDespesas { get; set; }
    public string? ReservadoTextoOrcamento { get; set; }
    public string? StatusCriacaoOportunidade { get; set; }
    public string? NumeroEngagementPai { get; set; }
    public string? NumeroEngagementAditivo { get; set; }
    public string? OportunidadeJaCriada { get; set; }
    public decimal? ValorAnualRecorrente { get; set; }
    public string? ValidacaoDrmsHub { get; set; }
    public string? StatusAtendimento { get; set; }
    public string? AnalistaAtendimentoNome { get; set; }
    public string? AnalistaAtendimentoEmail { get; set; }
    public string? StatusTextoBck { get; set; }
    public string? AberturaNovoEngagement { get; set; }
    public string? NumeroEngagementOrigem { get; set; }
    public string? StatusTextoIndependencia { get; set; }
    public string? StatusTextoRisco { get; set; }
    public string? StatusTextoOrcamento { get; set; }
    public string? IdSrm { get; set; }
    public string? AcaoASerTomada { get; set; }
    public string? DescricaoOportunidadePt { get; set; }
    public string? LinkDccs { get; set; }
    public string? ComentarioValidacaoDrms { get; set; }
    public string? AlliancePartner { get; set; }
    public string? ReferralSourceCategory { get; set; }
    public string? PrimaryReferralSource { get; set; }
    public string? PrimaryReferralSourceContact { get; set; }
    public string? DccsExistente { get; set; }
    public string? PricingQ1 { get; set; }
    public string? PricingQ2 { get; set; }
    public string? PricingQ3 { get; set; }
    public string? PricingQ4 { get; set; }
    public string? PricingQ5 { get; set; }
    public string? PricingQ6 { get; set; }
    public string? PricingQ7 { get; set; }
    public string? OralsQ1 { get; set; }
    public string? OralsQ2 { get; set; }
    public string? OralsQ3 { get; set; }
    public string? OralsQ4 { get; set; }
    public string? OralsQ5 { get; set; }
    public string? OralsQ6 { get; set; }
    public string? GupInformada { get; set; }
    public string? ConfirmacaoEnvolvidosBck { get; set; }
    public bool? CaseContinuanceDrms { get; set; }
    public string? NumeroDrmsAnterior { get; set; }

    #endregion

    #region control

    public string? CriadoPorEmail { get; private set; }
    public int StatusSolicitacao { get; private set; } = (int)HUBOpportunityStatusEnum.Rascunho;
    public string? ModificadoPorEmail { get; private set; }
    public DateTime? DataSubmissao { get; private set; }
    public bool ExclusaoLogica { get; private set; }
    public string? JupiterOpportunityId { get; private set; }
    public string? ResponsavelCelulaAlteradoPor { get; private set; }
    public DateTime? ResponsavelCelulaAlteradoEm { get; private set; }
    public string? ResponsavelCSCAlteradoPor { get; private set; }
    public DateTime? ResponsavelCSCAlteradoEm { get; private set; }

    #endregion

    #region methods

    private HUBOpportunity() { }

    public static HUBOpportunity CriarRascunho(string usuarioEmail, DateTime agoraUtc)
    {
        if (string.IsNullOrWhiteSpace(usuarioEmail))
            throw new BusinessRuleException("Usuário não identificado para criar a solicitação.");

        var oportunidade = new HUBOpportunity
        {
            CriadoPorEmail = usuarioEmail,
            StatusSolicitacao = (int)HUBOpportunityStatusEnum.Rascunho,
            ExclusaoLogica = false,
            CreatedDate = agoraUtc
        };
        oportunidade.RegistrarAlteracao(usuarioEmail, agoraUtc);
        return oportunidade;
    }

    public bool PodeEditar => StatusSolicitacao == (int)HUBOpportunityStatusEnum.Rascunho && !ExclusaoLogica;

    // Depois do submit só as abas KYC-BCK, Independência, Riscos e Orçamento e os campos do HUB continuam editáveis (HUBCamposPosSubmit);
    // a aba Dados para Oportunidade, só pelo HUB ou com o status Pendente Engagement Team (Aba1PeloEngagementTeam)
    public bool PodeEditarAbas => StatusSolicitacao == (int)HUBOpportunityStatusEnum.Submetida && !ExclusaoLogica;

    // Status "Pendente Engagement Team" gravado numa submetida (26/11): o criador e o Team Member Read/Write alteram também a aba Dados para
    // Oportunidade, como no rascunho, até a Central mudar o status. Campos da Central, ID Oportunidade e Dados Gerais do Engagement filho seguem com ela
    public bool Aba1PeloEngagementTeam => PodeEditarAbas && StatusAtendimento == HUBEtapas.AtendimentoPendenteEngagementTeam;

    // Depois do submit várias áreas editam a mesma solicitação e todo salvar envia as três abas: tela desatualizada não grava por cima.
    // Tolerância de 1 s: a coluna pode guardar menos casas que o valor devolvido ao salvar.
    // Rascunho (25/11): também quando quem salva é a Central ou o Administrador (devolução ao Engagement Team: a Central e o Executivo
    // salvam o mesmo rascunho em sequência e o salvar grava o formulário inteiro). O Executivo no rascunho segue como antes.
    public void ConferirVersaoLida(DateTime? versaoLida, bool perfilHub = false)
    {
        if ((PodeEditarAbas || (PodeEditar && perfilHub)) && versaoLida is { } lida && Math.Abs(((ModifiedDate ?? CreatedDate) - lida).TotalSeconds) >= 1)
            throw new BusinessRuleException("Esta solicitação foi alterada por outra pessoa. Atualize a página (F5) e refaça a alteração.");
    }

    // Risco Final depois de gravar estes riscos, para as regras que conferem antes de aplicar
    public string? RiscoFinalCom(string? cliente, string? trabalho)
        => HUBRiscos.Mudou(RiscoCliente, RiscoTrabalho, cliente, trabalho) ? HUBRiscos.Final(cliente, trabalho) : Riscofinal;

    public void Alterar(Action<HUBOpportunity> aplicarCampos, string usuarioEmail, DateTime agoraUtc)
        => Alterar(aplicarCampos, usuarioEmail, agoraUtc, perfilHub: false);

    // perfilHub: Central de Cadastro ou Administrador. Os demais perfis não alteram os campos de HUBCamposRestritos.
    // Retorna true quando a aba Dados para Oportunidade de uma submetida foi conferida como no submit (o caso de uso confere as listas):
    // HUB que alterou a aba ou executivo com o status Pendente Engagement Team.
    public bool Alterar(Action<HUBOpportunity> aplicarCampos, string usuarioEmail, DateTime agoraUtc, bool perfilHub)
    {
        if (!PodeEditar && !PodeEditarAbas)
            throw new BusinessRuleException("Esta solicitação não pode mais ser alterada.");

        var restritos = HUBCamposRestritos.Ler(this);
        var abasAntes = perfilHub ? null : HUBAbaNaoAplicavel.Ler(this);
        var splitsAntes = _splits.ToList();
        var (clienteAntes, trabalhoAntes) = (RiscoCliente, RiscoTrabalho);
        var statusCriacaoAntes = StatusCriacaoOportunidade;
        var criacaoNaoAplicavelAntes = HUBEtapas.StatusCriacaoNaoAplicavel(TipoRequisicao, AberturaNovoEngagement);
        // Submetida e HUB com a aba Dados para Oportunidade no corpo (a tela sempre envia o Tipo): grava tudo, em nome do executivo.
        // Corpo sem o Tipo (só as abas): segue a regra das abas, para não apagar a aba Dados.
        var recebido = new HUBOpportunity();
        if (PodeEditarAbas)
            aplicarCampos(recebido);
        var comAba1 = PodeEditarAbas && !string.IsNullOrWhiteSpace(recebido.TipoRequisicao);
        var hubNaSubmetida = comAba1 && perfilHub;
        // Pendente Engagement Team (26/11): o executivo grava a aba Dados como no rascunho; os campos da Central voltam ao gravado mais abaixo
        var executivoNaPendente = comAba1 && !perfilHub && Aba1PeloEngagementTeam;
        // Engagement filho (D-75, D-95): os Dados Gerais que o executivo não vê continuam com a Central, e nesse estado ele não troca o Tipo de
        // nem para Engagement filho (sem os Dados Gerais da Central o salvar ficaria sem saída; a troca é da Central)
        var tipoAntes = TipoRequisicao;
        var ocultosDoFilho = executivoNaPendente && (HUBEtapas.EhTipo(tipoAntes, HUBEtapas.TipoEngagementFilho)
            || HUBEtapas.EhTipo(recebido.TipoRequisicao, HUBEtapas.TipoEngagementFilho)) ? PropriedadesOcultasDoFilho.Select(p => p.GetValue(this)).ToArray() : null;
        List<object?>? aba1Antes = null;
        if (hubNaSubmetida || executivoNaPendente)
        {
            // O gravado passa antes pelas regras derivadas: registro antigo fora da regra atual não conta como alteração do HUB
            AplicarRegrasDerivadas();
            aba1Antes = AssinaturaAba1();
            aplicarCampos(this);
        }
        else if (PodeEditarAbas)
        {
            // Submetida: o que veio é aplicado em uma cópia e só os campos das abas passam; o resto (inclusive splits) fica como está, sem erro
            HUBCamposPosSubmit.Copiar(recebido, this);
            // Team Member: o HUB inclui, troca e remove membros depois do submit
            if (perfilHub && recebido._teamMembersRecebidos)
                SubstituirTeamMembers(recebido._teamMembers);
        }
        else
            aplicarCampos(this);

        if (perfilHub)
        {
            AuditarResponsaveisHub(restritos, usuarioEmail, agoraUtc);
            // Analista definido com a solicitação aguardando: passa a Em atendimento
            var analistaAntes = restritos[HUBCamposRestritos.Campos.ToList().FindIndex(c => c.Campo == nameof(AnalistaAtendimentoEmail))];
            if (!string.IsNullOrWhiteSpace(AnalistaAtendimentoEmail) && !string.Equals(analistaAntes, AnalistaAtendimentoEmail, StringComparison.OrdinalIgnoreCase)
                && StatusAtendimento == HUBEtapas.AtendimentoAguardando)
                StatusAtendimento = HUBEtapas.AtendimentoEmAndamento;
        }
        else
        {
            // Engagement filho com Pendente Engagement Team: Tipo e Dados Gerais da Central voltam antes, para a aplicabilidade usar o Tipo final
            if (ocultosDoFilho is not null)
            {
                for (var i = 0; i < PropriedadesOcultasDoFilho.Length; i++)
                    PropriedadesOcultasDoFilho[i].SetValue(this, ocultosDoFilho[i]);
                TipoRequisicao = tipoAntes;
            }
            HUBCamposRestritos.Restaurar(this, restritos);
            HUBAbaNaoAplicavel.Restaurar(this, abasAntes!);
            // Split Information não aplicável: as splits gravadas ficam como estão
            if (HUBAbaNaoAplicavel.SubStepsNaoAplicaveis(this))
            {
                _splits.Clear();
                _splits.AddRange(splitsAntes);
            }
        }

        // Engagement filho e Aditivo (24/11): Opportunity Type Expand no rascunho, antes das regras derivadas (a Predecessor Opportunity vale com
        // Expand). A submetida mantém o valor gravado (a Central troca, se precisar); no fluxo reduzido o Basic Information não se aplica.
        // Executivo com Pendente Engagement Team (26/11): Expand quando ele troca o Tipo para Engagement filho ou Aditivo neste salvar (como a tela)
        var tipoTrocado = !string.Equals(tipoAntes?.Trim(), TipoRequisicao?.Trim(), StringComparison.Ordinal);
        if ((PodeEditar || (executivoNaPendente && tipoTrocado)) && HUBEtapas.OpportunityTypeSempreExpand(TipoRequisicao)
            && !HUBEtapas.FluxoReduzido(TipoRequisicao, OportunidadeJaCriada, AberturaNovoEngagement))
            OpportunityType = HUBEtapas.OpportunityTypeExpand;
        if (PodeEditar || hubNaSubmetida || executivoNaPendente)
            AplicarRegrasDerivadas();
        // HUB alterou a aba Dados de uma submetida: os mesmos obrigatórios do submit. Sem alteração na aba (salvar das outras abas), não cobra.
        // A comparação é depois das regras derivadas, como o valor gravado.
        // Executivo com o status Pendente Engagement Team: cobra a cada salvar, como no submit, sem os Dados Gerais do filho que ficam com a Central
        var conferirAba1 = executivoNaPendente || (aba1Antes is not null && !aba1Antes.SequenceEqual(AssinaturaAba1()));
        var pendentes = conferirAba1 ? HUBOpportunityRules.CamposObrigatoriosPendentes(this) : [];
        if (ocultosDoFilho is not null && HUBEtapas.EhTipo(TipoRequisicao, HUBEtapas.TipoEngagementFilho))
            pendentes = pendentes.Where(p => !HUBOpportunityRules.OcultosDoExecutivoNoFilho.Contains(p.Campo)).ToList();
        // "Já foi criada?" = Sim: depois do submit o ID Oportunidade é gravado só pela Central (Salvar ID); o executivo não tem como informá-lo
        if (executivoNaPendente)
            pendentes = pendentes.Select(p => p.Campo == "NumeroOportunidade" ? new CampoErro(p.Campo,
                "Com a oportunidade já criada, o Número da Oportunidade é gravado pela Central de Cadastro depois do submit: peça a ela nos Comentários ou responda Não.") : p).ToList();
        if (pendentes.Count > 0)
            throw new DomainValidationException("A solicitação já foi submetida: corrija os campos obrigatórios da aba Dados para Oportunidade.", pendentes);
        // Só recalcula quando um dos riscos mudou: valor antigo de Risco Final, sem alteração, fica como está
        if (HUBRiscos.Mudou(clienteAntes, trabalhoAntes, RiscoCliente, RiscoTrabalho))
            Riscofinal = HUBRiscos.Final(RiscoCliente, RiscoTrabalho);
        // Inicial enviado sobre valor vazio (padrão da tela nova) não conta como escolha do HUB
        if (StatusCriacaoOportunidade == statusCriacaoAntes || (statusCriacaoAntes is null && StatusCriacaoOportunidade == HUBEtapas.StatusCriacaoInicial))
        {
            // "Não aplicável" automático (Client retention ou Reavaliação sem novo engagement) volta ao cálculo quando a regra deixa de valer
            if (StatusCriacaoOportunidade == HUBEtapas.NaoAplicavel && criacaoNaoAplicavelAntes
                && !HUBEtapas.StatusCriacaoNaoAplicavel(TipoRequisicao, AberturaNovoEngagement))
                StatusCriacaoOportunidade = null;
            AplicarStatusCriacao();
        }
        RegistrarAlteracao(usuarioEmail, agoraUtc);
        return conferirAba1;
    }

    private static readonly System.Reflection.PropertyInfo[] PropriedadesOcultasDoFilho = HUBOpportunityRules.OcultosDoExecutivoNoFilho
        .Select(c => typeof(HUBOpportunity).GetProperty(c) ?? throw new InvalidOperationException(c)).ToArray();

    // Campos da aba Dados para Oportunidade (tudo o que não é das abas seguintes nem vem do cadastro) e as splits, para saber se o HUB os alterou
    private static readonly System.Reflection.PropertyInfo[] PropriedadesAba1 = Escalares(typeof(HUBOpportunity))
        .Where(p => !HUBCamposPosSubmit.Campos.Contains(p.Name) && p.Name is not (nameof(GUP) or nameof(ClienteId) or nameof(Riscofinal))).ToArray();
    private static readonly System.Reflection.PropertyInfo[] PropriedadesSplit = Escalares(typeof(HUBOpportunitySplit))
        .Where(p => p.Name is not (nameof(HUBOpportunitySplit.SplitPercentage) or nameof(HUBOpportunitySplit.CreatedDate) or nameof(HUBOpportunitySplit.Ordem))).ToArray();

    private static IEnumerable<System.Reflection.PropertyInfo> Escalares(Type tipo)
        => tipo.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly)
            .Where(p => p.SetMethod is { IsPublic: true } && p.GetIndexParameters().Length == 0
                        && (p.PropertyType == typeof(string) || p.PropertyType.IsValueType));

    private List<object?> AssinaturaAba1()
    {
        // Mesma forma que a tela devolve: texto sem espaços nas pontas e em volta do ";", data sem hora, documento só com os dígitos
        static object? Normalizar(object? v) => v switch
        {
            string s when string.IsNullOrWhiteSpace(s) => null,
            string s => System.Text.RegularExpressions.Regex.Replace(s.Trim(), @"\s*;\s*", ";"),
            DateTime d => d.Date,
            _ => v
        };
        var valores = PropriedadesAba1.Select(p => p.Name == nameof(Documento) && HUBDocumento.Digitos(Documento) is { Length: > 0 } d ? d : Normalizar(p.GetValue(this))).ToList();
        foreach (var split in _splits.OrderBy(s => s.Ordem))
            valores.AddRange(PropriedadesSplit.Select(p => p.Name == nameof(HUBOpportunitySplit.GrowthPlatformsJson)
                ? HUBGrowthPlatforms.NormalizarJson(split.GrowthPlatformsJson) : Normalizar(p.GetValue(split))));
        valores.Add(_splits.Count);
        return valores;
    }

    // Automático só enquanto nulo ou Inicial; depois disso quem muda é o HUB
    private void AplicarStatusCriacao()
    {
        if (StatusCriacaoOportunidade is not (null or HUBEtapas.StatusCriacaoInicial))
            return;
        StatusCriacaoOportunidade = HUBEtapas.StatusCriacaoNaoAplicavel(TipoRequisicao, AberturaNovoEngagement) ? HUBEtapas.NaoAplicavel
            : HUBEtapas.OportunidadeJaCriada(OportunidadeJaCriada) && !string.IsNullOrWhiteSpace(JupiterOpportunityId) ? HUBEtapas.StatusCriacaoFinalizado
            : HUBEtapas.StatusCriacaoInicial;
    }

    // ID Oportunidade: criador ou HUB, em qualquer status, exceto excluída. Unicidade conferida antes, no caso de uso.
    public void DefinirIdIntegracao(string? valor, string usuarioEmail, bool perfilHub, DateTime agoraUtc)
    {
        if (ExclusaoLogica)
            throw new BusinessRuleException("Solicitação excluída não pode ser alterada.");
        if (!perfilHub && !string.Equals(CriadoPorEmail, usuarioEmail, StringComparison.OrdinalIgnoreCase))
            throw new AcessoNegadoException("Somente o criador da solicitação, a Central de Cadastro e o Administrador alteram o Número da Oportunidade.");

        JupiterOpportunityId = string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
        AplicarStatusCriacao();
        RegistrarAlteracao(usuarioEmail, agoraUtc);
    }

    public bool PodeEditarIdIntegracao(string usuarioEmail, bool perfilHub)
        => !ExclusaoLogica && (perfilHub || string.Equals(CriadoPorEmail, usuarioEmail, StringComparison.OrdinalIgnoreCase));

    // Botão "Salvar ID" (retorno da integração): só o HUB (18/11). O criador informa o número pelo Número da Oportunidade no rascunho.
    public bool PodeSalvarIdIntegracao(bool perfilHub) => !ExclusaoLogica && perfilHub;

    private void AuditarResponsaveisHub(string?[] antes, string usuarioEmail, DateTime agoraUtc)
    {
        string? Anterior(string campo) => antes[HUBCamposRestritos.Campos.ToList().FindIndex(c => c.Campo == campo)];

        if (!string.Equals(Anterior(nameof(ResponsavelCelula)), ResponsavelCelula, StringComparison.OrdinalIgnoreCase))
        {
            ResponsavelCelulaAlteradoPor = usuarioEmail;
            ResponsavelCelulaAlteradoEm = agoraUtc;
        }
        if (!string.Equals(Anterior(nameof(ResponsavelCSC)), ResponsavelCSC, StringComparison.OrdinalIgnoreCase))
        {
            ResponsavelCSCAlteradoPor = usuarioEmail;
            ResponsavelCSCAlteradoEm = agoraUtc;
        }
    }

    // Regras que o servidor aplica sobre o que veio da tela
    private void AplicarRegrasDerivadas()
    {
        // DRMS existente = Não: o número informado antes é apagado (a tela avisa antes)
        if (string.Equals(UtilizarDrmsExistente?.Trim(), "Não", StringComparison.OrdinalIgnoreCase))
            NumeroCaseDrms = null;

        // Validação do HUB só com DRMS existente = Sim; começa vazia (aguardando o HUB). Valor antigo vira o atual (Vinculado = Aprovado; Pendente = vazio)
        ValidacaoDrmsHub = string.Equals(UtilizarDrmsExistente?.Trim(), HUBEtapas.DrmsExistenteSim, StringComparison.OrdinalIgnoreCase)
            ? HUBEtapas.NormalizarValidacaoDrms(ValidacaoDrmsHub)
            : null;

        // Reavaliação do DRMS: Abertura de novo engagement só nesse tipo; Número do engagement de origem só com Abertura = Não
        if (!HUBEtapas.EhTipo(TipoRequisicao, HUBEtapas.TipoReavaliacaoDrms))
            AberturaNovoEngagement = null;
        if (!HUBEtapas.ReavaliacaoSemNovoEngagement(TipoRequisicao, AberturaNovoEngagement))
            NumeroEngagementOrigem = null;

        // Client retention e Reavaliação sem novo engagement não têm a pergunta "A oportunidade já foi criada?"
        if (!HUBEtapas.PerguntaOportunidadeJaCriada(TipoRequisicao, AberturaNovoEngagement))
            OportunidadeJaCriada = null;

        // Número do engagement só no tipo correspondente (a tela avisa antes de limpar)
        if (!HUBEtapas.EhTipo(TipoRequisicao, HUBEtapas.TipoEngagementFilho))
            NumeroEngagementPai = null;
        if (!HUBEtapas.EhTipo(TipoRequisicao, HUBEtapas.TipoAditivo))
            NumeroEngagementAditivo = null;

        // Probability (23/11): o valor enviado é gravado; vazio sai do Stage. Motivo e comentário só existem com Stage Closed
        Probability ??= HUBBasicInformation.Probabilidade(Stage);
        if (!HUBBasicInformation.EhClosed(Stage))
        {
            MotivoEncerramento = null;
            ComentarioEncerramento = null;
        }

        // Recurring: anos e valor anual só com Recurring = Yes (total = valor anual x anos); Competidor só com Closed Won ou Closed Lost
        if (!HUBBasicInformation.EhYes(Recurring))
        {
            RecurringAnos = null;
            RecurringValoresJson = null;
            ValorAnualRecorrente = null;
        }
        else if (ValorAnualRecorrente.HasValue && RecurringAnos > 0)
            ExpectedAmountBRL = ValorAnualRecorrente.Value * RecurringAnos.Value;
        if (!HUBBasicInformation.ExigeCompetidor(Stage))
            Competidor = null;

        // Split: percentual calculado, Access Type padrão e detalhes de Assets e Growth Platforms só com Yes
        foreach (var split in _splits)
        {
            split.SplitPercentage = HUBBasicInformation.PercentualDaSplit(split.SplitAmount, ExpectedAmountBRL);
            if (string.IsNullOrWhiteSpace(split.AccessType))
                split.AccessType = "Default";
            if (!HUBBasicInformation.EhYes(split.AreAssetsInvolved))
                split.AssetJson = null;
            split.GrowthPlatformsJson = HUBBasicInformation.EhYes(split.IncludesGrowthPlatforms) ? HUBGrowthPlatforms.NormalizarJson(split.GrowthPlatformsJson) : null;
        }

        // Predecessora só com Renew ou Expand
        if (!HUBBasicInformation.ExigePredecessora(OpportunityType))
            OportunidadePredecessora = null;

        // Alliance Partner e campos de Referral só com a origem correspondente
        if (!HUBBasicInformation.ExigeAlliancePartner(OrigemOportunidade))
            AlliancePartner = null;
        if (!HUBBasicInformation.TemReferralExterno(OrigemOportunidade))
            ReferralSourceCategory = PrimaryReferralSource = PrimaryReferralSourceContact = null;

        // Framework: valores e datas só com Parent = Yes; oportunidade Parent só com Child = Yes
        if (!HUBBasicInformation.EhYes(IsParentFrameworkAgreement))
        {
            ExpectedFrameworkAmount = null;
            FrameworkStartDate = null;
            FrameworkEndDate = null;
        }
        if (!HUBBasicInformation.EhYes(IsChildFrameworkAgreement))
            FrameworkParentOpportunity = null;
    }

    public void SubstituirSplits(IEnumerable<HUBOpportunitySplit> splits)
    {
        // Retorno da integração por posição; com linha removida a posição não identifica a split, e o valor não é levado
        var novas = splits.ToList();
        var anteriores = novas.Count >= _splits.Count ? _splits.GroupBy(s => s.Ordem).ToDictionary(g => g.Key, g => g.First()) : [];
        _splits.Clear();
        var ordem = 1;
        foreach (var split in novas)
        {
            split.Ordem = ordem++;
            if (anteriores.TryGetValue(split.Ordem, out var anterior))
                split.ManterRetornoIntegracao(anterior);
            _splits.Add(split);
        }
    }

    // Coleção substituída a cada salvar, como as splits; quem incluiu e quando ficam para o e-mail que continua na lista
    public void SubstituirTeamMembers(IEnumerable<HUBOpportunityTeamMember> membros)
    {
        var novos = membros.ToList();
        _teamMembersRecebidos = true;
        var anteriores = _teamMembers.GroupBy(m => m.UsuarioEmail, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        foreach (var membro in novos)
            if (anteriores.TryGetValue(membro.UsuarioEmail, out var anterior))
                membro.ManterCriacao(anterior);
        _teamMembers.Clear();
        _teamMembers.AddRange(novos);
    }

    // Pesquisa QSA: lista substituída a cada salvar do HUB; quem incluiu e quando ficam para a linha que continua (mesmo CPF e nome)
    public void SubstituirPesquisasQsa(IEnumerable<HUBOpportunityPesquisaQsa> itens, string usuarioEmail, DateTime agoraUtc)
    {
        var anteriores = _pesquisasQsa.ToList();
        var novos = itens.ToList();
        var ordem = 1;
        foreach (var item in novos)
        {
            item.Ordem = ordem++;
            var igual = anteriores.FirstOrDefault(a => a.Cpf == item.Cpf && string.Equals(a.NomeCompleto, item.NomeCompleto, StringComparison.OrdinalIgnoreCase));
            if (igual is null)
                item.RegistrarCriacao(usuarioEmail, agoraUtc);
            else
            {
                item.ManterCriacao(igual);
                anteriores.Remove(igual);
            }
        }
        _pesquisasQsa.Clear();
        _pesquisasQsa.AddRange(novos);
    }

    // Tipos de anexo marcados pelo HUB como não aplicáveis: a marcação que continua mantém quem marcou e quando
    public void DefinirAnexosNaoAplicaveis(IEnumerable<int> categorias, string usuarioEmail, DateTime agoraUtc)
    {
        var novas = categorias.Distinct().ToList();
        _anexosNaoAplicaveis.RemoveAll(a => !novas.Contains(a.CategoriaId));
        foreach (var c in novas.Where(c => _anexosNaoAplicaveis.All(a => a.CategoriaId != c)))
            _anexosNaoAplicaveis.Add(new HUBOpportunityAnexoNaoAplicavel { CategoriaId = c, MarcadoPorEmail = usuarioEmail, DataMarcacao = agoraUtc });
    }

    public void Submeter(string usuarioEmail, DateTime agoraUtc, bool perfilHub)
    {
        if (!PodeEditar)
            throw new BusinessRuleException("Esta solicitação já foi submetida.");

        var pendencias = HUBOpportunityRules.CamposObrigatoriosPendentes(this).Concat(HUBOpportunityRules.DccsDoExecutivoPendentes(this)).ToList();
        // Engagement filho pelo Executivo: campos dos Dados Gerais que ele não vê não são exigidos nem conferidos
        if (HUBOpportunityRules.DispensaOcultosDoExecutivo(TipoRequisicao, perfilHub))
            pendencias = pendencias.Where(p => !HUBOpportunityRules.OcultosDoExecutivoNoFilho.Contains(p.Campo)).ToList();
        if (pendencias.Count > 0)
            throw new DomainValidationException("A solicitação possui campos obrigatórios não preenchidos ou inválidos.", pendencias);

        StatusSolicitacao = (int)HUBOpportunityStatusEnum.Submetida;
        StatusAtendimento ??= HUBEtapas.AtendimentoAguardando;
        DataSubmissao = agoraUtc;
        RegistrarAlteracao(usuarioEmail, agoraUtc);
    }

    public void Excluir(string usuarioEmail, DateTime agoraUtc)
    {
        if (!PodeEditar)
            throw new BusinessRuleException("Somente rascunhos podem ser excluídos.");

        ExclusaoLogica = true;
        RegistrarAlteracao(usuarioEmail, agoraUtc);
    }

    private void RegistrarAlteracao(string usuarioEmail, DateTime agoraUtc)
    {
        ModificadoPorEmail = usuarioEmail;
        ModifiedDate = agoraUtc;

        foreach (var split in _splits.Where(s => s.CreatedDate == default))
            split.CreatedDate = agoraUtc;
        foreach (var membro in _teamMembers.Where(m => m.DataCriacao == default))
            membro.RegistrarCriacao(usuarioEmail, agoraUtc);
    }

    #endregion
}
