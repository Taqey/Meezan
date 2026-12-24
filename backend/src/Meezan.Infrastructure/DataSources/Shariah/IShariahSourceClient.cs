using Meezan.Infrastructure.DataSources.Shariah.Responses;

namespace Meezan.Infrastructure.DataSources.Shariah;

public interface IShariahSourceClient
{
    Task<List<ExternalStockMergedDto>> FetchMergedStocksAsync(CancellationToken cancellationToken = default);
}
