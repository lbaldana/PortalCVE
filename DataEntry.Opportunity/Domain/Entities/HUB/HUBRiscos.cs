namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Aba Riscos: risco final = o maior entre o do cliente e o do trabalho; acima de Normal, o PMR é obrigatório (documento de telas).
public static class HUBRiscos
{
    private const string Normal = "Normal";
    private static readonly string[] Ordem = [Normal, "Maior que o normal", "Muito maior que o normal"];

    private static int Nivel(string? valor) => Array.FindIndex(Ordem, o => string.Equals(o, valor?.Trim(), StringComparison.OrdinalIgnoreCase));

    public static string? Final(string? cliente, string? trabalho)
    {
        var maior = Math.Max(Nivel(cliente), Nivel(trabalho));
        return maior >= 0 ? Ordem[maior] : null;
    }

    public static bool ExigePmr(string? riscoFinal) => Nivel(riscoFinal) > 0;

    public static bool Mudou(string? clienteAntes, string? trabalhoAntes, string? cliente, string? trabalho)
        => !Igual(clienteAntes, cliente) || !Igual(trabalhoAntes, trabalho);

    private static bool Igual(string? a, string? b) => string.Equals(a?.Trim() ?? "", b?.Trim() ?? "", StringComparison.OrdinalIgnoreCase);
}
