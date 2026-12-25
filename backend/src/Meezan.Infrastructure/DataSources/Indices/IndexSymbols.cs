namespace Meezan.Infrastructure.DataSources.Indices;

/// <summary>Our code of an index to its name at the source.</summary>
internal static class IndexSymbols
{
    public const string Exchange = "EGX:";

    /// <summary>Their values come in the market scan.</summary>
    public static readonly IReadOnlyDictionary<string, string> Scanned = new Dictionary<string, string> { ["EGX30"] = "EGX30", ["EGX70"] = "EGX70EWI", ["EGX100"] = "EGX100EWI", ["TAMAYUZ"] = "TAMAYUZ" };

    /// <summary>Their values come over the socket only.</summary>
    public static readonly IReadOnlyDictionary<string, string> Streamed = new Dictionary<string, string> { ["EGX33"] = "SHARIAH", ["EGX35-LV"] = "EGX35-LV" };

    public static string? Find(string code) => Scanned.GetValueOrDefault(code) ?? Streamed.GetValueOrDefault(code);
}
