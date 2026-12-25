using System.Text.Json;

namespace Meezan.Seed.Reference;

/// <summary>reference.json, carried inside the tool, so it is found wherever the tool runs.</summary>
internal static class ReferenceFile
{
    public static JsonElement Read()
    {
        using var stream = typeof(ReferenceFile).Assembly.GetManifestResourceStream("reference.json")!;
        using var document = JsonDocument.Parse(stream);
        return document.RootElement.Clone();
    }

    /// <summary>The same file that brings the constants of the tools to a database that is already running.</summary>
    public static string ToolRates()
    {
        using var reader = new StreamReader(typeof(ReferenceFile).Assembly.GetManifestResourceStream("tool-rates.sql")!);
        return reader.ReadToEnd();
    }
}
