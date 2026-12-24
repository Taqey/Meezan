using Meezan.Infrastructure.DataSources.Catalog;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Meezan.Infrastructure.DataSources.Stocks.Page;

/// <summary>The page of one stock: its price today and the numbers of its accounts.</summary>
public sealed class StockPageClient(HttpClient http, ILogger<StockPageClient> logger)
{
    private const string UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36";

    public async Task<StockPageData?> GetAsync(string ticker, CancellationToken ct = default)
    {
        var url = DataProviders.StockPages.Url + ticker.ToUpperInvariant();

        const int retries = 2;

        for (int attempt = 0; attempt <= retries; attempt++)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Add("User-Agent", UserAgent);
                request.Headers.Add("Accept-Language", "ar,en;q=0.9");

                using var response = await http.SendAsync(request, ct);
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    logger.LogWarning("The page was not found for {Ticker} ({Url}).", ticker, url);
                    return new StockPageData(ticker, null, null, null, null, null, null, null, null, null, null, null, null, IsNotFound: true);
                }

                response.EnsureSuccessStatusCode();

                var html = await response.Content.ReadAsStringAsync(ct);
                return await StockPageParser.ParseAsync(ticker, html, ct);
            }
            catch (Exception ex)
            {
                if (attempt == retries)
                {
                    logger.LogWarning("Failed scraping market data for {Ticker} ({Url}) after {Attempts} attempts: {Error}",
                        ticker, url, retries + 1, ex.GetType().Name);
                    return null;
                }

                await Task.Delay(TimeSpan.FromSeconds(1.5), ct);
            }
        }

        return null;
    }
}
