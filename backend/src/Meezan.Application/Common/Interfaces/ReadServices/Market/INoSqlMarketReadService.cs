using Meezan.Application.Features.NoSqlMarket.Dtos;

namespace Meezan.Application.Common.Interfaces.ReadServices.Market;

public interface INoSqlMarketReadService
{
    Task<NoSqlHealthDto> GetHealthAsync(CancellationToken cancellationToken);
    Task<NoSqlFundHistoryDto> GetFundHistoryAsync(string slug, string range, CancellationToken cancellationToken);
    Task<NoSqlSimilarFundsGraphDto> GetSimilarFundsGraphAsync(string slug, int depth, CancellationToken cancellationToken);
    Task<NoSqlStockSnapshotResultDto?> GetStockSnapshotAsync(string ticker, CancellationToken cancellationToken);
}
