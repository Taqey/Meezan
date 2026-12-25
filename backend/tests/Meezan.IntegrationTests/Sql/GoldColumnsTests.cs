using Meezan.Infrastructure.Persistence.Sql;
using Meezan.IntegrationTests.Support;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Meezan.IntegrationTests.Sql;

/// <summary>GoldPricesAndGrams on a database of its own that already holds savings and a gold price.</summary>
public sealed class GoldColumnsTests : IAsyncLifetime
{
    private const string Before = "20261224185531_EmergencyFund";
    private const string Connection = $"Server=localhost;Database={TestDatabases.GoldName};Trusted_Connection=True;TrustServerCertificate=True";
    private const string Rows = "SELECT Kind + ' ' + CONVERT(nvarchar(20), Amount) + ' ' + COALESCE(Place, '-') FROM money.SavingsAccounts ORDER BY Id";

    public async Task InitializeAsync()
    {
        await using var context = NewContext();
        await context.Database.EnsureDeletedAsync();
        await MigrateAsync(Before);
    }

    public async Task DisposeAsync()
    {
        await using var context = NewContext();
        await context.Database.EnsureDeletedAsync();
    }

    [Fact]
    public async Task Nothing_that_is_there_changes_up_or_down()
    {
        await RunAsync("""
            INSERT [identity].Users (Id, UserName, CreatedAt, EmailConfirmed, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount) VALUES (N'a', N'a', SYSUTCDATETIME(), 1, 0, 0, 0, 0);
            INSERT money.SavingsAccounts (UserId, Kind, Amount, Place, CountsForEmergency, CreatedAt, UpdatedAt)
            VALUES (N'a', N'gold', 9000, N'jewellery', 0, SYSUTCDATETIME(), SYSUTCDATETIME()), (N'a', N'cash', 500, NULL, 1, SYSUTCDATETIME(), SYSUTCDATETIME());
            INSERT market.GoldQuotes (Karat, PricePerGram, PricedOn, Source, UpdatedAt) VALUES (21, 5600, '2026-12-23', N'Masrawy', SYSUTCDATETIME()), (24, 6400, '2026-12-23', N'Masrawy', SYSUTCDATETIME());
            """);
        string[] rows = ["gold 9000.00 jewellery", "cash 500.00 -"];

        await MigrateAsync(null);
        Assert.Equal(rows, await ListAsync(Rows));
        Assert.Equal(2, (await ListAsync("SELECT Kind FROM money.SavingsAccounts WHERE Grams IS NULL AND Karat IS NULL AND IsForWearing = 0")).Count);
        Assert.Equal(2, (await ListAsync("SELECT Source FROM market.GoldQuotes WHERE BuyPerGram IS NULL AND PricedAt IS NULL")).Count);
        await Assert.ThrowsAsync<SqlException>(() => RunAsync("UPDATE money.SavingsAccounts SET Grams = 5 WHERE Kind = N'gold'"));
        await Assert.ThrowsAsync<SqlException>(() => RunAsync("UPDATE money.SavingsAccounts SET Grams = 5, Karat = 21 WHERE Kind = N'cash'"));
        await Assert.ThrowsAsync<SqlException>(() => RunAsync("UPDATE market.GoldQuotes SET BuyPerGram = 5700 WHERE Karat = 21"));
        await RunAsync("UPDATE money.SavingsAccounts SET Grams = 5, Karat = 21 WHERE Kind = N'gold'");

        await MigrateAsync(Before);
        Assert.Equal(rows, await ListAsync(Rows));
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
