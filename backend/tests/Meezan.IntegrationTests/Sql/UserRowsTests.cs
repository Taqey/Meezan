using Meezan.Domain.Entities.Assistant;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Entities.Platform;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Entities.Users;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Enums.Platform;
using Meezan.Domain.Enums.Users;
using Meezan.Domain.ValueObjects;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.IntegrationTests.Support;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Meezan.IntegrationTests.Sql;

[Collection(SqlCollection.Name)]
public sealed class UserRowsTests(SqlDatabase database)
{
    [Fact]
    public async Task Deleting_the_user_removes_every_row_of_theirs_and_nobody_elses()
    {
        await using var context = SqlDatabase.NewContext();
        var leaving = await AddUserWithEverythingAsync(context);
        var staying = await AddUserWithEverythingAsync(context);
        var tables = await context.Database.SqlQueryRaw<string>("SELECT QUOTENAME(TABLE_SCHEMA) + '.' + QUOTENAME(TABLE_NAME) AS Value FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'UserId'").ToListAsync();
        foreach (var table in tables) Assert.True(await CountAsync(table, leaving) > 0, $"The test puts no row in {table}.");

        Assert.True(await SqlDatabase.NewUnitOfWork(context).Accounts.DeleteUserAsync(leaving));

        foreach (var table in tables)
        {
            Assert.True(await CountAsync(table, leaving) == 0, $"{table} still has rows.");
            Assert.True(await CountAsync(table, staying) > 0, $"{table} lost another user's rows.");
        }
    }

    private static Task<int> CountAsync(string table, string userId) =>
        SqlDatabase.ScalarAsync<int>($"SELECT COUNT(*) FROM {table} WHERE UserId = @user", new Microsoft.Data.SqlClient.SqlParameter("@user", userId));

    private async Task<string> AddUserWithEverythingAsync(MeezanDbContext context)
    {
        var (now, today) = (SqlDatabase.Now, SqlDatabase.Today);
        var user = await SqlDatabase.AddUserAsync(context);
        var role = new IdentityRole(user);
        context.Add(role);
        context.AddRange(
            new IdentityUserRole<string> { UserId = user, RoleId = role.Id },
            new IdentityUserClaim<string> { UserId = user, ClaimType = "a", ClaimValue = "b" },
            new IdentityUserLogin<string> { UserId = user, LoginProvider = "google", ProviderKey = user },
            new IdentityUserToken<string> { UserId = user, LoginProvider = "app", Name = "key", Value = "v" },
            PersonalDetails.Create(user, "Mona", "Ahmed", 1997, Gender.Female, 2, null, now),
            RefreshToken.Create(user, user, Guid.NewGuid(), now, now.AddDays(30)),
            RecoveryCode.Create(user, "hash", now));

        var income = IncomeSource.Create(user, IncomeKind.Salary, now);
        income.SetPayday(28, 3, now);
        var salary = Payment.Create(user, "p1", PaymentKind.Salary, 30000, today, true, PaymentDestination.Savings, now);
        var savings = SavingsAccount.Create(user, SavingsKind.Funds, 9000, "app", null, true, now);
        var gameya = Commitment.Create(user, new CommitmentTerms(CommitmentType.Gameya, null, 1000, 1, today, true, 10, 10, null, null, 0, new GameyaTerms(today, 10000, today.AddMonths(4))), today, now);
        var debt = Commitment.Create(user, new CommitmentTerms(CommitmentType.Borrowed, "Ali", 500, 1, today, false, 1, 1, null, null, 0, null), today, now);
        context.AddRange(
            MoneySetup.Create(user, today, now), income, Period.Start(user, today, PeriodStart.Payment), salary,
            Expense.Create(user, "e1", database.EssentialCategoryId, 85.5m, today, "عيش 85.5", now),
            gameya, debt, savings,
            CommitmentPayment.Create(gameya, CommitmentPaymentKind.Paid, 1000, today, now),
            SavingsMovement.FromPayment(savings, salary, 3000, now),
            SavingsMovement.FromPayout(savings, gameya, 10000, today, now),
            SavingsMovement.Borrow(debt, 500, today, now),
            Holding.Create(user, AssetClass.CapitalPreservation, 2000, today, savings, now),
            new PortfolioPick { UserId = user, StockId = database.StockId, AddedAt = now },
            Assessment.Start(user, 1, now),
            SavedDecision.Create(user, "zakat", """{"cash":1000}""", now),
            new UserSettings { UserId = user, UpdatedAt = now },
            Favourite.OfStock(user, database.StockId, now),
            Alert.OfFund(user, database.FundId, AlertRule.PriceAbove, 12.5m, now),
            new DeviceToken { UserId = user, Token = user, Platform = DevicePlatform.Android, CreatedAt = now, LastSeenAt = now },
            new LessonProgress { UserId = user, LessonSlug = "inflation", CompletedAt = now },
            new SupportMessage { UserId = user, Topic = SupportTopic.WrongNumber, Message = "x", CreatedAt = now },
            new LegalAcceptance { UserId = user, LegalDocumentId = database.TermsId, AcceptedAt = now });
        await context.SaveChangesAsync();
        return user;
    }
}
