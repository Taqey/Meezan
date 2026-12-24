using Meezan.Infrastructure.DataSources.Catalog;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.DataSources.Http;
using Meezan.Infrastructure.DataSources.Stocks.Page;

namespace Meezan.Infrastructure.DataSources.Stocks.Fundamentals;

internal sealed class StockFundamentalsSource(StockPageClient pages, SourcePace pace) : IStockFundamentalsSource
{
    public async Task<SourceStockFundamentals?> GetAsync(string ticker, CancellationToken cancellationToken = default)
    {
        await Task.Delay(pace.BetweenPages, cancellationToken);
        var page = await pages.GetAsync(ticker, cancellationToken);
        if (page is null || (page.Eps is null && page.BookValue is null && page.SharesOutstanding is not > 0)) return null;
        return new(page.Eps, page.BookValue, page.SharesOutstanding is > 0 and var shares ? (long)shares : null, page.NominalValue is > 0 ? page.NominalValue : null, DataProviders.StockPages.Name);
    }
}
