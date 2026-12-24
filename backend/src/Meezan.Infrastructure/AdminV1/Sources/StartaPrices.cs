using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.Integrations.Scraping.Clients;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.AdminV1.Sources;

/// <summary>The companies table of Starta Markets: price and change only.</summary>
internal sealed class StartaPrices(HttpClient http, ILogger<StartaPrices> logger)
{
    private const string Url = "https://startamarkets.com/companies";

    public async Task<IReadOnlyList<SourceQuote>> GetAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken)
    {
        try
        {
            var companies = await StartaCompaniesHtmlParser.ParseAsync(await http.GetStringAsync(Url, cancellationToken), cancellationToken);
            var rows = companies.Where(x => x is { Price: > 0, IsStale: false }).DistinctBy(x => x.Symbol).ToDictionary(x => x.Symbol, StringComparer.OrdinalIgnoreCase);
            return [.. from ticker in tickers
                       let row = rows.GetValueOrDefault(ticker) ?? rows.GetValueOrDefault(TickerAliases.Starta.GetValueOrDefault(ticker, ticker))
                       where row is not null
                       select new SourceQuote(ticker, row.Price!.Value, row.ChangePct, null, null, null, null, null, null, "Starta")];
        }
        catch (Exception exception) when (exception is HttpRequestException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogWarning("Starta gave nothing ({Error}).", exception.GetType().Name);
            return [];
        }
    }
}
