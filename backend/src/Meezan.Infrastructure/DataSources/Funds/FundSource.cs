using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.DataSources.Funds.Pages;
using Meezan.Infrastructure.DataSources.Http;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Meezan.Infrastructure.DataSources.Funds;

/// <summary>Funds in our shape. One pause before every page.</summary>
internal sealed class FundSource(FundPageClient client, SourcePace pace, ILogger<FundSource> logger) : IFundSource
{
    public async Task<IReadOnlyList<string>> GetPagesAsync(CancellationToken cancellationToken = default) =>
        await AskAsync(client.GetListAsync, cancellationToken) is { } html ? FundPageParser.ReadList(html) : [];

    public async Task<SourceFund?> GetAsync(string page, CancellationToken cancellationToken = default) =>
        await AskAsync(token => client.GetPageAsync(page, token), cancellationToken) is { } html && FundPageParser.ReadFund(html) is { } fund ? ToSource(fund, page) : null;

    private async Task<string?> AskAsync(Func<CancellationToken, Task<string?>> ask, CancellationToken cancellationToken)
    {
        await Task.Delay(pace.BetweenPages, cancellationToken);
        try
        {
            return await ask(cancellationToken);
        }
        catch (Exception exception) when (exception is HttpRequestException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogWarning("A page of the funds gave nothing ({Error}).", exception.GetType().Name);
            return null;
        }
    }

    private static SourceFund ToSource(FundPageFund f, string page) => new(
        f.Id, f.Code!.Trim().ToUpperInvariant(), Text(f.Name, 250)!, Text(f.NameEn, 250), f.Type, Text(f.Currency, 3)?.ToUpperInvariant() is { Length: 3 } currency ? currency : "EGP", f.IsIslamic, f.IsActive ?? true,
        f.RiskLevel?.ToLowerInvariant() switch { "low" => 1, "medium" => 2, "high" => 3, _ => null }, Number(f.ManagementFee) is > 0 and <= 100 and var fee ? fee : null, Text(f.MinimumInvestment, 60), Day(f.InceptionDate),
        Text(f.AssetManager?.Code, 50), Text(f.AssetManager?.Name, 150), Text(f.AssetManager?.NameEn, 150), Text(f.Description, 4000), Text(f.DescriptionEn, 4000),
        Number(f.CurrentPrice) is > 0 and var price ? price : null, Day(f.LastPriceUpdate), page, Number(f.Aum) is > 0 and var size ? size : null, Text(f.Country, 2)?.ToUpperInvariant());

    private static string? Text(string? text, int longest) => string.IsNullOrWhiteSpace(text) ? null : text.Trim()[..Math.Min(text.Trim().Length, longest)];

    private static decimal? Number(string? text) => decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;

    /// <summary>Only a plain day counts. A moment would be of the site, not of the price.</summary>
    private static DateOnly? Day(string? text) => DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;
}
