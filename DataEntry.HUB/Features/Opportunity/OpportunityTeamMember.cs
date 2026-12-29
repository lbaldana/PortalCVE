using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.HUB.Features.Opportunity;

public record OpportunityTeamMember
{
    public string? UsuarioEmail { get; init; }
    public string? UsuarioNome { get; init; }
    public string? PapelOportunidade { get; init; }
    public decimal? ParticipacaoPercentual { get; init; }
    public string? PapelSalesCredit { get; init; }
    public decimal? SalesCreditPercentual { get; init; }
    public string? AcessoOportunidade { get; init; }
    public bool TeamAdmin { get; init; }
    public bool Ativo { get; init; } = true;

    public static OpportunityTeamMember From(HUBOpportunityTeamMember m) => new()
    {
        UsuarioEmail = m.UsuarioEmail, UsuarioNome = m.UsuarioNome, PapelOportunidade = m.PapelOportunidade, ParticipacaoPercentual = m.ParticipacaoPercentual,
        PapelSalesCredit = m.PapelSalesCredit, SalesCreditPercentual = m.SalesCreditPercentual, AcessoOportunidade = m.AcessoOportunidade, TeamAdmin = m.TeamAdmin, Ativo = m.Ativo
    };

    public HUBOpportunityTeamMember ParaEntidade() => new()
    {
        UsuarioEmail = UsuarioEmail!.Trim(), UsuarioNome = UsuarioNome, PapelOportunidade = PapelOportunidade, ParticipacaoPercentual = ParticipacaoPercentual,
        PapelSalesCredit = PapelSalesCredit, SalesCreditPercentual = SalesCreditPercentual, AcessoOportunidade = AcessoOportunidade, TeamAdmin = TeamAdmin, Ativo = Ativo
    };
}

public partial record OpportunityFields
{
    // Sem a lista no corpo, o que estava gravado fica
    public IReadOnlyList<OpportunityTeamMember>? TeamMembers { get; init; }

    private void CompletarTeamMembers(HUBOpportunity o)
    {
        if (TeamMembers is not null)
            o.SubstituirTeamMembers(TeamMembers.Where(m => !string.IsNullOrWhiteSpace(m.UsuarioEmail)).Select(m => m.ParaEntidade()));
    }
}

public partial record OpportunityResponse
{
    public IReadOnlyList<OpportunityTeamMember> TeamMembers { get; init; } = [];
}
