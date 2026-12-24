using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Application.Features.Funds.Queries.GetAdminFund;
using Meezan.Application.Features.Funds.Queries.GetAdminFundCategories;
using Meezan.Application.Features.Funds.Queries.GetAdminFunds;
using Meezan.Application.Features.Funds.Queries.GetFundManagers;
using Meezan.Application.Features.Funds.Queries.GetFundSummary;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Funds;

internal sealed class FundAdminReadService(ISqlConnectionFactory connections, MeezanMongoContext mongo) : IFundAdminReadService
{
    /// <summary>A fund needs a look when it has no category, or sits on one that is split further.</summary>
    private const string AllSql = """
        SELECT f.Code, f.NameAr, f.NameEn, f.OfficialNameAr, m.Code AS ManagerCode, m.NameAr AS ManagerAr, m.NameEn AS ManagerEn, f.IsShariah, f.IsActive, c.Slug AS Category, p.Price, p.PriceOn,
               CAST(CASE WHEN a.Origin = N'manual' THEN 1 ELSE 0 END AS bit) AS IsManualCategory,
               CAST(CASE WHEN c.Id IS NULL OR EXISTS (SELECT 1 FROM market.FundCategories k WHERE k.ParentId = c.Id) THEN 1 ELSE 0 END AS bit) AS NeedsReview
        FROM market.Funds f JOIN market.AssetManagers m ON m.Id = f.AssetManagerId
        LEFT JOIN market.FundCategoryAssignments a ON a.FundId = f.Id LEFT JOIN market.FundCategories c ON c.Id = a.FundCategoryId
        LEFT JOIN market.FundPerformance p ON p.FundId = f.Id
        """;

    private const string FilteredSql = $"""
        FROM ({AllSql}) x
        WHERE (@Category IS NULL OR x.Category = @Category) AND (@Manager IS NULL OR x.ManagerCode = @Manager) AND (@Shariah IS NULL OR x.IsShariah = @Shariah)
          AND (@Active IS NULL OR x.IsActive = @Active) AND (@NeedsReview IS NULL OR x.NeedsReview = @NeedsReview)
          AND (@Like IS NULL OR x.Code LIKE @Like ESCAPE '\' OR x.NameAr LIKE @Like ESCAPE '\' OR x.NameEn LIKE @Like ESCAPE '\' OR x.OfficialNameAr LIKE @Like ESCAPE '\')
        """;

    private const string FundsSql = $"""
        SELECT x.Code, CASE WHEN @Lang = 'en' THEN x.NameEn ELSE x.NameAr END AS Name, CASE WHEN @Lang = 'en' THEN x.ManagerEn ELSE x.ManagerAr END AS Manager,
               x.IsShariah, x.IsActive, x.IsManualCategory, x.NeedsReview, x.Category, x.Price, x.PriceOn
        {FilteredSql}
        ORDER BY x.Code OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;

        SELECT COUNT(*) {FilteredSql};
        """;

    private const string SummarySql = $"""
        SELECT COUNT(*) AS Total, COALESCE(SUM(CASE WHEN x.IsActive = 1 THEN 1 END), 0) AS Active, COALESCE(SUM(CASE WHEN x.IsShariah = 1 THEN 1 END), 0) AS Shariah,
               COALESCE(SUM(CASE WHEN x.IsManualCategory = 1 THEN 1 END), 0) AS ManualCategory, COALESCE(SUM(CASE WHEN x.NeedsReview = 1 THEN 1 END), 0) AS NeedsReview,
               COALESCE(SUM(CASE WHEN x.Price IS NULL THEN 1 END), 0) AS WithoutPrice, MAX(x.PriceOn) AS LastPriceOn
        FROM ({AllSql}) x;
        """;

    private const string FundSql = """
        SELECT f.Code, f.OfficialNameAr, f.OfficialNameEn, f.DisplayName, f.DisplayNameEn, m.Code AS ManagerCode, c.Slug AS Category,
               CAST(CASE WHEN a.Origin = N'manual' THEN 1 ELSE 0 END AS bit) AS IsManualCategory, f.IsShariah, f.IsActive, f.Currency, f.RiskLevel, f.ManagementFeePct,
               f.MinimumAr, f.MinimumEn, f.InceptionOn, i.Code AS TracksIndex, f.Logo, p.Price, p.PriceOn, p.Return1Y, p.Return3Y, p.Score
        FROM market.Funds f JOIN market.AssetManagers m ON m.Id = f.AssetManagerId
        LEFT JOIN market.FundCategoryAssignments a ON a.FundId = f.Id LEFT JOIN market.FundCategories c ON c.Id = a.FundCategoryId
        LEFT JOIN market.Indices i ON i.Id = f.TracksIndexId LEFT JOIN market.FundPerformance p ON p.FundId = f.Id
        WHERE f.Code = @Code;
        """;

    private const string ManagersSql = """
        SELECT m.Code, m.NameAr, m.NameEn, m.Logo, (SELECT COUNT(*) FROM market.Funds f WHERE f.AssetManagerId = m.Id) AS Funds FROM market.AssetManagers m ORDER BY m.NameEn;
        """;

    private const string CategoriesSql = """
        SELECT c.Slug, p.Slug AS Parent, c.NameAr, c.NameEn, c.NoteAr, c.NoteEn, c.SortOrder,
               (SELECT COUNT(*) FROM market.FundCategoryAssignments a WHERE a.FundCategoryId = c.Id) AS Funds,
               (SELECT COUNT(*) FROM market.FundCategoryAssignments a WHERE a.FundCategoryId = c.Id AND a.Origin = N'manual') AS ManualFunds
        FROM market.FundCategories c LEFT JOIN market.FundCategories p ON p.Id = c.ParentId ORDER BY c.SortOrder, c.Id;
        """;

    public async Task<PageDto<AdminFundRowDto>> GetFundsAsync(AdminFundFilter filter, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        var parameters = new
        {
            Lang = ReadSql.Language,
            filter.Category,
            filter.Manager,
            filter.Shariah,
            filter.Active,
            filter.NeedsReview,
            Like = LikePattern.Contains(filter.Q),
            Skip = (filter.Page - 1) * filter.PageSize,
            Take = filter.PageSize,
        };
        await using var grid = await ReadSql.QueryManyAsync(connection, FundsSql, parameters, null, cancellationToken);
        var rows = (await grid.ReadAsync<AdminFundRow>()).Select(f => f.ToDto()).ToList();
        return new(rows, filter.Page, filter.PageSize, await grid.ReadSingleAsync<int>());
    }

    public async Task<AdminFundDto?> GetFundAsync(string code, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        if (await ReadSql.FirstAsync<AdminFundDetailRow>(connection, FundSql, new { Code = code }, cancellationToken) is not { } fund) return null;
        var texts = await mongo.FundDetails.Find(f => f.Id == fund.Code).Project(f => new { f.DescriptionAr, f.DescriptionEn }).FirstOrDefaultAsync(cancellationToken);
        return fund.ToDto(texts?.DescriptionAr, texts?.DescriptionEn);
    }

    public async Task<AdminFundSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return (await ReadSql.FirstAsync<AdminFundSummaryRow>(connection, SummarySql, null, cancellationToken))!.ToDto();
    }

    public async Task<IReadOnlyList<AdminManagerDto>> GetManagersAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return await ReadSql.ListAsync<AdminManagerDto>(connection, ManagersSql, null, cancellationToken);
    }

    public async Task<IReadOnlyList<AdminFundCategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return (await ReadSql.ListAsync<AdminFundCategoryRow>(connection, CategoriesSql, null, cancellationToken)).ConvertAll(c => c.ToDto());
    }
}
