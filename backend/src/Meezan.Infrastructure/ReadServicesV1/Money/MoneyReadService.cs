using Meezan.Application.Common.Interfaces.Caching.V1;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.ReadServices;
using Meezan.Domain.Money.Rules.Facts;
using Meezan.Infrastructure.ReadServicesV1.Common;
using Meezan.Infrastructure.ReadServicesV1.Money.Rows;

namespace Meezan.Infrastructure.ReadServicesV1.Money;

internal sealed class MoneyReadService(ISqlConnectionFactory connections, IAppCache cache) : IMoneyReadService
{
    private const int UsualItems = 5;

    private const string HomeSql = MoneyFactsReader.Sql + """
        SELECT TOP (3) e.Id, e.ClientId, e.Amount, e.CategoryId, e.SpentOn AS [On], e.Note
        FROM money.Expenses e WHERE e.UserId = @UserId ORDER BY e.SpentOn DESC, e.Id DESC;

        SELECT e.SpentOn, SUM(e.Amount) AS Extras FROM money.Expenses e
        WHERE e.UserId = @UserId AND e.SpentOn >= DATEADD(month, -7, @Today) GROUP BY e.SpentOn;

        SELECT p.ReceivedOn FROM money.Payments p
        WHERE p.UserId = @UserId AND p.StartsPeriod = 1 AND p.ReceivedOn >= DATEADD(month, -7, @Today) ORDER BY p.ReceivedOn;
        """;

    private const string CategoriesSql = """
        SELECT c.Id, c.ParentId, c.Slug, CASE WHEN @Lang = 'en' THEN c.NameEn ELSE c.NameAr END AS Name, c.IsEssential, c.Keywords
        FROM money.ExpenseCategories c WHERE c.IsActive = 1 ORDER BY c.SortOrder, c.Id;
        """;

    private const string ExpensesSql = """
        SELECT e.Id, e.ClientId, e.Amount, e.CategoryId, e.SpentOn AS [On], e.Note
        FROM money.Expenses e
        WHERE e.UserId = @UserId AND (@From IS NULL OR e.SpentOn >= @From) AND (@To IS NULL OR e.SpentOn <= @To)
          AND (@CategoryId IS NULL OR e.CategoryId = @CategoryId OR e.CategoryId IN (SELECT c.Id FROM money.ExpenseCategories c WHERE c.ParentId = @CategoryId))
        ORDER BY e.SpentOn DESC, e.Id DESC OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY OPTION (RECOMPILE);

        SELECT COUNT(*) FROM money.Expenses e
        WHERE e.UserId = @UserId AND (@From IS NULL OR e.SpentOn >= @From) AND (@To IS NULL OR e.SpentOn <= @To)
          AND (@CategoryId IS NULL OR e.CategoryId = @CategoryId OR e.CategoryId IN (SELECT c.Id FROM money.ExpenseCategories c WHERE c.ParentId = @CategoryId))
        OPTION (RECOMPILE);
        """;

    /// <summary>The items recorded most in the last 90 days with the last amount paid, then the starter items until there are enough.</summary>
    private const string UsualSql = """
        SELECT TOP (@Count) u.CategoryId, u.LastAmount FROM (
            SELECT e.CategoryId, 1 AS IsOwn, COUNT(*) AS Times, 0 AS UsualRank,
                   (SELECT TOP (1) l.Amount FROM money.Expenses l WHERE l.UserId = @UserId AND l.CategoryId = e.CategoryId ORDER BY l.SpentOn DESC, l.Id DESC) AS LastAmount
            FROM money.Expenses e WHERE e.UserId = @UserId AND e.SpentOn >= DATEADD(day, -90, @Today) GROUP BY e.CategoryId
            UNION ALL
            SELECT c.Id, 0, 0, c.UsualRank, c.UsualAmount FROM money.ExpenseCategories c
            WHERE c.UsualRank IS NOT NULL AND c.IsActive = 1
              AND NOT EXISTS (SELECT 1 FROM money.Expenses e WHERE e.UserId = @UserId AND e.CategoryId = c.Id AND e.SpentOn >= DATEADD(day, -90, @Today))) u
        ORDER BY u.IsOwn DESC, u.Times DESC, u.UsualRank;
        """;

    public async Task<MoneyFacts> GetFactsAsync(string userId, DateOnly today, CancellationToken cancellationToken = default) =>
        await cache.GetOrCreateAsync($"money:facts:{userId}:{today:yyyyMMdd}", CachePolicy.User, [CacheTags.User(userId)], async token =>
        {
            await using var connection = await connections.OpenAsync(token);
            return await MoneyFactsReader.ReadAsync(connection, null, userId, today, token);
        }, cancellationToken);

    public async Task<HomeFacts> GetHomeAsync(string userId, DateOnly today, CancellationToken cancellationToken = default) =>
        await cache.GetOrCreateAsync($"money:home:{userId}:{today:yyyyMMdd}", CachePolicy.User, [CacheTags.User(userId)], async token =>
        {
            await using var connection = await connections.OpenAsync(token);
            await using var grid = await ReadSql.QueryManyAsync(connection, HomeSql, new { UserId = userId, Today = today }, null, token);
            var facts = await MoneyFactsReader.ReadAsync(grid, today);
            var recent = (await grid.ReadAsync<ExpenseRow>()).Select(e => e.ToDto()).ToList();
            var spent = (await grid.ReadAsync<SpentRow>()).Select(s => new DayTotal(s.SpentOn, s.Extras)).ToList();
            var starts = (await grid.ReadAsync<DateOnly>()).ToList();
            return new HomeFacts(facts, recent, spent, starts);
        }, cancellationToken);

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var language = ReadSql.Language;
        return await cache.GetOrCreateAsync<IReadOnlyList<CategoryDto>>($"money:categories:{language}", CachePolicy.Reference, [CacheTags.Categories], async token =>
        {
            await using var connection = await connections.OpenAsync(token);
            return [.. (await ReadSql.ListAsync<CategoryRow>(connection, CategoriesSql, new { Lang = language }, token)).Select(c => c.ToDto())];
        }, cancellationToken);
    }

    public async Task<PageDto<ExpenseDto>> GetExpensesAsync(string userId, ExpenseFilter filter, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        var parameters = new { UserId = userId, filter.From, filter.To, filter.CategoryId, Skip = (filter.Page - 1) * filter.PageSize, Take = filter.PageSize };
        await using var grid = await ReadSql.QueryManyAsync(connection, ExpensesSql, parameters, null, cancellationToken);
        var rows = (await grid.ReadAsync<ExpenseRow>()).Select(e => e.ToDto()).ToList();
        return new(rows, filter.Page, filter.PageSize, await grid.ReadSingleAsync<int>());
    }

    public async Task<IReadOnlyList<UsualExpenseDto>> GetUsualExpensesAsync(string userId, DateOnly today, CancellationToken cancellationToken = default) =>
        await cache.GetOrCreateAsync<IReadOnlyList<UsualExpenseDto>>($"money:usual:{userId}:{today:yyyyMMdd}", CachePolicy.User, [CacheTags.User(userId)], async token =>
        {
            await using var connection = await connections.OpenAsync(token);
            return await ReadSql.ListAsync<UsualExpenseDto>(connection, UsualSql, new { UserId = userId, Today = today, Count = UsualItems }, token);
        }, cancellationToken);
}
