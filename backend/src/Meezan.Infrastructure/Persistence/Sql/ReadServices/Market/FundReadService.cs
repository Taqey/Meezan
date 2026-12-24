using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Application.Features.Funds.Queries.GetFund;
using Meezan.Application.Features.Funds.Queries.GetFundAbout;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Market.Rows;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Market;

internal sealed class FundReadService(ISqlConnectionFactory connections, MeezanMongoContext mongo, IPriceSeriesReadService prices, IAppCache cache) : IFundReadService
{
    private const string AllSql = """
        SELECT f.Code, f.NameAr, f.NameEn, f.Logo, c.Slug AS Category, f.IsShariah, CAST(CASE WHEN f.TracksIndexId IS NULL THEN 0 ELSE 1 END AS bit) AS TracksIndex,
               p.ReturnYtd, f.ManagementFeePct AS Fee, p.Score
        FROM market.Funds f
        JOIN market.FundCategoryAssignments a ON a.FundId = f.Id
        JOIN market.FundCategories c ON c.Id = a.FundCategoryId
        LEFT JOIN market.FundPerformance p ON p.FundId = f.Id
        WHERE f.IsActive = 1;
        """;

    private const string OneSql = """
        SELECT f.Code, f.NameAr, f.NameEn, f.Logo, f.IsShariah, f.Currency, f.ManagementFeePct AS Fee,
               CASE WHEN @Lang = 'en' THEN c.NameEn ELSE c.NameAr END AS CategoryName,
               CASE WHEN @Lang = 'en' THEN m.NameEn ELSE m.NameAr END AS Manager,
               p.Price, p.PriceOn, p.ChangePct, p.ReturnYtd, p.Return3M, p.Return6M
        FROM market.Funds f
        JOIN market.AssetManagers m ON m.Id = f.AssetManagerId
        LEFT JOIN market.FundCategoryAssignments a ON a.FundId = f.Id
        LEFT JOIN market.FundCategories c ON c.Id = a.FundCategoryId
        LEFT JOIN market.FundPerformance p ON p.FundId = f.Id
        WHERE f.Code = @Code AND f.IsActive = 1;
        """;

    private const string CategoriesSql = """
        SELECT c.Slug, p.Slug AS Parent, CASE WHEN @Lang = 'en' THEN c.NameEn ELSE c.NameAr END AS Name, CASE WHEN @Lang = 'en' THEN c.NoteEn ELSE c.NoteAr END AS Note
        FROM market.FundCategories c LEFT JOIN market.FundCategories p ON p.Id = c.ParentId ORDER BY c.SortOrder, c.Id;
        """;

    private const string FavouriteSql = "SELECT COUNT(*) FROM app.Favourites x JOIN market.Funds f ON f.Id = x.FundId WHERE x.UserId = @UserId AND f.Code = @Code;";

    public async Task<IReadOnlyList<FundCard>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await cache.ReadAsync(connections, "market:funds", CachePolicy.Market, [CacheTags.Funds], async (connection, token) =>
            (await ReadSql.ListAsync<FundRow>(connection, AllSql, null, token)).ConvertAll(r => r.ToCard()), cancellationToken);

    public async Task<IReadOnlyList<FundCategoryNode>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var language = ReadSql.Language;
        return await cache.ReadAsync(connections, $"market:fund-categories:{language}", CachePolicy.Reference, [CacheTags.Funds], (connection, token) =>
            ReadSql.ListAsync<FundCategoryNode>(connection, CategoriesSql, new { Lang = language }, token), cancellationToken);
    }

    public async Task<FundDetailDto?> GetAsync(string code, CancellationToken cancellationToken = default)
    {
        var (key, language) = (code.ToUpperInvariant(), ReadSql.Language);
        return await cache.ReadAsync<FundDetailDto?>(connections, $"market:fund:{key}:{language}", CachePolicy.Detail, [CacheTags.Fund(key)], async (connection, token) =>
            await ReadSql.FirstAsync<FundRow>(connection, OneSql, new { Code = key, Lang = language }, token) is { } row
                ? row.ToDetail(await prices.OfferedAsync(PriceSeriesKind.Fund, row.Code, token))
                : null, cancellationToken);
    }

    public async Task<FundText> GetAboutAsync(string code, CancellationToken cancellationToken = default)
    {
        var found = await mongo.FundDetails.Find(f => f.Id == code).Project(f => new { f.DescriptionAr, f.DescriptionEn, f.Limits, f.Rules, f.Papers, f.Similar }).FirstOrDefaultAsync(cancellationToken);
        if (found is null) return FundText.None;
        var english = ReadSql.IsEnglish;
        return new(
            english ? found.DescriptionEn ?? found.DescriptionAr : found.DescriptionAr,
            [.. (found.Limits ?? []).Select(x => new FundLimitDto(english ? x.NameEn : x.NameAr, (decimal)x.Min, (decimal)x.Max, x.IsDefensive, english ? x.NoteEn : x.NoteAr))],
            [.. (found.Rules ?? []).Select(x => english ? x.En : x.Ar)],
            [.. (found.Papers ?? []).Select(x => new FundDocumentDto(x.Url, english ? x.NameEn : x.NameAr))],
            found.Similar ?? []);
    }

    public async Task<bool> IsFavouriteAsync(string userId, string code, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return await ReadSql.FirstAsync<int>(connection, FavouriteSql, new { UserId = userId, Code = code }, cancellationToken) > 0;
    }
}
