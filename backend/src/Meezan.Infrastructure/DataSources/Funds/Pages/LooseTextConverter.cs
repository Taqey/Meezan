using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Meezan.Infrastructure.DataSources.Funds.Pages;

/// <summary>The source writes the same field as a number for one fund and as text for another.</summary>
internal sealed class LooseTextConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType is JsonTokenType.String) return reader.GetString();
        if (reader.TokenType is JsonTokenType.Number) return reader.GetDecimal().ToString(CultureInfo.InvariantCulture);
        reader.Skip();
        return null;
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) => writer.WriteStringValue(value);
}
