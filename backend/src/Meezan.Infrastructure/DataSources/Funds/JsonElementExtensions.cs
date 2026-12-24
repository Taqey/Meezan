using System.Text.Json;

namespace Meezan.Infrastructure.DataSources.Funds;

internal static class JsonElementExtensions
{
    public static string GetPropertyOrDefault(this JsonElement element, string propertyName, string defaultValue)
    {
        if (element.TryGetProperty(propertyName, out var prop) && prop.ValueKind != JsonValueKind.Null && prop.ValueKind != JsonValueKind.Undefined)
        {
            return prop.ValueKind == JsonValueKind.Number
                ? prop.GetRawText()
                : prop.GetString() ?? defaultValue;
        }
        return defaultValue;
    }
}
