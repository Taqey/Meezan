using Meezan.Application.Common.Results;

namespace Meezan.Application.Common.Interfaces.Admin;

public interface IMarketDataAdminService
{
    Task<IReadOnlyList<AdminStockLookupItem>> GetAllStocksForLookupAsync(CancellationToken ct = default);
    Task<IReadOnlyList<StockDataStatusItem>> GetAllDataStatusesAsync(CancellationToken ct = default);
    Task<Result<StockDataStatusItem>> UpdateDataStatusAsync(string ticker, string dataStatus, CancellationToken ct = default);
    Task<Result<ManualMarketDataUpdateResponse>> UpdateMarketDataAsync(string ticker, ManualMarketDataUpdateRequest request, CancellationToken ct = default);
}
