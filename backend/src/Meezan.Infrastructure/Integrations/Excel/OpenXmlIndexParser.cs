using ClosedXML.Excel;
using Meezan.Infrastructure.DataSources.Indices.MemberFiles;

namespace Meezan.Infrastructure.Integrations.Excel;

internal static class OpenXmlIndexParser
{
    public static List<ParsedConstituentDto> Parse(Stream stream)
    {
        var results = new List<ParsedConstituentDto>();

        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheets.FirstOrDefault();
        if (worksheet == null) return results;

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
                    tempMap[text] = cell.Address.ColumnNumber;
            }

            if (ExcelHeaderDetector.HasConstituentHeaders(tempMap))
            {
                headerRow = row;
                headerMap = tempMap;
                break;
            }
        }

        if (headerRow == null) return results;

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
            var reuters = colReuters > 0 ? row.Cell(colReuters).GetString().Trim() : null;
            if (string.IsNullOrWhiteSpace(reuters)) reuters = null;
            var sectorAr = colSectorAr > 0 ? row.Cell(colSectorAr).GetString().Trim() : null;
            if (string.IsNullOrWhiteSpace(sectorAr)) sectorAr = null;
            var sectorEn = colSectorEn > 0 ? row.Cell(colSectorEn).GetString().Trim() : null;
            if (string.IsNullOrWhiteSpace(sectorEn)) sectorEn = null;

            decimal? weight = colWeight > 0 ? ExcelCellParser.ParseCellWeight(row.Cell(colWeight)) : null;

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

        ExcelCellParser.NormalizeConstituentWeights(results);
        return results;
    }
}
