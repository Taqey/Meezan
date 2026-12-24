using Meezan.Infrastructure.Persistence.Sql;
using Meezan.IntegrationTests.Support;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Meezan.IntegrationTests.Sql;

/// <summary>The data move of the EmergencyFund migration, on a database of its own that starts one migration earlier.</summary>
public sealed class EmergencyFundMoveTests : IAsyncLifetime
{
    private const string Before = "20261224141704_NoPayday";
    private const string Connection = $"Server=localhost;Database={TestDatabases.MoveName};Trusted_Connection=True;TrustServerCertificate=True";

    public async Task InitializeAsync()
    {
        await using var context = NewContext();
        await context.Database.EnsureDeletedAsync();
        await context.GetService<IMigrator>().MigrateAsync(Before);
    }

    public async Task DisposeAsync()
    {
        await using var context = NewContext();
        await context.Database.EnsureDeletedAsync();
    }

    [Fact]
    public async Task Only_what_was_transferred_and_is_still_there_moves_and_nobodys_total_changes()
    {
        // owner: 1,600 transferred and nothing else. mixed: 5,000 of cash, 1,000 transferred. spent: 1,000 transferred, 300 left. saver: cash only.
        await RunAsync("""
            INSERT [identity].Users (Id, UserName, CreatedAt, EmailConfirmed, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
            SELECT v.Id, v.Id, SYSUTCDATETIME(), 1, 0, 0, 0, 0 FROM (VALUES (N'owner'), (N'mixed'), (N'spent'), (N'saver')) v (Id);
            INSERT money.SavingsAccounts (UserId, Kind, Amount, CountsForEmergency, CreatedAt, UpdatedAt)
            VALUES (N'owner', N'cash', 1600, 1, SYSUTCDATETIME(), SYSUTCDATETIME()), (N'mixed', N'cash', 6000, 1, SYSUTCDATETIME(), SYSUTCDATETIME()),
                   (N'spent', N'cash', 300, 1, SYSUTCDATETIME(), SYSUTCDATETIME()), (N'saver', N'cash', 20000, 1, SYSUTCDATETIME(), SYSUTCDATETIME()), (N'owner', N'gold', 9000, 0, SYSUTCDATETIME(), SYSUTCDATETIME());
            INSERT money.SavingsMovements (UserId, Kind, InHandChange, SavingsChange, SavingsAccountId, MovedOn, CreatedAt)
            SELECT a.UserId, v.Kind, -v.Amount, v.Amount, a.Id, '2026-12-24', SYSUTCDATETIME()
            FROM (VALUES (N'owner', N'transfer', 1600), (N'mixed', N'transfer', 600), (N'mixed', N'transfer', 400), (N'spent', N'transfer', 1000), (N'spent', N'cover', -700), (N'saver', N'leftover', 500)) v (UserId, Kind, Amount)
            JOIN money.SavingsAccounts a ON a.UserId = v.UserId AND a.Kind = N'cash';
            """);

        await MigrateAsync(null);

        Assert.Equal(["mixed 1000.00", "owner 1600.00", "spent 300.00"], await ListAsync("SELECT UserId + ' ' + CONVERT(nvarchar(20), Amount) FROM money.EmergencyAccounts ORDER BY UserId"));
        Assert.Equal(["mixed cash 5000.00", "owner gold 9000.00", "saver cash 20000.00", "spent cash 0.00"], await ListAsync("SELECT UserId + ' ' + Kind + ' ' + CONVERT(nvarchar(20), Amount) FROM money.SavingsAccounts WHERE RemovedAt IS NULL ORDER BY UserId"));
        Assert.Equal(["400.00", "600.00", "1000.00", "1600.00"], await ListAsync("SELECT CONVERT(nvarchar(20), EmergencyChange) FROM money.SavingsMovements WHERE Kind = N'transfer' AND SavingsChange = 0 AND SavingsAccountId IS NULL ORDER BY EmergencyChange"));
        Assert.Equal(["-700.00", "500.00"], await ListAsync("SELECT CONVERT(nvarchar(20), SavingsChange) FROM money.SavingsMovements WHERE Kind <> N'transfer' AND SavingsAccountId IS NOT NULL ORDER BY SavingsChange"));

        await MigrateAsync(Before);

        Assert.Equal(["mixed 6000.00", "owner 10600.00", "saver 20000.00", "spent 300.00"], await ListAsync("SELECT UserId + ' ' + CONVERT(nvarchar(20), SUM(Amount)) FROM money.SavingsAccounts WHERE RemovedAt IS NULL GROUP BY UserId ORDER BY UserId"));
    }

    private static MeezanDbContext NewContext() => new(new DbContextOptionsBuilder<MeezanDbContext>().UseMeezanSqlServer(Connection).Options);

    private static async Task MigrateAsync(string? target)
    {
        await using var context = NewContext();
        await context.GetService<IMigrator>().MigrateAsync(target);
    }

    private static async Task RunAsync(string sql)
    {
        await using var connection = new SqlConnection(Connection);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<List<string>> ListAsync(string sql)
    {
        await using var context = NewContext();
        return await context.Database.SqlQueryRaw<string>(sql).ToListAsync();
    }
}
