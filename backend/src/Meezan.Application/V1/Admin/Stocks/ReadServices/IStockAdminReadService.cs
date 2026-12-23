using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Stocks.ReadServices;

public interface IStockAdminReadService
{
    /// <param name="staleBefore">An older price needs attention.</param>
    Task<PageDto<AdminStockRowDto>> GetStocksAsync(StockFilter filter, DateTime staleBefore, CancellationToken cancellationToken = default);
    Task<AdminStockDto?> GetStockAsync(string ticker, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminSectorDto>> GetSectorsAsync(CancellationToken cancellationToken = default);
}
