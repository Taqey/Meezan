using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Models.Stocks;
using System.Text;

namespace Meezan.Infrastructure.Integrations.Excel;

public class ExcelParserService : IExcelParserService
{
    public async Task<List<ParsedConstituentDto>> ParseIndexConstituentsAsync(
        Stream stream,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var ms = new MemoryStream();
        await stream.CopyToAsync(ms, cancellationToken);
        ms.Position = 0;

        if (IsHtmlFormat(ms))
        {
            ms.Position = 0;
            return HtmlTableIndexParser.Parse(ms);
        }

        ms.Position = 0;
        return OpenXmlIndexParser.Parse(ms);
    }

    private static bool IsHtmlFormat(Stream stream)
    {
        var buffer = new byte[512];
        int read = stream.Read(buffer, 0, buffer.Length);
        stream.Position = 0;
        if (read <= 0) return false;

        var prefix = Encoding.UTF8.GetString(buffer, 0, read).TrimStart();
        return prefix.StartsWith("<html", StringComparison.OrdinalIgnoreCase) ||
               prefix.StartsWith("<!DOCTYPE html", StringComparison.OrdinalIgnoreCase) ||
               prefix.StartsWith("<table", StringComparison.OrdinalIgnoreCase);
    }

    public static string ComputeTicker(string? reutersCode, string symbolCode)
        => ExcelCellParser.ComputeTicker(reutersCode, symbolCode);

    public static decimal? ParseTextWeight(string text)
        => ExcelCellParser.ParseTextWeight(text);
}
