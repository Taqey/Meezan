using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.DataSources.Http;
using Meezan.Infrastructure.DataSources.Stocks.Page;

namespace Meezan.Infrastructure.DataSources.Stocks.Fundamentals;

internal sealed class AccountsSource(MubasherScraperClient mubasher, SourcePace pace) : IAccountsSource
{
    public async Task<SourceAccounts?> GetAsync(string ticker, CancellationToken cancellationToken = default)
    {
        await Task.Delay(pace.BetweenPages, cancellationToken);
        var page = await mubasher.ScrapeMarketDataAsync(ticker, cancellationToken);
        if (page is null || (page.Eps is null && page.BookValue is null && page.SharesOutstanding is not > 0)) return null;
        return new(page.Eps, page.BookValue, page.SharesOutstanding is > 0 and var shares ? (long)shares : null, page.NominalValue is > 0 ? page.NominalValue : null, "Mubasher");
    }
}
