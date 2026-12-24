using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Features.Dashboard.Common.Dtos;
using Meezan.Application.Features.Watchlist.Queries.GetAlerts;
using Meezan.Application.Features.Watchlist.Queries.GetFavourites;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Watch;

internal sealed class WatchReadService(ISqlConnectionFactory connections, IAppCache cache) : IWatchReadService
{
    private const string FavouritesSql = """
        SELECT CASE WHEN x.StockId IS NOT NULL THEN 'stock' ELSE 'fund' END AS Kind, COALESCE(s.Ticker, f.Code) AS Code,
               CASE WHEN @Lang = 'en' THEN COALESCE(s.NameEn, f.NameEn) ELSE COALESCE(s.NameAr, f.NameAr) END AS Name,
               COALESCE(s.Logo, f.Logo) AS Logo, COALESCE(q.Price, p.Price) AS Price, COALESCE(q.ChangePct, p.ChangePct) AS ChangePct
        FROM app.Favourites x
        LEFT JOIN market.Stocks s ON s.Id = x.StockId LEFT JOIN market.StockQuotes q ON q.StockId = s.Id
        LEFT JOIN market.Funds f ON f.Id = x.FundId LEFT JOIN market.FundPerformance p ON p.FundId = f.Id
        WHERE x.UserId = @UserId ORDER BY x.CreatedAt DESC, x.Id DESC;
        """;

    private const string AlertColumns = """
        SELECT a.Id, CASE WHEN a.StockId IS NOT NULL THEN 'stock' ELSE 'fund' END AS Kind, COALESCE(s.Ticker, f.Code) AS Code,
               CASE WHEN @Lang = 'en' THEN COALESCE(s.NameEn, f.NameEn) ELSE COALESCE(s.NameAr, f.NameAr) END AS Name,
               a.[Rule], a.Threshold, a.IsOn, COALESCE(q.Price, p.Price) AS Price
        FROM app.Alerts a
        LEFT JOIN market.Stocks s ON s.Id = a.StockId LEFT JOIN market.StockQuotes q ON q.StockId = s.Id
        LEFT JOIN market.Funds f ON f.Id = a.FundId LEFT JOIN market.FundPerformance p ON p.FundId = f.Id
        """;

    private const string AlertsSql = AlertColumns + " WHERE a.UserId = @UserId ORDER BY a.CreatedAt DESC, a.Id DESC;";

    /// <summary>A changed verdict cannot be seen in the current rows, so the sync job stamps those alerts and they show for a week.</summary>
    private const string ActiveSql = AlertColumns + """
         LEFT JOIN market.StockValuations v ON v.StockId = a.StockId
        WHERE a.UserId = @UserId AND a.IsOn = 1 AND (
            (a.[Rule] = N'priceAbove' AND COALESCE(q.Price, p.Price) >= a.Threshold) OR (a.[Rule] = N'priceBelow' AND COALESCE(q.Price, p.Price) <= a.Threshold)
            OR (a.[Rule] = N'belowFairValue' AND v.GapPct < 0) OR (a.[Rule] = N'shariahChanged' AND a.LastTriggeredAt >= DATEADD(day, -7, SYSUTCDATETIME())))
        ORDER BY a.CreatedAt DESC, a.Id DESC;
        """;

    public async Task<IReadOnlyList<FavouriteDto>> GetFavouritesAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return (await ReadSql.ListAsync<FavouriteRow>(connection, FavouritesSql, new { UserId = userId, Lang = ReadSql.Language }, cancellationToken)).ConvertAll(f => f.ToDto());
    }

    public async Task<IReadOnlyList<AlertDto>> GetAlertsAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return (await ReadSql.ListAsync<AlertRow>(connection, AlertsSql, new { UserId = userId, Lang = ReadSql.Language }, cancellationToken)).ConvertAll(a => a.ToDto());
    }

    public async Task<IReadOnlyList<NoticeDto>> GetActiveAlertsAsync(string userId, CancellationToken cancellationToken = default)
    {
        var language = ReadSql.Language;
        return await cache.ReadAsync(connections, $"watch:active:{CacheTags.User(userId)}:{language}", CachePolicy.User, [CacheTags.User(userId)], async (connection, token) =>
            (await ReadSql.ListAsync<AlertRow>(connection, ActiveSql, new { UserId = userId, Lang = language }, token)).ConvertAll(a => new NoticeDto(NoticeCode.Alert, NoticeLink.Market, a.Name, a.Price)), cancellationToken);
    }
}
