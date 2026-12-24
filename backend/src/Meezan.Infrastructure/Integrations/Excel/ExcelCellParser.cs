using ClosedXML.Excel;
using Meezan.Infrastructure.DataSources.Indices.MemberFiles;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Meezan.Infrastructure.Integrations.Excel;

public static class ExcelCellParser
{
    public static string ComputeTicker(string? reutersCode, string symbolCode)
    {
        if (!string.IsNullOrWhiteSpace(reutersCode))
        {
            var trimmed = reutersCode.Trim().TrimEnd('.');
            var dotIndex = trimmed.IndexOf('.');
            if (dotIndex > 0)
            {
                var prefix = trimmed.Substring(0, dotIndex).Trim();
                if (!string.IsNullOrWhiteSpace(prefix))
                {
                    return prefix.ToUpperInvariant();
                }
            }
            else if (!string.IsNullOrWhiteSpace(trimmed))
            {
                return trimmed.ToUpperInvariant();
            }
        }

        return (symbolCode ?? string.Empty).Trim().ToUpperInvariant();
    }

    public static decimal? ParseCellWeight(IXLCell cell)
    {
        if (cell.IsEmpty()) return null;

        bool isPercentFormatted = false;
        try
        {
            var numFormat = cell.Style.NumberFormat.Format;
            if (!string.IsNullOrEmpty(numFormat) && numFormat.Contains('%'))
            {
                isPercentFormatted = true;
            }
        }
        catch
        {
            // Ignore format inspection failure
        }

        if (cell.TryGetValue<decimal>(out var numVal))
        {
            return isPercentFormatted ? numVal * 100m : numVal;
        }

        if (cell.TryGetValue<double>(out var dblVal))
        {
            var dec = (decimal)dblVal;
            return isPercentFormatted ? dec * 100m : dec;
        }

        var text = cell.GetString().Trim();
        return string.IsNullOrWhiteSpace(text) ? null : ParseTextWeight(text);
    }

    public static decimal? ParseTextWeight(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;

        var cleaned = text.Trim().Replace("%", string.Empty).Trim();

        if (cleaned.Contains(',') && !cleaned.Contains('.'))
        {
            cleaned = cleaned.Replace(',', '.');
        }

        if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out var val))
        {
            return val;
        }

        if (double.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out var dbl))
        {
            return (decimal)dbl;
        }

        return null;
    }

    public static void NormalizeConstituentWeights(List<ParsedConstituentDto> constituents)
    {
        if (constituents == null || constituents.Count == 0) return;

        var itemsWithWeight = constituents.Where(c => c.Weight.HasValue && c.Weight.Value > 0).ToList();
        if (itemsWithWeight.Count == 0) return;

        var sectors = constituents
            .Select(c => c.SectorEn ?? c.SectorAr)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (sectors.Count > 1)
        {
            var groups = constituents.GroupBy(c => (c.SectorEn ?? c.SectorAr ?? string.Empty).Trim(), StringComparer.OrdinalIgnoreCase);
            foreach (var g in groups)
            {
                var groupWeights = g.Where(c => c.Weight.HasValue && c.Weight.Value > 0).ToList();
                if (groupWeights.Count == 0) continue;

                var groupSum = groupWeights.Sum(c => c.Weight!.Value);
                if (groupSum >= 0.90m && groupSum <= 1.10m)
                {
                    foreach (var item in groupWeights)
                    {
                        item.Weight = item.Weight!.Value * 100m;
                    }
                }
            }
            return;
        }

        var totalSum = itemsWithWeight.Sum(c => c.Weight!.Value);
        if (totalSum >= 0.90m && totalSum <= 1.10m)
        {
            foreach (var item in itemsWithWeight)
            {
                item.Weight = item.Weight!.Value * 100m;
            }
        }
    }

    public static string StripHtml(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        var stripped = Regex.Replace(input, @"<[^>]*>", string.Empty);
        return System.Net.WebUtility.HtmlDecode(stripped).Trim();
    }
}
