using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.V1.Account.ReadServices;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Domain.Money;
using Meezan.Infrastructure.ReadServicesV1.Common;

namespace Meezan.Infrastructure.ReadServicesV1.Account;

internal sealed class AccountReadService(ISqlConnectionFactory connections) : IAccountReadService
{
    private const string AccountSql = """
        SELECT u.Email, u.TwoFactorEnabled, d.FirstName, d.LastName, d.BirthYear, d.Gender, d.Dependants, d.HasSecondIncome
        FROM [identity].Users u JOIN [identity].PersonalDetails d ON d.UserId = u.Id WHERE u.Id = @UserId;

        SELECT i.Kind FROM money.IncomeSources i WHERE i.UserId = @UserId ORDER BY i.Id;
        """;

    private const string SettingsSql = """
        SELECT s.Language AS Lang, s.Theme, s.HideAmounts, s.NotifyDueDates, s.NotifyOverspend, s.NotifyPayday
        FROM app.UserSettings s WHERE s.UserId = @UserId;
        """;

    public async Task<AccountDto?> GetAccountAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var grid = await ReadSql.QueryManyAsync(connection, AccountSql, new { UserId = userId }, null, cancellationToken);
        if (await grid.ReadFirstOrDefaultAsync<AccountRow>() is not { } row) return null;

        var kinds = (await grid.ReadAsync<string>()).Select(kind => Enum.Parse<IncomeKind>(kind, ignoreCase: true)).ToList();
        return new(row.Email, row.TwoFactorEnabled, new(row.FirstName, row.LastName, row.BirthYear, row.Gender, kinds, row.Dependants, row.HasSecondIncome));
    }

    public async Task<UserSettingsDto?> GetSettingsAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return await ReadSql.FirstAsync<UserSettingsDto>(connection, SettingsSql, new { UserId = userId }, cancellationToken);
    }
}
