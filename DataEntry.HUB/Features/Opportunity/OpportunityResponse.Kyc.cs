using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.HUB.Features.Opportunity;

public partial record OpportunityResponse
{
    public IReadOnlyList<ClienteAdicional> ClientesAdicionais { get; init; } = [];
    public IReadOnlyList<PesquisaAdicional> PesquisasAdicionais { get; init; } = [];
    public IReadOnlyList<PesquisaQsa> PesquisasQsa { get; init; } = [];
    public int? ClienteId { get; init; }
    public IReadOnlyList<int> AnexosNaoAplicaveis { get; init; } = [];
    public string? RiscoCliente { get; init; }
    public string? RiscoTrabalho { get; init; }
    public string? Riscofinal { get; init; }
    public long? NumEnvioPAF { get; init; }

    static partial void CompletarResposta(HUBOpportunity o, ref OpportunityResponse r)
    {
        r = r with
        {
            ClientesAdicionais = ListasKycJson.Ler<ClienteAdicional>(o.ClientesAdicionaisJson),
            PesquisasAdicionais = ListasKycJson.Ler<PesquisaAdicional>(o.PesquisasAdicionaisJson),
            RiscoCliente = o.RiscoCliente,
            RiscoTrabalho = o.RiscoTrabalho,
            Riscofinal = o.Riscofinal,
            NumEnvioPAF = o.NumEnvioPAF,
            BillingArrangements = LerBillingArrangements(o),
            OportunidadePredecessora = o.OportunidadePredecessora,
            RecurringValores = HUBSplitColecoesJson.Ler<decimal?>(o.RecurringValoresJson),
            TeamMembers = o.TeamMembers.Select(OpportunityTeamMember.From).ToList(),
            PesquisasQsa = o.PesquisasQsa.OrderBy(p => p.Ordem).Select(PesquisaQsa.From).ToList(),
            ClienteId = o.ClienteId,
            AnexosNaoAplicaveis = o.AnexosNaoAplicaveis.Select(a => a.CategoriaId).OrderBy(c => c).ToList()
        };
    }

    // Perfil que não é HUB: CPF das pesquisas só com os 4 últimos dígitos
    public OpportunityResponse ComCpfMascarado() => this with
    {
        PesquisasAdicionais = PesquisasAdicionais.Select(p => p with { Cpf = HUBDocumento.MascararCpf(p.Cpf) }).ToList(),
        PesquisasQsa = PesquisasQsa.Select(p => p with { Cpf = HUBDocumento.MascararCpf(p.Cpf) }).ToList()
    };
}
