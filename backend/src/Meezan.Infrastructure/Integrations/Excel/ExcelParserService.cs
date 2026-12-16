using ClosedXML.Excel;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Models.Stocks;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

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
            return ParseHtmlTable(ms);
        }

        ms.Position = 0;
        return ParseOpenXmlExcel(ms);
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

    private static List<ParsedConstituentDto> ParseOpenXmlExcel(Stream stream)
    {
        var results = new List<ParsedConstituentDto>();

        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheets.FirstOrDefault();
        if (worksheet == null)
        {
            return results;
        }

        IXLRow? headerRow = null;
        var headerMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        for (int r = 1; r <= 15; r++)
        {
            var row = worksheet.Row(r);
            if (row.IsEmpty()) continue;

            var tempMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var cell in row.CellsUsed())
            {
                var text = cell.GetString().Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    tempMap[text] = cell.Address.ColumnNumber;
                }
            }

            if (ExcelHeaderDetector.HasConstituentHeaders(tempMap))
            {
                headerRow = row;
                headerMap = tempMap;
                break;
            }
        }

        if (headerRow == null)
        {
            return results;
        }

        int colSymbol = ExcelHeaderDetector.FindColumn(headerMap, "SYMBOL_CODE", "SYMBOL", "ISIN", "كود الترقيم الدولى", "كود الترقيم الدولي", "كود السهم");
        int colNameAr = ExcelHeaderDetector.FindColumn(headerMap, "SYMB_NAME_ARB", "NAME_ARB", "اسم الشركة", "الشركة", "اسم السهم");
        int colNameEn = ExcelHeaderDetector.FindColumn(headerMap, "SYMB_NAME_ENG", "NAME_ENG", "Company Name", "Security Name");
        int colReuters = ExcelHeaderDetector.FindColumn(headerMap, "REUTERS_CODE", "REUTERS", "كود رويترز", "Ticker");
        int colSectorAr = ExcelHeaderDetector.FindColumn(headerMap, "SECTOR_ARB", "القطاع");
        int colSectorEn = ExcelHeaderDetector.FindColumn(headerMap, "SECTOR_ENG", "Sector");
        int colWeight = ExcelHeaderDetector.FindWeightColumn(headerMap, out DateTime? extractedEffectiveDate);

        int startRow = headerRow.RowNumber() + 1;
        int lastRow = worksheet.LastRowUsed()?.RowNumber() ?? startRow;

        for (int r = startRow; r <= lastRow; r++)
        {
            var row = worksheet.Row(r);
            if (row.IsEmpty()) continue;

            var symbolCode = colSymbol > 0 ? row.Cell(colSymbol).GetString().Trim() : string.Empty;
            var nameAr = colNameAr > 0 ? row.Cell(colNameAr).GetString().Trim() : string.Empty;
            var nameEn = colNameEn > 0 ? row.Cell(colNameEn).GetString().Trim() : string.Empty;
            var reuters = colReuters > 0 ? (row.Cell(colReuters).GetString().Trim()) : null;
            if (string.IsNullOrWhiteSpace(reuters)) reuters = null;
            var sectorAr = colSectorAr > 0 ? (row.Cell(colSectorAr).GetString().Trim()) : null;
            if (string.IsNullOrWhiteSpace(sectorAr)) sectorAr = null;
            var sectorEn = colSectorEn > 0 ? (row.Cell(colSectorEn).GetString().Trim()) : null;
            if (string.IsNullOrWhiteSpace(sectorEn)) sectorEn = null;

            decimal? weight = null;
            if (colWeight > 0)
            {
                var cell = row.Cell(colWeight);
                weight = ExcelCellParser.ParseCellWeight(cell);
            }

            // Skip blank or TOTAL rows:
            // TOTAL row has only weight filled (symbolCode, nameAr, nameEn, reuters, sectorAr, sectorEn all empty)
            // or name explicitly says "TOTAL" / "المجموع" / "الإجمالي"
            if (string.IsNullOrWhiteSpace(symbolCode) &&
                string.IsNullOrWhiteSpace(nameAr) &&
                string.IsNullOrWhiteSpace(nameEn) &&
                string.IsNullOrWhiteSpace(reuters) &&
                string.IsNullOrWhiteSpace(sectorAr) &&
                string.IsNullOrWhiteSpace(sectorEn))
            {
                continue; // Blank or TOTAL row
            }

            if (nameAr.Equals("TOTAL", StringComparison.OrdinalIgnoreCase) ||
                nameEn.Equals("TOTAL", StringComparison.OrdinalIgnoreCase) ||
                nameAr.Equals("المجموع", StringComparison.OrdinalIgnoreCase) ||
                nameAr.Equals("الإجمالي", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            // Row must have at least an ISIN/SymbolCode OR an Arabic name
            if (string.IsNullOrWhiteSpace(symbolCode) && string.IsNullOrWhiteSpace(nameAr))
            {
                continue;
            }

            var ticker = ExcelCellParser.ComputeTicker(reuters, symbolCode);

            results.Add(new ParsedConstituentDto
            {
                Ticker = ticker,
                SymbolCode = symbolCode,
                NameAr = string.IsNullOrWhiteSpace(nameAr) ? (string.IsNullOrWhiteSpace(nameEn) ? ticker : nameEn) : nameAr,
                NameEn = string.IsNullOrWhiteSpace(nameEn) ? (string.IsNullOrWhiteSpace(nameAr) ? ticker : nameAr) : nameEn,
                ReutersCode = reuters,
                SectorAr = sectorAr,
                SectorEn = sectorEn,
                Weight = weight,
                EffectiveDate = extractedEffectiveDate,
                RowNumber = r
            });
        }

        // Apply column-level convention normalization to ensure weights are consistently in percentage points
        ExcelCellParser.NormalizeConstituentWeights(results);

        return results;
    }

    private static List<ParsedConstituentDto> ParseHtmlTable(Stream stream)
    {
        var results = new List<ParsedConstituentDto>();
        using var reader = new StreamReader(stream, Encoding.UTF8, true, 1024, leaveOpen: true);
        var html = reader.ReadToEnd();

        var rowMatches = Regex.Matches(html, @"<tr[^>]*>(.*?)</tr>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        if (rowMatches.Count == 0) return results;

        var headerMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        int headerRowIndex = -1;

        for (int i = 0; i < Math.Min(rowMatches.Count, 10); i++)
        {
            var trContent = rowMatches[i].Groups[1].Value;
            var cellMatches = Regex.Matches(trContent, @"<(th|td)[^>]*>(.*?)</\1>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            if (cellMatches.Count == 0) continue;

            var tempMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int col = 0; col < cellMatches.Count; col++)
            {
                var cellText = ExcelCellParser.StripHtml(cellMatches[col].Groups[2].Value);
                if (!string.IsNullOrEmpty(cellText))
                {
                    tempMap[cellText] = col;
                }
            }

            if (ExcelHeaderDetector.HasConstituentHeaders(tempMap))
            {
                headerMap = tempMap;
                headerRowIndex = i;
                break;
            }
        }

        if (headerRowIndex == -1) return results;

        int colSymbol = ExcelHeaderDetector.FindColumn(headerMap, "كود الترقيم الدولى", "كود الترقيم الدولي", "SYMBOL_CODE", "SYMBOL", "ISIN");
        int colReuters = ExcelHeaderDetector.FindColumn(headerMap, "كود رويترز", "REUTERS_CODE", "REUTERS");
        int colNameAr = ExcelHeaderDetector.FindColumn(headerMap, "اسم الشركة", "SYMB_NAME_ARB", "NAME_ARB");
        int colNameEn = ExcelHeaderDetector.FindColumn(headerMap, "SYMB_NAME_ENG", "NAME_ENG");
        int colSectorAr = ExcelHeaderDetector.FindColumn(headerMap, "القطاع", "SECTOR_ARB");
        int colSectorEn = ExcelHeaderDetector.FindColumn(headerMap, "SECTOR_ENG", "Sector");
        int colWeight = ExcelHeaderDetector.FindWeightColumn(headerMap, out DateTime? extractedEffectiveDate);

        for (int i = headerRowIndex + 1; i < rowMatches.Count; i++)
        {
            var trContent = rowMatches[i].Groups[1].Value;
            var cellMatches = Regex.Matches(trContent, @"<(th|td)[^>]*>(.*?)</\1>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            if (cellMatches.Count == 0) continue;

            string GetCell(int colIdx) =>
                colIdx >= 0 && colIdx < cellMatches.Count ? ExcelCellParser.StripHtml(cellMatches[colIdx].Groups[2].Value) : string.Empty;

            var symbolCode = GetCell(colSymbol).Trim();
            var reuters = GetCell(colReuters).Trim();
            if (string.IsNullOrWhiteSpace(reuters)) reuters = null;
            var nameAr = GetCell(colNameAr).Trim();
            var nameEn = GetCell(colNameEn).Trim();
            var sectorAr = GetCell(colSectorAr).Trim();
            if (string.IsNullOrWhiteSpace(sectorAr)) sectorAr = null;
            var sectorEn = GetCell(colSectorEn).Trim();
            if (string.IsNullOrWhiteSpace(sectorEn)) sectorEn = null;
            var weightStr = GetCell(colWeight).Trim();

            // Skip blank or TOTAL rows
            if (string.IsNullOrWhiteSpace(symbolCode) &&
                string.IsNullOrWhiteSpace(nameAr) &&
                string.IsNullOrWhiteSpace(nameEn) &&
                string.IsNullOrWhiteSpace(reuters) &&
                string.IsNullOrWhiteSpace(sectorAr) &&
                string.IsNullOrWhiteSpace(sectorEn))
            {
                continue;
            }

            if (nameAr.Equals("TOTAL", StringComparison.OrdinalIgnoreCase) ||
                nameEn.Equals("TOTAL", StringComparison.OrdinalIgnoreCase) ||
                nameAr.Equals("المجموع", StringComparison.OrdinalIgnoreCase) ||
                nameAr.Equals("الإجمالي", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(symbolCode) && string.IsNullOrWhiteSpace(nameAr))
            {
                continue;
            }

            // Null (not 0) when the file has no weight column at all.
            decimal? weight = colWeight >= 0 && !string.IsNullOrWhiteSpace(weightStr) ? (ExcelCellParser.ParseTextWeight(weightStr) ?? 0m) : null;
            var ticker = ExcelCellParser.ComputeTicker(reuters, symbolCode);

            results.Add(new ParsedConstituentDto
            {
                Ticker = ticker,
                SymbolCode = symbolCode,
                NameAr = string.IsNullOrWhiteSpace(nameAr) ? (string.IsNullOrWhiteSpace(nameEn) ? ticker : nameEn) : nameAr,
                NameEn = string.IsNullOrWhiteSpace(nameEn) ? (string.IsNullOrWhiteSpace(nameAr) ? ticker : nameAr) : nameEn,
                ReutersCode = reuters,
                SectorAr = sectorAr,
                SectorEn = sectorEn,
                Weight = weight,
                EffectiveDate = extractedEffectiveDate,
                RowNumber = i + 1
            });
        }

        // Apply column-level convention normalization
        ExcelCellParser.NormalizeConstituentWeights(results);

        return results;
    }

    public static string ComputeTicker(string? reutersCode, string symbolCode)
        => ExcelCellParser.ComputeTicker(reutersCode, symbolCode);

    public static decimal? ParseTextWeight(string text)
        => ExcelCellParser.ParseTextWeight(text);
}