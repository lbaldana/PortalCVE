namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Tipo de documento pelo começo do texto da opção ("CNPJ (Matriz)", "CPF (Pes.Fis.)", "NIF (IWRF)") e dígitos de CPF e CNPJ
public static class HUBDocumento
{
    public const string Cnpj = "CNPJ", Cpf = "CPF", Nif = "NIF";

    public static string? Tipo(string? tipoDocumento)
    {
        var t = tipoDocumento?.Trim() ?? string.Empty;
        foreach (var tipo in new[] { Cnpj, Cpf, Nif })
            if (t.StartsWith(tipo, StringComparison.OrdinalIgnoreCase))
                return tipo;
        return null;
    }

    public static string Digitos(string? documento) => new((documento ?? string.Empty).Where(char.IsDigit).ToArray());

    // CPF para quem não é HUB: só os 4 últimos dígitos (***.***.*89-01)
    public static string? MascararCpf(string? cpf)
    {
        var d = Digitos(cpf);
        return string.IsNullOrWhiteSpace(cpf) ? cpf : d.Length == 11 ? $"***.***.*{d[7..9]}-{d[9..]}" : "***";
    }

    public static bool CpfMascarado(string? cpf) => cpf?.Contains('*') == true;

    public static bool Valido(string? tipo, string? documento)
    {
        var d = Digitos(documento);
        return tipo switch
        {
            Cnpj => d.Length == 14 && d.Distinct().Count() > 1 && d[12] - '0' == Dv(d[..12], [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2])
                    && d[13] - '0' == Dv(d[..13], [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]),
            Cpf => d.Length == 11 && d.Distinct().Count() > 1 && d[9] - '0' == Dv(d[..9], [10, 9, 8, 7, 6, 5, 4, 3, 2])
                   && d[10] - '0' == Dv(d[..10], [11, 10, 9, 8, 7, 6, 5, 4, 3, 2]),
            _ => true
        };
    }

    private static int Dv(string digitos, int[] pesos)
    {
        var resto = digitos.Select((c, i) => (c - '0') * pesos[i]).Sum() % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
