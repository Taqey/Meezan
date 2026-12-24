using Meezan.Application.Features.Indices.Common.Dtos;
using Meezan.Application.Features.Shariah.Common.Models;
using Meezan.Application.Features.Shariah.Queries.GetStockShariah;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Common.Models;
using Meezan.Application.Features.Stocks.Queries.GetStock;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IStockReadService
{
    Task<IReadOnlyList<StockCard>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Without anything about the user. Null when there is no such stock.</summary>
    Task<StockDetailDto?> GetAsync(string ticker, CancellationToken cancellationToken = default);
    Task<ShariahReportDto?> GetShariahAsync(string ticker, CancellationToken cancellationToken = default);
    Task<PurificationRates?> GetPurificationRatesAsync(string ticker, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<IndexRowDto>> GetIndicesAsync(CancellationToken cancellationToken = default);

    /// <summary>Id, name and icon; counts and change come from the stocks.</summary>
    Task<IReadOnlyList<SectorRowDto>> GetSectorsAsync(CancellationToken cancellationToken = default);
    Task<StockMarks> GetMarksAsync(string userId, string ticker, CancellationToken cancellationToken = default);
}
