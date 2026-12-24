using Meezan.Domain.Constants;
using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Enums.Funds;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Enums.Shariah;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Infrastructure.Persistence.Sql.Identity;
using Meezan.IntegrationTests.Support;
using Meezan.Migrate;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace Meezan.IntegrationTests.Migrate;

[Collection(SqlCollection.Name)]
public sealed class MigrationTests(SqlDatabase database, MongoDatabase mongo) : IAsyncLifetime
{
    public async Task InitializeAsync()
    {
        await OldTestDatabase.CreateAsync();
        await using var context = SqlDatabase.NewContext();
        if (!await context.FundCategories.AnyAsync(x => x.Slug == "gold")) await AddFundTreeAsync(context);
    }

    public async Task DisposeAsync()
    {
        await using (var context = SqlDatabase.NewContext())
        {
            await context.Users.Where(x => x.Id.StartsWith("old-user")).ExecuteDeleteAsync();
            await context.Roles.ExecuteDeleteAsync();
            await context.ShariahVerdicts.ExecuteDeleteAsync();
            await context.FundCategoryAssignments.ExecuteDeleteAsync();
            await context.Assumptions.ExecuteDeleteAsync();
            await context.JobSettings.ExecuteDeleteAsync();
            await context.Funds.Where(x => x.Id == database.FundId).ExecuteUpdateAsync(x => x.SetProperty(f => f.DisplayName, (string?)null));
        }

        await mongo.Context.Lessons.DeleteManyAsync(FilterDefinition<Infrastructure.Persistence.Mongo.Documents.LessonDocument>.Empty);
        await OldTestDatabase.DropAsync();
    }

    [Fact]
    public async Task Without_the_flag_it_counts_and_writes_nothing()
    {
        var report = await RunAsync(write: false);

        Assert.Equal((2, 1, 2, 2), (report.Moved["users"], report.Moved["lessons"], report.Moved["holdings"], report.Moved["favourites"]));
        Assert.False(report.Written);
        await using var context = SqlDatabase.NewContext();
        Assert.False(await context.Users.AnyAsync(x => x.Id == OldTestDatabase.FullUser));
        Assert.Equal(0, await mongo.Context.Lessons.CountDocumentsAsync(FilterDefinition<Infrastructure.Persistence.Mongo.Documents.LessonDocument>.Empty));
        Assert.Empty(await context.Assumptions.ToListAsync());
        Assert.Contains("DRY RUN", Printed(report));
    }

    [Fact]
    public async Task With_the_flag_the_account_works_with_its_old_password_and_role()
    {
        await RunAsync(write: true);

        await using var context = SqlDatabase.NewContext();
        var user = await context.Users.SingleAsync(x => x.Id == OldTestDatabase.FullUser);
        Assert.Equal(PasswordVerificationResult.Success, new PasswordHasher<MeezanUser>().VerifyHashedPassword(user, user.PasswordHash!, OldTestDatabase.Password));
        Assert.True(user is { EmailConfirmed: true, TwoFactorEnabled: true });
        Assert.Equal("Admin", await (from membership in context.UserRoles join role in context.Roles on membership.RoleId equals role.Id where membership.UserId == user.Id select role.Name).SingleAsync());
        Assert.Equal("ABCDEF", (await context.UserTokens.SingleAsync(x => x.UserId == user.Id)).Value);
        Assert.Equal("g-1", (await context.UserLogins.SingleAsync(x => x.UserId == user.Id)).ProviderKey);
    }

    [Fact]
    public async Task Only_numbers_with_a_clear_meaning_move()
    {
        var report = await RunAsync(write: true);

        await using var context = SqlDatabase.NewContext();
        Assert.Equal(11000, (await context.MoneySetups.SingleAsync(x => x.UserId == OldTestDatabase.FullUser)).PlannedEssentials);
        var assessment = await context.Assessments.SingleAsync(x => x.UserId == OldTestDatabase.FullUser);
        Assert.Null(assessment.CompletedAt);
        using var answers = System.Text.Json.JsonDocument.Parse(assessment.Answers);
        var found = answers.RootElement.EnumerateObject().ToDictionary(x => x.Name, x => x.Value.ToString());
        Assert.Equal(("may", "4", "no", "sh", "off", "0"), (found["n"], found["h"], found["gd"], found["sh"], found["tm"], found["s1"]));
        Assert.False(found.ContainsKey("s6"), "7 is not an allowed score");
        Assert.False(found.ContainsKey("g"));
        var savings = await context.SavingsAccounts.Where(x => x.UserId == OldTestDatabase.FullUser).ToDictionaryAsync(x => x.Kind, x => x.Amount);
        Assert.Equal((35000m, 6500m), (savings[SavingsKind.Cash], savings[SavingsKind.Gold]));
        Assert.Equal(2, await context.Holdings.CountAsync(x => x.UserId == OldTestDatabase.FullUser));
        Assert.Empty(await context.IncomeSources.Where(x => x.UserId == OldTestDatabase.FullUser).ToListAsync());
        Assert.Empty(await context.PersonalDetails.Where(x => x.UserId == OldTestDatabase.FullUser).ToListAsync());
        Assert.Equal("inflation", (await context.LessonProgress.SingleAsync(x => x.UserId == OldTestDatabase.FullUser)).LessonSlug);
        Assert.Contains(report.Left, x => x.Contains(OldTestDatabase.BareUser) && x.Contains("cannot be read"));
        Assert.Contains(report.Left, x => x.Contains("GONE"));
        Assert.Contains(report.Left, x => x.Contains("'what'"));
    }

    [Fact]
    public async Task Hand_made_changes_to_the_market_and_the_lessons_move()
    {
        await RunAsync(write: true);

        await using var context = SqlDatabase.NewContext();
        var fund = await context.Funds.Include(x => x.Category).SingleAsync(x => x.Id == database.FundId);
        Assert.Equal("اسم كتبه المشرف", fund.DisplayName);
        Assert.Equal((AssignmentOrigin.Manual, "admin"), (fund.Category!.Origin, fund.Category.AssignedBy));
        Assert.Equal("gold", (await context.FundCategories.SingleAsync(x => x.Id == fund.Category.FundCategoryId)).Slug);
        var verdict = await context.ShariahVerdicts.SingleAsync(x => x.StockId == database.StockId);
        Assert.Equal((true, 4m, 10m, ShariahState.Compliant), (verdict.IsManual, verdict.ProhibitedIncomePct, verdict.InterestDebtPct, verdict.State));
        Assert.Equal(12.5m, (await context.Assumptions.SingleAsync(x => x.Key == AssumptionKeys.Inflation)).Value);
        Assert.True((await context.JobSettings.SingleAsync(x => x.Name == "quotes")).IsEnabled);
        var lesson = await mongo.Context.Lessons.Find(x => x.Id == "inflation").SingleAsync();
        Assert.Equal(("basics", "# التضخم", "غلا"), (lesson.Track, lesson.BodyAr, Assert.Single(lesson.Quiz).OptionsAr[0]));
    }

    [Fact]
    public async Task A_second_run_moves_nothing_again()
    {
        await RunAsync(write: true);
        var again = await RunAsync(write: true);

        Assert.Empty(again.Moved);
        await using var context = SqlDatabase.NewContext();
        Assert.Equal(2, await context.Holdings.CountAsync(x => x.UserId == OldTestDatabase.FullUser));
    }

    [Fact]
    public async Task The_report_never_shows_emails_amounts_or_setting_values()
    {
        var text = Printed(await RunAsync(write: false));
        Assert.DoesNotContain("example.test", text);
        Assert.DoesNotContain("35000", text);
        Assert.DoesNotContain("secret-value", text);
        Assert.Contains("SOME_OLD_SWITCH", text);
    }

    [Theory]
    [InlineData("Server=db.example.com;Database=a", "Server=localhost;Database=b")]
    [InlineData("Server=localhost;Database=a", "Server=db.example.com;Database=b")]
    [InlineData("Server=localhost;Database=a", "Server=localhost;Database=A")]
    [InlineData("Server=localhost", "Server=localhost;Database=b")]
    public void Refuses_other_machines_and_the_same_database(string old, string target) =>
        Assert.Throws<InvalidOperationException>(() => new MigrateOptions(old, new() { Sql = target, Mongo = "mongodb://localhost:27017", MongoDatabase = "x" }, Write: true).EnsureSafe());

    [Fact]
    public void Writing_needs_its_flag_and_unknown_flags_stop_it()
    {
        Assert.False(MigrateOptions.Read([], _ => "x").Write);
        Assert.True(MigrateOptions.Read(["--i-understand"], _ => "x").Write);
        Assert.Throws<ArgumentException>(() => MigrateOptions.Read(["--iunderstand"], _ => "x"));
        Assert.Throws<InvalidOperationException>(() => MigrateOptions.Read([], _ => null));
    }

    private static Task<MoveReport> RunAsync(bool write) => new Migration(new MigrateOptions(OldTestDatabase.Sql, TestDatabases.Options(), write)).RunAsync();

    private static string Printed(MoveReport report)
    {
        using var writer = new StringWriter();
        report.Print(writer);
        return writer.ToString();
    }

    /// <summary>The slugs of reference.json, flat: the move only needs them to exist.</summary>
    private static async Task AddFundTreeAsync(MeezanDbContext context)
    {
        var file = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "tools", "Meezan.Seed", "Data", "reference.json");
        using var reference = System.Text.Json.JsonDocument.Parse(await File.ReadAllTextAsync(file));
        Add(reference.RootElement.GetProperty("fundCategories"));
        await context.SaveChangesAsync();

        void Add(System.Text.Json.JsonElement level)
        {
            foreach (var node in level.EnumerateArray())
            {
                context.Add(new FundCategory { Slug = node.GetProperty("slug").GetString()!, NameAr = "x", NameEn = "x" });
                if (node.TryGetProperty("children", out var children)) Add(children);
            }
        }
    }
}
