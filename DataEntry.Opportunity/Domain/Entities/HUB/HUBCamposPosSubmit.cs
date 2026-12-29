// Gerado por gerar_api_campos.py possubmit a partir do dicionário. Não editar à mão.
namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Campos das abas KYC-BCK, Independência, Riscos e Orçamento e os que só o HUB edita: os únicos gravados depois do submit (exceto pelo HUB e, com o status Pendente Engagement Team, pelo executivo: HUBOpportunity.Alterar).
public static class HUBCamposPosSubmit
{
    public static readonly IReadOnlyList<string> Campos =
    [
        nameof(HUBOpportunity.StatusCriacaoOportunidade),
        nameof(HUBOpportunity.AnalistaAtendimentoNome),
        nameof(HUBOpportunity.AnalistaAtendimentoEmail),
        nameof(HUBOpportunity.StatusAtendimento),
        nameof(HUBOpportunity.ValidacaoDrmsHub),
        nameof(HUBOpportunity.ComentarioValidacaoDrms),
        nameof(HUBOpportunity.ResponsavelCelula),
        nameof(HUBOpportunity.ResponsavelCSC),
        nameof(HUBOpportunity.StatusTextoBck),
        nameof(HUBOpportunity.StatusBck),
        nameof(HUBOpportunity.GupInformada),
        nameof(HUBOpportunity.ClientesAdicionaisJson),
        nameof(HUBOpportunity.PesquisasAdicionaisJson),
        nameof(HUBOpportunity.ConfirmacaoEnvolvidosBck),
        nameof(HUBOpportunity.SolicitacaoBCK),
        nameof(HUBOpportunity.DataInicio),
        nameof(HUBOpportunity.DataFim),
        nameof(HUBOpportunity.AnalistaResponsavel),
        nameof(HUBOpportunity.StatusTextoIndependencia),
        nameof(HUBOpportunity.StatusTextoRisco),
        nameof(HUBOpportunity.StatusTextoOrcamento),
        nameof(HUBOpportunity.StatusDesc),
        nameof(HUBOpportunity.StatusSrm),
        nameof(HUBOpportunity.StatusDccs),
        nameof(HUBOpportunity.StatusPmr),
        nameof(HUBOpportunity.StatusDrms),
        nameof(HUBOpportunity.StatusProposta),
        nameof(HUBOpportunity.StatusPaf),
        nameof(HUBOpportunity.StatusEngagement),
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
        nameof(HUBOpportunity.NumEnvioPAF),
        nameof(HUBOpportunity.NumeroEngagementCriado),
        nameof(HUBOpportunity.ReembolsoDespesas),
        nameof(HUBOpportunity.ReservadoTextoOrcamento),
        nameof(HUBOpportunity.CaseContinuanceDrms),
        nameof(HUBOpportunity.NumeroDrmsAnterior),
        nameof(HUBOpportunity.RiscoCliente),
        nameof(HUBOpportunity.RiscoTrabalho),
        nameof(HUBOpportunity.NumeroDCCs),
        nameof(HUBOpportunity.DataInicioDCCs),
        nameof(HUBOpportunity.DataFimDCCs),
        nameof(HUBOpportunity.AnalistaDCCs),
        nameof(HUBOpportunity.NumeroDMRs),
        nameof(HUBOpportunity.DataInicioDRMs),
        nameof(HUBOpportunity.DataFimDRMs),
        nameof(HUBOpportunity.LinkDccs),
        nameof(HUBOpportunity.ReservadoTextoDRMs),
    ];

    public static void Copiar(HUBOpportunity origem, HUBOpportunity destino)
    {
        destino.StatusCriacaoOportunidade = origem.StatusCriacaoOportunidade;
        destino.AnalistaAtendimentoNome = origem.AnalistaAtendimentoNome;
        destino.AnalistaAtendimentoEmail = origem.AnalistaAtendimentoEmail;
        destino.StatusAtendimento = origem.StatusAtendimento;
        destino.ValidacaoDrmsHub = origem.ValidacaoDrmsHub;
        destino.ComentarioValidacaoDrms = origem.ComentarioValidacaoDrms;
        destino.ResponsavelCelula = origem.ResponsavelCelula;
        destino.ResponsavelCSC = origem.ResponsavelCSC;
        destino.StatusTextoBck = origem.StatusTextoBck;
        destino.StatusBck = origem.StatusBck;
        destino.GupInformada = origem.GupInformada;
        destino.ClientesAdicionaisJson = origem.ClientesAdicionaisJson;
        destino.PesquisasAdicionaisJson = origem.PesquisasAdicionaisJson;
        destino.ConfirmacaoEnvolvidosBck = origem.ConfirmacaoEnvolvidosBck;
        destino.SolicitacaoBCK = origem.SolicitacaoBCK;
        destino.DataInicio = origem.DataInicio;
        destino.DataFim = origem.DataFim;
        destino.AnalistaResponsavel = origem.AnalistaResponsavel;
        destino.StatusTextoIndependencia = origem.StatusTextoIndependencia;
        destino.StatusTextoRisco = origem.StatusTextoRisco;
        destino.StatusTextoOrcamento = origem.StatusTextoOrcamento;
        destino.StatusDesc = origem.StatusDesc;
        destino.StatusSrm = origem.StatusSrm;
        destino.StatusDccs = origem.StatusDccs;
        destino.StatusPmr = origem.StatusPmr;
        destino.StatusDrms = origem.StatusDrms;
        destino.StatusProposta = origem.StatusProposta;
        destino.StatusPaf = origem.StatusPaf;
        destino.StatusEngagement = origem.StatusEngagement;
        destino.CondicoesIndependencia = origem.CondicoesIndependencia;
        destino.ClienteConstaDesc = origem.ClienteConstaDesc;
        destino.DataPesquisa = origem.DataPesquisa;
        destino.LinkSrm = origem.LinkSrm;
        destino.IdSrm = origem.IdSrm;
        destino.NomeLcsp = origem.NomeLcsp;
        destino.AcaoASerTomada = origem.AcaoASerTomada;
        destino.ReservadoTextoDESCSRM = origem.ReservadoTextoDESCSRM;
        destino.DataEnvioSRM = origem.DataEnvioSRM;
        destino.DccsExistente = origem.DccsExistente;
        destino.DescricaoOportunidadePt = origem.DescricaoOportunidadePt;
        destino.DescricaoOportunidadeIngles = origem.DescricaoOportunidadeIngles;
        destino.NumEnvioPAF = origem.NumEnvioPAF;
        destino.NumeroEngagementCriado = origem.NumeroEngagementCriado;
        destino.ReembolsoDespesas = origem.ReembolsoDespesas;
        destino.ReservadoTextoOrcamento = origem.ReservadoTextoOrcamento;
        destino.CaseContinuanceDrms = origem.CaseContinuanceDrms;
        destino.NumeroDrmsAnterior = origem.NumeroDrmsAnterior;
        destino.RiscoCliente = origem.RiscoCliente;
        destino.RiscoTrabalho = origem.RiscoTrabalho;
        destino.NumeroDCCs = origem.NumeroDCCs;
        destino.DataInicioDCCs = origem.DataInicioDCCs;
        destino.DataFimDCCs = origem.DataFimDCCs;
        destino.AnalistaDCCs = origem.AnalistaDCCs;
        destino.NumeroDMRs = origem.NumeroDMRs;
        destino.DataInicioDRMs = origem.DataInicioDRMs;
        destino.DataFimDRMs = origem.DataFimDRMs;
        destino.LinkDccs = origem.LinkDccs;
        destino.ReservadoTextoDRMs = origem.ReservadoTextoDRMs;
    }
}
