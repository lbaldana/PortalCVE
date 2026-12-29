using System.Globalization;

namespace DataEntry.Presentation.MVC.Helpers;

// Datas de auditoria do formulário: a API grava em UTC; a exportação mostra no horário de Brasília
public static class HubFusoHorario
{
    private static readonly TimeZoneInfo Brasilia = Obter();

    private static TimeZoneInfo Obter()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"); }
        catch (Exception e) when (e is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        }
    }

    // Texto da API sem fuso é UTC
    public static string DataHora(string? textoUtc)
        => DateTime.TryParse(textoUtc, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var utc)
            ? TimeZoneInfo.ConvertTimeFromUtc(utc, Brasilia).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)
            : "";
}
