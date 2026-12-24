using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.DataSources.Funds.Responses;
using Meezan.Infrastructure.DataSources.Http;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Meezan.Infrastructure.DataSources.Funds;

/// <summary>The existing SNDUK client in the new shape. One pause before every question about a single fund.</summary>
internal sealed class SndukFunds(SndukFundClient client, SourcePace pace, ILogger<SndukFunds> logger) : IFundSource
{
    private const string Everything = "ALL";
    private const string LastMonth = "1M";
    private const string ThreeYears = "3Y";

    public async Task<IReadOnlyList<SourceFund>> GetFundsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var answer = await client.GetFundListAsync(cancellationToken);
            return [.. (answer?.Funds ?? []).Where(f => !string.IsNullOrWhiteSpace(f.Code) && !string.IsNullOrWhiteSpace(f.Name)).DistinctBy(f => CodeOf(f)).Select(ToSource)];
        }
        catch (Exception exception) when (exception is HttpRequestException or System.Text.Json.JsonException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogWarning("The list of funds gave nothing ({Error}).", exception.GetType().Name);
            return [];
        }
    }

    public async Task<IReadOnlyList<PricePoint>> GetHistoryAsync(long id, bool onlyRecent, CancellationToken cancellationToken = default)
    {
        await Task.Delay(pace.BetweenPages, cancellationToken);
        var answer = await client.GetFundPerformanceAsync(id, onlyRecent ? LastMonth : Everything, cancellationToken);
        if (!onlyRecent && answer?.Data is not { Length: > 0 }) answer = await client.GetFundPerformanceAsync(id, ThreeYears, cancellationToken);
        return [.. (answer?.Data ?? []).Select(p => (Day: Day(p.Date), Price: Number(p.Price)))
            .Where(p => p is { Day: { DayOfWeek: not (DayOfWeek.Friday or DayOfWeek.Saturday) }, Price: > 0 })
            .DistinctBy(p => p.Day).OrderBy(p => p.Day).Select(p => new PricePoint(p.Day!.Value, p.Price!.Value))];
    }

    public async Task<SourceFundAnalysis?> GetAnalysisAsync(long id, CancellationToken cancellationToken = default)
    {
        await Task.Delay(pace.BetweenPages, cancellationToken);
        if (await client.GetFundAnalysisAsync(id, cancellationToken) is not { Scores: { } scores } answer) return null;
        var numbers = answer.RawMetrics;
        return new(new(Score(scores.Performance), Score(scores.Risk), Score(scores.Cost), Score(scores.Stability), Score(scores.Total), (double?)numbers?.Cagr, (double?)numbers?.SharpeRatio),
            Percent(numbers?.Volatility) is >= 0 and var volatility ? volatility : null, Percent(numbers?.MaxDrawdown) is >= 0 and <= 100 and var drop ? drop : null, Percent(numbers?.Consistency));
    }

    public async Task<IReadOnlyList<string>> GetSimilarAsync(long id, CancellationToken cancellationToken = default)
    {
        await Task.Delay(pace.BetweenPages, cancellationToken);
        return [.. ((await client.GetFundCompetingAsync(id, cancellationToken))?.Funds ?? []).Where(f => !string.IsNullOrWhiteSpace(f.Code)).Select(CodeOf).Distinct()];
    }

    private static SourceFund ToSource(SndukFundDto f) => new(
        f.Id, CodeOf(f), Text(f.Name, 250)!, Text(f.NameEn, 250), f.Type, Text(f.Currency, 3)?.ToUpperInvariant() is { Length: 3 } currency ? currency : "EGP", f.IsIslamic, f.IsActive ?? true,
        f.RiskLevel?.ToLowerInvariant() switch { "low" => 1, "medium" => 2, "high" => 3, _ => null }, Number(f.ManagementFee) is > 0 and <= 100 and var fee ? fee : null, Text(f.MinimumInvestment, 60), Day(f.InceptionDate),
        Text(f.AssetManagerCode, 50), Text(f.AssetManagerName, 150), Text(f.AssetManagerNameEn, 150), Text(f.Description, 4000), Text(f.DescriptionEn, 4000), Number(f.CurrentPrice) is > 0 and var price ? price : null,
        Percent(Number(f.Returns?.Y1)), Percent(Number(f.Returns?.Y3)), Number(f.Aum) is > 0 and var size ? size : null);

    private static string CodeOf(SndukFundDto fund) => fund.Code.Trim().ToUpperInvariant();

    private static string? Text(string? text, int longest) => string.IsNullOrWhiteSpace(text) ? null : text.Trim()[..Math.Min(text.Trim().Length, longest)];

    private static decimal? Number(string? text) => decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;

    private static decimal? Percent(decimal? value) => value is > -100_000 and < 100_000 ? decimal.Round(value.Value, 4) : null;

    private static double? Score(decimal? value) => value is >= 0 ? (double)value : null;

    /// <summary>The source sends either a day or a moment in UTC.</summary>
    private static DateOnly? Day(string? text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day
        : DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var moment) ? CairoTime.DayOf(moment.UtcDateTime) : null;
}
