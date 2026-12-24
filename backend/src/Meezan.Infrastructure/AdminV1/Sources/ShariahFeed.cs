using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Domain.Market;
using Meezan.Infrastructure.DataSources.Shariah;
using Meezan.Infrastructure.DataSources.Shariah.Responses;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.AdminV1.Sources;

/// <summary>The existing client of the merged Shariah feed, in the new shape.</summary>
internal sealed class ShariahFeed(IShariahSourceClient client, ILogger<ShariahFeed> logger) : IShariahFeed
{
    private const int LongestNote = 1000;

    public async Task<IReadOnlyList<SourceShariah>> GetAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await client.FetchMergedStocksAsync(cancellationToken);
            return [.. items.GroupBy(x => x.Symbol.Trim().ToUpperInvariant()).Select(x => ToSource(x.Key, x.Last()))];
        }
        catch (Exception exception) when (exception is HttpRequestException or System.Text.Json.JsonException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogWarning("The Shariah feed gave nothing ({Error}).", exception.GetType().Name);
            return [];
        }
    }

    private static SourceShariah ToSource(string ticker, ExternalStockMergedDto item) => new(
        ticker, item.CoreActivityCompliant, Clean(item.CategoryAr, 200), Clean(item.Category, 200), Percent(item.SpHaramEarningPercentage), Percent(item.LoansPercentage),
        Percent(item.HaramEarningsPercentage), item.AaoifiHaramEarningPerShare is >= 0 ? item.AaoifiHaramEarningPerShare : null,
        [.. new[]
        {
            Opinion(ShariahSources.HalalBourse, item.HalalBourse), Opinion(ShariahSources.Musaffa, item.Musaffa), Opinion(ShariahSources.Kashif, item.Kashif),
            Opinion(ShariahSources.HalalInvest, item.HalalInvest), Opinion(ShariahSources.Thndr, item.Thndr)
        }.OfType<SourceOpinion>()]);

    private static SourceOpinion? Opinion(string source, ExternalSourceOpinionDto? said) => said is null ? null : new(
        source, said.Status switch { "compliant" => OpinionState.Compliant, "non_compliant" => OpinionState.NonCompliant, "mixed" => OpinionState.Mixed, _ => OpinionState.Unknown },
        Percent(said.Percentage), Clean(said.Note, LongestNote), Clean(said.PdfUrl, 400), said.LastUpdated is { } updated ? DateOnly.FromDateTime(updated) : null);

    private static decimal? Percent(decimal? value) => value is >= 0 and < 10000 ? value : null;

    private static string? Clean(string? text, int longest) => string.IsNullOrWhiteSpace(text) ? null : text.Trim()[..Math.Min(text.Trim().Length, longest)];
}
