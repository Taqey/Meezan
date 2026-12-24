using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Entities.Platform;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Enums.Platform;
using Meezan.Infrastructure.Outbox;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Infrastructure.Persistence.Sql.Hosting;
using Meezan.Infrastructure.Persistence.Sql.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Meezan.IntegrationTests.Support;

/// <summary>Creates the test database from zero with the migration, and drops it at the end.</summary>
public sealed class SqlDatabase : IAsyncLifetime
{
    public static readonly DateTime Now = new(2026, 12, 24, 10, 0, 0, DateTimeKind.Utc);
    public static readonly DateOnly Today = new(2026, 12, 24);

    public int EssentialCategoryId { get; private set; }
    public int ExtraCategoryId { get; private set; }
    public int StockId { get; private set; }
    public int FundId { get; private set; }
    public int TermsId { get; private set; }

    public async Task InitializeAsync()
    {
        LocalHostGuard.EnsureLocal(TestDatabases.Options());
        await using var context = NewContext();
        if (context.Database.GetDbConnection().Database != TestDatabases.SqlName) throw new InvalidOperationException("Wrong database.");
        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();
        await AddReferenceRowsAsync(context);
    }

    public async Task DisposeAsync()
    {
        await using var context = NewContext();
        await context.Database.EnsureDeletedAsync();
    }

    public static MeezanDbContext NewContext() =>
        new(new DbContextOptionsBuilder<MeezanDbContext>().UseMeezanSqlServer(TestDatabases.Sql).Options);

    public static IUnitOfWork NewUnitOfWork(MeezanDbContext context) => new UnitOfWork(context, new OutboxSignal(), TimeProvider.System);

    public static async Task<string> AddUserAsync(MeezanDbContext context)
    {
        var email = $"{Guid.NewGuid():N}@example.test";
        var user = new MeezanUser { UserName = email, NormalizedUserName = email.ToUpperInvariant(), Email = email, NormalizedEmail = email.ToUpperInvariant(), CreatedAt = Now };
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user.Id;
    }

    public static async Task<T> ScalarAsync<T>(string sql, params SqlParameter[] parameters)
    {
        await using var connection = new SqlConnection(TestDatabases.Sql);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        return (T)(await command.ExecuteScalarAsync())!;
    }

    public static async Task ExecuteAsync(string sql, params SqlParameter[] parameters)
    {
        await using var connection = new SqlConnection(TestDatabases.Sql);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        await command.ExecuteNonQueryAsync();
    }

    private async Task AddReferenceRowsAsync(MeezanDbContext context)
    {
        var food = new ExpenseCategory { Slug = "food", NameAr = "الأكل", NameEn = "Food", IsEssential = true };
        context.Add(food);
        await context.SaveChangesAsync();
        var bread = new ExpenseCategory { ParentId = food.Id, Slug = "bread", NameAr = "عيش", NameEn = "Bread", IsEssential = true, Keywords = ["عيش", "bakery"] };
        var coffee = new ExpenseCategory { ParentId = food.Id, Slug = "coffee", NameAr = "قهوة", NameEn = "Coffee" };
        var stock = new Stock { Ticker = "ABUK", OfficialNameAr = "أبو قير للأسمدة والصناعات الكيماوية", OfficialNameEn = "Abou Kir", DisplayName = "أبو قير" };
        var fund = new Fund { Code = "PHF", OfficialNameAr = "صندوق فاروس الأول", AssetManager = new AssetManager { Code = "PHAROS", NameAr = "فاروس", NameEn = "Pharos" } };
        var terms = new LegalDocument { Kind = LegalKind.Terms, Version = 1, SectionsAr = "[]", SectionsEn = "[]", PublishedAt = Now };
        context.AddRange(bread, coffee, stock, fund, terms);
        await context.SaveChangesAsync();
        (EssentialCategoryId, ExtraCategoryId, StockId, FundId, TermsId) = (bread.Id, coffee.Id, stock.Id, fund.Id, terms.Id);
    }
}
