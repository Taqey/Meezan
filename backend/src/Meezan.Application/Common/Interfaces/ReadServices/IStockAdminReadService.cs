using Meezan.Application.Common.Models;
using Meezan.Application.Features.Stocks.Common.Models;
using Meezan.Application.Features.Stocks.Queries.GetAdminSectors;
using Meezan.Application.Features.Stocks.Queries.GetAdminStock;
using Meezan.Application.Features.Stocks.Queries.GetAdminStocks;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IStockAdminReadService
{
    /// <param name="staleBefore">An older price needs attention.</param>
    Task<PageDto<AdminStockRowDto>> GetStocksAsync(AdminStockFilter filter, DateTime staleBefore, CancellationToken cancellationToken = default);
    Task<AdminStockDto?> GetStockAsync(string ticker, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminSectorDto>> GetSectorsAsync(CancellationToken cancellationToken = default);
}
