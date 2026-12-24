using System.Globalization;
using System.Text;

namespace Meezan.Application.Features.Users.Common.Helpers;

/// <summary>A CSV that opens right in Excel, Arabic included. One block per part, with its title above it.</summary>
public sealed class CsvFile
{
    private readonly StringBuilder _text = new();

    public void Block(string title, IEnumerable<string> header, IEnumerable<IEnumerable<object?>> rows)
    {
        if (_text.Length > 0) _text.Append("\r\n");
        Line([title]);
        Line(header);
        foreach (var row in rows) Line(row);
    }

    /// <summary>UTF-8 with the mark that Excel needs.</summary>
    public byte[] ToBytes() => [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(_text.ToString())];

    private void Line(IEnumerable<object?> cells) => _text.AppendJoin(',', cells.Select(Cell)).Append("\r\n");

    private static string Cell(object? value)
    {
        var text = value switch { null => "", DateOnly day => day.ToString("yyyy-MM-dd"), IFormattable number => number.ToString(null, CultureInfo.InvariantCulture), _ => value.ToString()! };
        // A spreadsheet would run a typed note that starts like a formula.
        if (value is string && text.Length > 0 && text[0] is '=' or '+' or '-' or '@' or '\t' or '\r') text = "'" + text;
        return text.AsSpan().IndexOfAny(",\"\r\n") >= 0 ? $"\"{text.Replace("\"", "\"\"")}\"" : text;
    }
}
