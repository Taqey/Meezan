using Meezan.Domain.Entities;

namespace Meezan.Infrastructure.Services.Funds.Sync;

internal static class FundSyncParsers
{
    public static FundType ParseFundType(string? type)
        => type?.ToLowerInvariant() switch
        {
            "balanced" => FundType.Balanced,
            "capital_preservation" => FundType.CapitalPreservation,
            "commodities" => FundType.Commodities,
            "equity" => FundType.Equity,
            "fixed_income" => FundType.FixedIncome,
            "fixed_income_usd" => FundType.FixedIncomeUsd,
            "gold" => FundType.Gold,
            "index" => FundType.Index,
            "money_market" => FundType.MoneyMarket,
            _ => FundType.Unknown
        };

    public static FundRiskLevel ParseRiskLevel(string? risk)
        => risk?.ToLowerInvariant() switch
        {
            "low" => FundRiskLevel.Low,
            "medium" => FundRiskLevel.Medium,
            "high" => FundRiskLevel.High,
            _ => FundRiskLevel.Unknown
        };

    public static decimal? ParseDecimal(string? value)
        => !string.IsNullOrWhiteSpace(value) && decimal.TryParse(value, out var result) ? result : null;

    public static DateTime? ParseDateTime(string? value)
        => !string.IsNullOrWhiteSpace(value) && DateTime.TryParse(value, out var result) ? result : null;

    public static decimal? NormalizeScore(decimal? score)
        => score is null or < 0 ? null : score;

    public static bool LogoExists(string relativePath)
    {
        var root = Environment.GetEnvironmentVariable("MEEZAN_LOGO_ROOT");
        if (string.IsNullOrWhiteSpace(root)) return false;
        try
        {
            return File.Exists(Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));
        }
        catch
        {
            return false;
        }
    }

    public static List<string> FormatDateRanges(IReadOnlyList<DateTime> sortedDates)
    {
        var ranges = new List<string>();
        if (sortedDates.Count == 0) return ranges;

        var ordered = sortedDates.Select(d => d.Date).Distinct().OrderBy(d => d).ToList();
        var rangeStart = ordered[0];
        var prev = ordered[0];

        for (int i = 1; i < ordered.Count; i++)
        {
            var curr = ordered[i];
            var gapDays = (curr - prev).TotalDays;
            var isWeekendBridge = gapDays <= 3 && prev.DayOfWeek == DayOfWeek.Thursday && curr.DayOfWeek == DayOfWeek.Sunday;
            if (gapDays <= 1 || isWeekendBridge)
            {
                prev = curr;
            }
            else
            {
                ranges.Add(rangeStart == prev ? rangeStart.ToString("yyyy-MM-dd") : $"{rangeStart:yyyy-MM-dd} إلى {prev:yyyy-MM-dd}");
                rangeStart = curr;
                prev = curr;
            }
        }

        ranges.Add(rangeStart == prev ? rangeStart.ToString("yyyy-MM-dd") : $"{rangeStart:yyyy-MM-dd} إلى {prev:yyyy-MM-dd}");
        return ranges;
    }
}
