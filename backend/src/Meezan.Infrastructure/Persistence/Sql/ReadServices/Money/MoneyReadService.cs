using Dapper;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Dashboard.Common.Models;
using Meezan.Application.Features.Expenses.Common.Dtos;
using Meezan.Application.Features.Expenses.Common.Models;
using Meezan.Application.Features.Expenses.Queries.GetBreakdown;
using Meezan.Application.Features.Expenses.Queries.GetCategories;
using Meezan.Application.Features.Expenses.Queries.GetUsualExpenses;
using Meezan.Application.Features.Savings.Common.Dtos;
using Meezan.Domain.Services.MoneyFacts;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Money.Rows;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money;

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

    private const string SpendingSql = """
        SELECT e.SpentOn, SUM(e.Amount) AS Total FROM money.Expenses e JOIN money.ExpenseCategories c ON c.Id = e.CategoryId
        WHERE e.UserId = @UserId AND e.SpentOn >= @From AND (@WithoutRent = 0 OR c.Slug <> N'rent') GROUP BY e.SpentOn;

        SELECT p.ReceivedOn FROM money.Payments p WHERE p.UserId = @UserId AND p.StartsPeriod = 1 AND p.ReceivedOn >= @From ORDER BY p.ReceivedOn;
        """;

    private const string GroupsSql = """
        SELECT c.ParentId AS CategoryId, SUM(e.Amount) AS Total, CAST(1 AS bit) AS HasChildren
        FROM money.Expenses e JOIN money.ExpenseCategories c ON c.Id = e.CategoryId
        WHERE e.UserId = @UserId AND e.SpentOn >= @From AND e.SpentOn < @Until AND (@WithoutRent = 0 OR c.Slug <> N'rent')
        GROUP BY c.ParentId ORDER BY Total DESC;
        """;

    private const string ItemsSql = """
        SELECT e.CategoryId, SUM(e.Amount) AS Total, CAST(0 AS bit) AS HasChildren
        FROM money.Expenses e JOIN money.ExpenseCategories c ON c.Id = e.CategoryId
        WHERE e.UserId = @UserId AND e.SpentOn >= @From AND e.SpentOn < @Until AND c.ParentId = @ParentId AND (@WithoutRent = 0 OR c.Slug <> N'rent')
        GROUP BY e.CategoryId ORDER BY Total DESC;
        """;

    private const string SavingsSql = """
        SELECT a.Id, a.Kind, a.Amount, a.Place, a.MaturesOn, a.CountsForEmergency
        FROM money.SavingsAccounts a WHERE a.UserId = @UserId AND a.RemovedAt IS NULL ORDER BY a.Id;
        """;

    public async Task<MoneyFacts> GetFactsAsync(string userId, DateOnly today, CancellationToken cancellationToken = default) =>
        await cache.GetOrCreateAsync($"money:facts:{CacheTags.User(userId)}:{today:yyyyMMdd}", CachePolicy.User, [CacheTags.User(userId)], async token =>
        {
            await using var connection = await connections.OpenAsync(token);
            return await MoneyFactsReader.ReadAsync(connection, null, userId, today, token);
        }, cancellationToken);

    public async Task<HomeFacts> GetHomeAsync(string userId, DateOnly today, CancellationToken cancellationToken = default) =>
        await cache.GetOrCreateAsync($"money:home:{CacheTags.User(userId)}:{today:yyyyMMdd}", CachePolicy.User, [CacheTags.User(userId)], async token =>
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
        await cache.GetOrCreateAsync<IReadOnlyList<UsualExpenseDto>>($"money:usual:{CacheTags.User(userId)}:{today:yyyyMMdd}", CachePolicy.User, [CacheTags.User(userId)], async token =>
        {
            await using var connection = await connections.OpenAsync(token);
            return await ReadSql.ListAsync<UsualExpenseDto>(connection, UsualSql, new { UserId = userId, Today = today, Count = UsualItems }, token);
        }, cancellationToken);

    public async Task<SpendingHistory> GetSpendingAsync(string userId, DateOnly from, bool withoutRent, CancellationToken cancellationToken = default) =>
        await cache.GetOrCreateAsync($"money:spending:{CacheTags.User(userId)}:{from:yyyyMMdd}:{withoutRent}", CachePolicy.User, [CacheTags.User(userId)], async token =>
        {
            await using var connection = await connections.OpenAsync(token);
            await using var grid = await ReadSql.QueryManyAsync(connection, SpendingSql, new { UserId = userId, From = from, WithoutRent = withoutRent }, null, token);
            var days = (await grid.ReadAsync<DayTotalRow>()).Select(d => new DayTotal(d.SpentOn, d.Total)).ToList();
            return new SpendingHistory(days, (await grid.ReadAsync<DateOnly>()).AsList());
        }, cancellationToken);

    public async Task<IReadOnlyList<BreakdownSliceDto>> GetBreakdownAsync(string userId, DateOnly from, DateOnly until, int? parentId, bool withoutRent, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return await ReadSql.ListAsync<BreakdownSliceDto>(connection, parentId is null ? GroupsSql : ItemsSql, new { UserId = userId, From = from, Until = until, ParentId = parentId, WithoutRent = withoutRent }, cancellationToken);
    }

    public async Task<IReadOnlyList<SavingsDto>> GetSavingsAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return [.. (await ReadSql.ListAsync<SavingsAccountRow>(connection, SavingsSql, new { UserId = userId }, cancellationToken)).Select(a => a.ToDto())];
    }
}
