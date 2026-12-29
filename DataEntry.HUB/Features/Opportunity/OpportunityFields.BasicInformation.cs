using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.HUB.Features.Opportunity;

public partial record OpportunityFields
{
    // Billing Arrangement com várias opções (coluna BillingArrangementJson)
    public IReadOnlyList<string>? BillingArrangements { get; init; }

    // Código da oportunidade predecessora (Opportunity Type Renew ou Expand); coluna existente, de volta à tela em 08/11
    public string? OportunidadePredecessora { get; init; }

    // Recurring: um valor por ano (coluna RecurringValoresJson); a lista vai só até a quantidade de anos informada
    public IReadOnlyList<decimal?>? RecurringValores { get; init; }

    private void CompletarBasicInformation(HUBOpportunity o)
    {
        o.OportunidadePredecessora = OportunidadePredecessora;
        // Campo por ano saiu da tela: sem a lista no corpo, o que estava gravado fica
        if (RecurringValores is not null)
        {
            var anos = Math.Clamp(RecurringAnos ?? 0, 0, HUBBasicInformation.RecurringAnosMaximo);
            var valores = RecurringValores.Take(anos).ToList();
            o.RecurringValoresJson = valores.Any(v => v.HasValue) ? System.Text.Json.JsonSerializer.Serialize(valores) : null;
        }

        var opcoes = BillingArrangements?
            .Where(Tem)
            .Select(v => v.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        // Lista vazia: NULL; mas "[]" quando a coluna antiga tem valor, para a leitura não voltar ao valor antigo
        o.BillingArrangementJson = ListasKycJson.Gravar(opcoes) ?? (Tem(o.BillingArrangement) ? "[]" : null);
    }
}
