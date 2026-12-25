using System.Text.Json;

namespace Meezan.Infrastructure.DataSources.Catalog;

/// <summary>
/// The daily sell price of 21 karat before our first reading. Our source shows its past only as a picture, so these days come from the public table of another site,
/// taken by hand once. They were compared with that picture and with the prices our source wrote in its reports: about 10 pounds apart, 0.2%.
/// </summary>
public static class GoldHistoryCatalog
{
    public static GoldHistoryFile File { get; } = Read();

    private static GoldHistoryFile Read()
    {
        using var file = typeof(GoldHistoryCatalog).Assembly.GetManifestResourceStream("GoldHistory.json")!;
        return JsonSerializer.Deserialize<GoldHistoryFile>(file, JsonSerializerOptions.Web)!;
    }
}
