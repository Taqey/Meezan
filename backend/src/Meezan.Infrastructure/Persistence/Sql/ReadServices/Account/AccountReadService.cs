using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Features.Users.Common.Dtos;
using Meezan.Application.Features.Users.Common.Models;
using Meezan.Domain.Enums.Money;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Account;

internal sealed class AccountReadService(ISqlConnectionFactory connections, IAppCache cache) : IAccountReadService
{
    private const string AccountSql = """
        SELECT u.Email, u.TwoFactorEnabled, d.FirstName, d.LastName, d.BirthYear, d.Gender, d.Dependants, d.HasSecondIncome
        FROM [identity].Users u LEFT JOIN [identity].PersonalDetails d ON d.UserId = u.Id WHERE u.Id = @UserId;

        SELECT i.Kind FROM money.IncomeSources i WHERE i.UserId = @UserId ORDER BY i.Id;
        """;

    private const string ExpensesSql = """
        SELECT e.SpentOn, CASE WHEN @Lang = 'en' THEN c.NameEn ELSE c.NameAr END AS Category, e.Amount, e.Note
        FROM money.Expenses e JOIN money.ExpenseCategories c ON c.Id = e.CategoryId WHERE e.UserId = @UserId ORDER BY e.SpentOn DESC, e.Id DESC;
        """;

    private const string SettingsSql = """
        SELECT s.Language AS Lang, s.Theme, s.HideAmounts, s.NotifyDueDates, s.NotifyOverspend, s.NotifyPayday
        FROM app.UserSettings s WHERE s.UserId = @UserId;
        """;

    private const string NeedsDetailsSql = """
        SELECT u.Id FROM [identity].Users u WHERE u.Id = @UserId AND NOT EXISTS (SELECT 1 FROM [identity].PersonalDetails d WHERE d.UserId = u.Id);
        """;

    public async Task<bool> NeedsDetailsAsync(string userId, CancellationToken cancellationToken = default) =>
        await cache.ReadAsync(connections, $"account:needs-details:{CacheTags.User(userId)}", CachePolicy.User, [CacheTags.User(userId)], async (connection, token) =>
            await ReadSql.FirstAsync<string>(connection, NeedsDetailsSql, new { UserId = userId }, token) is not null, cancellationToken);

    public async Task<AccountDto?> GetAccountAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var grid = await ReadSql.QueryManyAsync(connection, AccountSql, new { UserId = userId }, null, cancellationToken);
        if (await grid.ReadFirstOrDefaultAsync<AccountRow>() is not { } row) return null;
        if (row.FirstName is null) return new(row.Email, row.TwoFactorEnabled, NeedsDetails: true);

        var kinds = (await grid.ReadAsync<string>()).Select(kind => Enum.Parse<IncomeKind>(kind, ignoreCase: true)).ToList();
        return new(row.Email, row.TwoFactorEnabled, new(row.FirstName, row.LastName, row.BirthYear, row.Gender, kinds, row.Dependants, row.HasSecondIncome));
    }

    public async Task<IReadOnlyList<ExportedExpense>> GetAllExpensesAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return (await ReadSql.ListAsync<ExportedRow>(connection, ExpensesSql, new { UserId = userId, Lang = ReadSql.Language }, cancellationToken)).ConvertAll(e => new ExportedExpense(e.SpentOn, e.Category, e.Amount, e.Note));
    }

    public async Task<UserSettingsDto?> GetSettingsAsync(string userId, CancellationToken cancellationToken = default) =>
        await cache.ReadAsync(connections, $"account:settings:{CacheTags.User(userId)}", CachePolicy.User, [CacheTags.User(userId)], (connection, token) =>
            ReadSql.FirstAsync<UserSettingsDto>(connection, SettingsSql, new { UserId = userId }, token), cancellationToken);
}
