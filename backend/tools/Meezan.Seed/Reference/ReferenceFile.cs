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
}
