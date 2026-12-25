using System.Text.Json;

namespace Meezan.Seed;

/// <summary>Reads the downloaded answers and the static files of the old site.</summary>
public sealed class SourceFiles(SeedOptions options)
{
    /// <summary>The <c>data</c> part of every answer in a folder. Empty files are answers that never came.</summary>
    public IEnumerable<(string Name, JsonElement Data)> Folder(string folder)
    {
        foreach (var file in Directory.EnumerateFiles(Path.Combine(options.MarketData, folder), "*.json").Order(StringComparer.Ordinal))
        {
            if (new FileInfo(file).Length == 0) continue;
            var data = Read(file).GetProperty("data");
            if (data.ValueKind == JsonValueKind.Object) yield return (Path.GetFileNameWithoutExtension(file), data);
        }
    }

    public JsonElement Market(string file) => Read(Path.Combine(options.MarketData, file)).GetProperty("data");

    public string Root => options.Repository;

    public JsonElement Repository(params string[] path) => Read(Path.Combine([options.Repository, .. path]));

    public bool IsPublicFile(string path) => File.Exists(Path.Combine([options.Repository, "web", "public", .. path.Split('/', StringSplitOptions.RemoveEmptyEntries)]));

    private static JsonElement Read(string file)
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(file));
        return document.RootElement.Clone();
    }
}
