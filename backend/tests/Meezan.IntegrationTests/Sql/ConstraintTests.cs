using Meezan.IntegrationTests.Support;
using Microsoft.Data.SqlClient;

namespace Meezan.IntegrationTests.Sql;

/// <summary>Raw SQL on purpose: the database must hold even when the code is wrong.</summary>
[Collection(SqlCollection.Name)]
public sealed class ConstraintTests(SqlDatabase database)
{
    [Theory]
    [InlineData("CK_Expenses_Amount", "INSERT money.Expenses (UserId, ClientId, CategoryId, Amount, SpentOn, CreatedAt) VALUES (@user, 'a', @category, 0, '2026-12-01', SYSUTCDATETIME())")]
    [InlineData("FK_Expenses_ExpenseCategories_CategoryId", "INSERT money.Expenses (UserId, ClientId, CategoryId, Amount, SpentOn, CreatedAt) VALUES (@user, 'b', -1, 5, '2026-12-01', SYSUTCDATETIME())")]
    [InlineData("FK_Expenses_Users_UserId", "INSERT money.Expenses (UserId, ClientId, CategoryId, Amount, SpentOn, CreatedAt) VALUES ('nobody', 'c', @category, 5, '2026-12-01', SYSUTCDATETIME())")]
    [InlineData("CK_Payments_Kind", "INSERT money.Payments (UserId, ClientId, Kind, Amount, ReceivedOn, StartsPeriod, Destination, CreatedAt) VALUES (@user, 'a', 'gift', 5, '2026-12-01', 0, 'keep', SYSUTCDATETIME())")]
    [InlineData("CK_IncomeSources_Payday", "INSERT money.IncomeSources (UserId, Kind, FromDay, ToDay, UpdatedAt) VALUES (@user, 'daily', 1, 3, SYSUTCDATETIME())")]
    [InlineData("CK_IncomeSources_Payday", "INSERT money.IncomeSources (UserId, Kind, FromDay, ToDay, UpdatedAt) VALUES (@user, 'salary', 28, 32, SYSUTCDATETIME())")]
    [InlineData("CK_IncomeSources_Payday", "INSERT money.IncomeSources (UserId, Kind, FromDay, UpdatedAt) VALUES (@user, 'salary', 28, SYSUTCDATETIME())")]
    [InlineData("CK_Periods_Dates", "INSERT money.Periods (UserId, StartOn, EndOn, StartedBy, CarriedIn) VALUES (@user, '2026-12-01', '2026-12-01', 'payment', 0)")]
    [InlineData("UX_Periods_OneOpenPerUser", "INSERT money.Periods (UserId, StartOn, StartedBy, CarriedIn) VALUES (@user, '2026-11-01', 'payment', 0), (@user, '2026-12-01', 'payment', 0)")]
    [InlineData("CK_Commitments_Gameya", "INSERT money.Commitments (UserId, Type, Amount, EveryMonths, NextDue, DueDayKnown, AlreadyReserved, ReservedFrom, CreatedAt) VALUES (@user, 'gameya', 1000, 1, '2027-01-01', 1, 0, '2026-12-01', SYSUTCDATETIME())")]
    [InlineData("CK_Commitments_PaymentsLeft", "INSERT money.Commitments (UserId, Type, Amount, EveryMonths, NextDue, DueDayKnown, AlreadyReserved, ReservedFrom, CreatedAt, PaymentsLeft, PaymentsTotal) VALUES (@user, 'car', 1000, 1, '2027-01-01', 1, 0, '2026-12-01', SYSUTCDATETIME(), 13, 12)")]
    [InlineData("CK_Commitments_EveryMonths", "INSERT money.Commitments (UserId, Type, Amount, EveryMonths, NextDue, DueDayKnown, AlreadyReserved, ReservedFrom, CreatedAt) VALUES (@user, 'car', 1000, 61, '2027-01-01', 1, 0, '2026-12-01', SYSUTCDATETIME())")]
    [InlineData("CK_SavingsAccounts_Amount", "INSERT money.SavingsAccounts (UserId, Kind, Amount, CountsForEmergency, CreatedAt, UpdatedAt) VALUES (@user, 'cash', -1, 1, SYSUTCDATETIME(), SYSUTCDATETIME())")]
    [InlineData("CK_SavingsMovements_Account", "INSERT money.SavingsMovements (UserId, Kind, InHandChange, SavingsChange, MovedOn, CreatedAt) VALUES (@user, 'transfer', -5, 5, '2026-12-01', SYSUTCDATETIME())")]
    [InlineData("CK_Assessments_Answers", "INSERT assistant.Assessments (UserId, Version, Answers, StartedAt, UpdatedAt, LumpSum, Way) VALUES (@user, 1, 'not json', SYSUTCDATETIME(), SYSUTCDATETIME(), 0, 'funds')")]
    [InlineData("CK_Favourites_Target", "INSERT app.Favourites (UserId, StockId, FundId, CreatedAt) VALUES (@user, @stock, @fund, SYSUTCDATETIME())")]
    [InlineData("CK_Favourites_Target", "INSERT app.Favourites (UserId, CreatedAt) VALUES (@user, SYSUTCDATETIME())")]
    [InlineData("CK_Alerts_Threshold", "INSERT app.Alerts (UserId, StockId, [Rule], IsOn, CreatedAt) VALUES (@user, @stock, 'priceAbove', 1, SYSUTCDATETIME())")]
    [InlineData("CK_Alerts_Threshold", "INSERT app.Alerts (UserId, StockId, [Rule], Threshold, IsOn, CreatedAt) VALUES (@user, @stock, 'shariahChanged', 5, 1, SYSUTCDATETIME())")]
    [InlineData("CK_StockQuotes_Price", "INSERT market.StockQuotes (StockId, Price, AsOf, Source) VALUES (@stock, 0, SYSUTCDATETIME(), 'x')")]
    [InlineData("CK_StockLevels_Order", "INSERT market.StockLevels (StockId, S2, S1, [Pivot], R1, R2, AsOf) VALUES (@stock, 5, 4, 3, 2, 1, SYSUTCDATETIME())")]
    [InlineData("CK_StockValuations_Chosen", "INSERT market.StockValuations (StockId, Method, ComputedAt) VALUES (@stock, 'peg', SYSUTCDATETIME())")]
    [InlineData("CK_StockValuations_Positive", "INSERT market.StockValuations (StockId, GrahamValue, ComputedAt) VALUES (@stock, -2, SYSUTCDATETIME())")]
    [InlineData("CK_ShariahVerdicts_DecidedBy", "INSERT market.ShariahVerdicts (StockId, State, DecidedBy, HasBoard, IsManual, DecidedAt) VALUES (@stock, 'compliant', '[]', 0, 0, SYSUTCDATETIME())")]
    [InlineData("IX_Stocks_Ticker", "INSERT market.Stocks (Ticker, OfficialNameAr, Currency, IsActive) VALUES ('ABUK', N'x', 'EGP', 1)")]
    [InlineData("IX_Funds_Code", "INSERT market.Funds (Code, OfficialNameAr, AssetManagerId, Currency, IsShariah, IsActive) SELECT Code, N'x', AssetManagerId, 'EGP', 0, 1 FROM market.Funds WHERE Id = @fund")]
    [InlineData("CK_Funds_Fee", "UPDATE market.Funds SET ManagementFeePct = 0 WHERE Id = @fund")]
    public async Task Rejects(string constraint, string sql)
    {
        await using var context = SqlDatabase.NewContext();
        var user = await SqlDatabase.AddUserAsync(context);

        var error = await Assert.ThrowsAsync<SqlException>(() => SqlDatabase.ExecuteAsync(sql,
            new("@user", user), new("@category", database.EssentialCategoryId), new("@stock", database.StockId), new("@fund", database.FundId)));

        Assert.Contains(constraint, error.Message);
    }

    [Fact]
    public async Task Name_falls_back_to_the_official_one()
    {
        Assert.Equal("أبو قير", await SqlDatabase.ScalarAsync<string>("SELECT NameAr FROM market.Stocks WHERE Ticker = 'ABUK'"));
        Assert.Equal("صندوق فاروس الأول", await SqlDatabase.ScalarAsync<string>("SELECT NameAr FROM market.Funds WHERE Code = 'PHF'"));
    }
}
