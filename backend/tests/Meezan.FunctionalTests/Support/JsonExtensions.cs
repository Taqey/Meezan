using System.Text.Json;

namespace Meezan.FunctionalTests.Support;

public static class JsonExtensions
{
    public static decimal Number(this JsonElement element, string path) => element.At(path).GetDecimal();

    public static string Text(this JsonElement element, string path) => element.At(path).GetString()!;

    public static bool Has(this JsonElement element, string name) => element.TryGetProperty(name, out _);

    public static JsonElement At(this JsonElement element, string path) => path.Split('.').Aggregate(element, (at, name) => at.GetProperty(name));
}
