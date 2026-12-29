using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;

public record HUBOpportunityFiltro(int? Status, string? Termo, int? Etapa = null, string? Tipo = null, string? StatusCriacao = null, string? Atendimento = null, string? Analista = null);

public record OpportunityListItem(long Id, string? TituloOportunidade, string? Cliente, string? OpportunityLeaderNome,
    decimal? ExpectedAmountBRL, string? ContractingCurrency, int StatusSolicitacao, string StatusSolicitacaoDescricao,
    string? CriadoPorEmail, DateTime CreatedDate, DateTime? ModifiedDate, DateTime? DataSubmissao, bool PodeEditar,
    string? JupiterOpportunityId = null, int Etapa = 0, string? EtapaAtual = null, IReadOnlyList<StatusEtapa>? StatusEtapas = null, bool PodeEditarAbas = false,
    string? TipoRequisicao = null, string? StatusCriacaoOportunidade = null, string? StatusAtendimento = null,
    string? AnalistaAtendimentoNome = null, string? AnalistaAtendimentoEmail = null,
    string? Documento = null, string? ValidacaoDrmsHub = null, string? ModificadoPorEmail = null);

public record AnalistaResumo(string? Nome, string Email);

public record OpportunityResumo(int Total, int Rascunhos, int Submetidas);
