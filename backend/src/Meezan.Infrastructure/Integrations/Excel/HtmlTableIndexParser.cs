using Meezan.Infrastructure.DataSources.Indices.MemberFiles;
using System.Text;
using System.Text.RegularExpressions;

namespace Meezan.Infrastructure.Integrations.Excel;

internal static class HtmlTableIndexParser
{
    public static List<ParsedConstituentDto> Parse(Stream stream)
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
                    tempMap[cellText] = col;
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

            if (string.IsNullOrWhiteSpace(symbolCode) &&
                string.IsNullOrWhiteSpace(nameAr) &&
                string.IsNullOrWhiteSpace(nameEn) &&
                string.IsNullOrWhiteSpace(reuters) &&
                string.IsNullOrWhiteSpace(sectorAr) &&
                string.IsNullOrWhiteSpace(sectorEn))
                continue;

            if (nameAr.Equals("TOTAL", StringComparison.OrdinalIgnoreCase) ||
                nameEn.Equals("TOTAL", StringComparison.OrdinalIgnoreCase) ||
                nameAr.Equals("المجموع", StringComparison.OrdinalIgnoreCase) ||
                nameAr.Equals("الإجمالي", StringComparison.OrdinalIgnoreCase))
                continue;

            if (string.IsNullOrWhiteSpace(symbolCode) && string.IsNullOrWhiteSpace(nameAr))
                continue;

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

        ExcelCellParser.NormalizeConstituentWeights(results);
        return results;
    }
}
