using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Itens das coleções da split (colunas *Json da HUB.HUBOpportunitySplit, MUD-55)
public sealed record HUBSplitCrossBusinessOffering
{
    public string? CrossBusinessOfferingLevel1 { get; init; }
    public string? CrossBusinessOfferingLevel2 { get; init; }
    public decimal? CboLevel2Percentage { get; init; }

    [JsonIgnore] public bool Vazio => HUBSplitColecoesJson.Vazios(CrossBusinessOfferingLevel1, CrossBusinessOfferingLevel2) && CboLevel2Percentage is null;
}

public sealed record HUBSplitExternalSubcontractor
{
    public string? ExternalSubcontractor { get; init; }
    public decimal? FeesPaidToExternalSubcontractor { get; init; }

    [JsonIgnore] public bool Vazio => HUBSplitColecoesJson.Vazios(ExternalSubcontractor) && FeesPaidToExternalSubcontractor is null;
}

public sealed record HUBSplitGrowthPlatform
{
    public string? GrowthPlatformsProduct { get; init; }
    public decimal? Percentage { get; init; }
    public string? ResellDeal { get; init; }
    public string? ReferralDeal { get; init; }
    public decimal? ReferralFee { get; init; }
    public string? TotalResellContractDuration { get; init; }
    public decimal? TotalResellPurchasePrice { get; init; }

    [JsonIgnore] public bool Vazio => HUBSplitColecoesJson.Vazios(GrowthPlatformsProduct, ResellDeal, ReferralDeal, TotalResellContractDuration)
                                      && Percentage is null && ReferralFee is null && TotalResellPurchasePrice is null;
}

public sealed record HUBSplitAsset
{
    public string? AssetName { get; init; }
    public decimal? IndirectAssetServicesAmount { get; init; }
    public decimal? DirectAssetServicesAmount { get; init; }
    public decimal? DirectAssetOperateAmount { get; init; }
    public decimal? DirectAssetLicenseAmount { get; init; }
    public DateOnly? AssetLicenseStartDate { get; init; }
    public DateOnly? AssetLicenseEndDate { get; init; }

    [JsonIgnore] public bool Vazio => HUBSplitColecoesJson.Vazios(AssetName) && IndirectAssetServicesAmount is null && DirectAssetServicesAmount is null
                                      && DirectAssetOperateAmount is null && DirectAssetLicenseAmount is null
                                      && AssetLicenseStartDate is null && AssetLicenseEndDate is null;
}

// Growth Platforms (23/11, como no Júpiter): "Is this a Resell Deal?" = Resell ou Not Resell. Yes e No gravados antes valem como Resell e
// Not Resell (leitura tolerante; nenhum dado é convertido por script). Total Resell Contract Duration (Years): 1 a 10 ou One-time.
public static class HUBGrowthPlatforms
{
    public const string Resell = "Resell", NotResell = "Not Resell";
    public static readonly IReadOnlyList<string> Duracoes = ["1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "One-time"];

    public static string? NormalizarResell(string? valor) => valor?.Trim() switch
    {
        null or "" => valor,
        var v when v.Equals("Yes", StringComparison.OrdinalIgnoreCase) || v.Equals(Resell, StringComparison.OrdinalIgnoreCase) => Resell,
        var v when v.Equals("No", StringComparison.OrdinalIgnoreCase) || v.Equals(NotResell, StringComparison.OrdinalIgnoreCase) => NotResell,
        var v => v
    };

    public static bool EhResell(string? valor) => NormalizarResell(valor) == Resell;

    public static IReadOnlyList<HUBSplitGrowthPlatform> Ler(string? json)
        => HUBSplitColecoesJson.Ler<HUBSplitGrowthPlatform>(json).Select(i => i with { ResellDeal = NormalizarResell(i.ResellDeal) }).ToList();

    // Mesma lista com o Resell Deal no texto novo (assinatura da aba 1 e gravação)
    public static string? NormalizarJson(string? json)
        => string.IsNullOrWhiteSpace(json) ? json : HUBSplitColecoesJson.Gravar(Ler(json), i => i.Vazio);
}

// Lista JSON (camelCase, sem nulos, acentos sem escape). Item todo vazio é descartado; lista sem itens grava NULL e volta [].
public static class HUBSplitColecoesJson
{
    private static readonly JsonSerializerOptions Opcoes = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    public static bool Vazios(params string?[] textos) => textos.All(string.IsNullOrWhiteSpace);

    public static IReadOnlyList<T> Ler<T>(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];
        try { return JsonSerializer.Deserialize<List<T>>(json, Opcoes) ?? []; }
        catch (JsonException) { return []; }
    }

    public static string? Gravar<T>(IEnumerable<T>? itens, Func<T, bool> vazio)
    {
        var lista = itens?.Where(i => i is not null && !vazio(i)).ToList();
        return lista is { Count: > 0 } ? JsonSerializer.Serialize(lista, Opcoes) : null;
    }

    public static bool TemItens(string? json) => !string.IsNullOrWhiteSpace(json) && json.Trim() != "[]";
}
