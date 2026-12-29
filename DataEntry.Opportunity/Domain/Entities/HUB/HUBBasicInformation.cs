namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Regras locais de Basic Information (sem consulta a sistema externo)
public static class HUBBasicInformation
{
    // Probability pelo Stage; os demais Closed (Lost, Abandoned) = 0. Stage vazio ou fora da lista: sem valor.
    private static readonly Dictionary<string, int> Probabilidades = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Identified"] = 0, ["Contacted"] = 0, ["Qualified"] = 10, ["Request to Propose"] = 25,
        ["Proposal Submitted"] = 25, ["Orals"] = 50, ["Verbal Commit"] = 90, ["Closed Won"] = 100
    };

    // Antes do primeiro salvar a solicitação só pode nascer até Request to Propose; depois, qualquer Stage
    private static readonly HashSet<string> StagesIniciais = new(StringComparer.OrdinalIgnoreCase)
        { "Identified", "Contacted", "Qualified", "Request to Propose" };

    public static bool StagePermitidoNaCriacao(string? stage) => string.IsNullOrWhiteSpace(stage) || StagesIniciais.Contains(stage.Trim());

    // Oportunidade predecessora só com Opportunity Type Renew ou Expand
    public static bool ExigePredecessora(string? opportunityType)
        => opportunityType?.Trim() is { } t && (t.Equals("Renew", StringComparison.OrdinalIgnoreCase) || t.Equals("Expand", StringComparison.OrdinalIgnoreCase));

    // Source of Opportunity (16/11): Alliance Partner só com Alliance Partner Sourced; campos de Referral só com Referral - External
    public static bool ExigeAlliancePartner(string? origem) => string.Equals(origem?.Trim(), "Alliance Partner Sourced", StringComparison.OrdinalIgnoreCase);

    public static bool TemReferralExterno(string? origem) => string.Equals(origem?.Trim(), "Referral - External", StringComparison.OrdinalIgnoreCase);

    public static bool EhYes(string? valor) => string.Equals(valor?.Trim(), "Yes", StringComparison.OrdinalIgnoreCase);

    // Competidor só com Closed Won ou Closed Lost
    public static bool ExigeCompetidor(string? stage)
        => stage?.Trim() is { } s && (s.Equals("Closed Won", StringComparison.OrdinalIgnoreCase) || s.Equals("Closed Lost", StringComparison.OrdinalIgnoreCase));

    public const int RecurringAnosMaximo = 10;

    // Split Percentage = Split Amount / Total Global Opportunity Amount x 100, 2 casas; sem total ou fora da coluna (5,2): sem valor
    public static decimal? PercentualDaSplit(decimal? valorSplit, decimal? total)
    {
        if (valorSplit is null || total is null or <= 0m)
            return null;
        var p = decimal.Round(valorSplit.Value / total.Value * 100m, 2, MidpointRounding.AwayFromZero);
        return p is < 0m or > 999.99m ? null : p;
    }

    public static bool EhClosed(string? stage) => stage?.Trim().StartsWith("Closed", StringComparison.OrdinalIgnoreCase) == true;

    public static int? Probabilidade(string? stage)
    {
        if (string.IsNullOrWhiteSpace(stage))
            return null;
        if (Probabilidades.TryGetValue(stage.Trim(), out var p))
            return p;
        return EhClosed(stage) ? 0 : null;
    }
}
