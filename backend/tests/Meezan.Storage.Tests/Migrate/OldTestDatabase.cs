using Meezan.Domain.Entities.Platform;
using Meezan.Infrastructure.OldSchema;
using Meezan.Infrastructure.OldSchema.Entities.Funds;
using Meezan.Infrastructure.OldSchema.Entities.Learning;
using Meezan.Infrastructure.OldSchema.Entities.Stocks;
using Meezan.Infrastructure.OldSchema.Entities.System;
using Meezan.Infrastructure.OldSchema.Entities.Users;
using Meezan.Infrastructure.Persistence.Sql.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Storage.Tests.Migrate;

/// <summary>The old schema, made by the old migrations in a database of its own on this machine, with a few invented rows.</summary>
internal static class OldTestDatabase
{
    public const string Name = "MeezanOldTest";
    public const string Sql = $"Server=localhost;Database={Name};Trusted_Connection=True;TrustServerCertificate=True";
    public const string FullUser = "old-user-full";
    public const string BareUser = "old-user-bare";
    public const string Password = "old-password1";

    public static ApplicationDbContext NewContext() => new(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(Sql).Options);

    public static async Task CreateAsync()
    {
        LocalHostGuard.EnsureLocal(new StorageOptions { Sql = Sql, Mongo = "mongodb://localhost:27017" });
        await DropAsync();
        await using var context = NewContext();
        await context.Database.MigrateAsync();

        // The old migration AddStockIsManual has no designer file, so EF never runs it.
        await context.Database.ExecuteSqlRawAsync("IF COL_LENGTH('dbo.Stocks', 'IsManual') IS NULL ALTER TABLE dbo.Stocks ADD IsManual bit NOT NULL DEFAULT 0;");
        await FillAsync(context);
    }

    public static async Task DropAsync()
    {
        await using var context = NewContext();
        if (context.Database.GetDbConnection().Database != Name) throw new InvalidOperationException("Wrong database.");
        await context.Database.EnsureDeletedAsync();
    }

    private static async Task FillAsync(ApplicationDbContext context)
    {
        var updated = new DateTime(2026, 11, 5, 9, 0, 0, DateTimeKind.Utc);
        var full = NewUser(FullUser, "full@example.test");
        full.TwoFactorEnabled = true;
        var role = new IdentityRole("Admin") { NormalizedName = "ADMIN" };
        context.AddRange(full, NewUser(BareUser, "bare@example.test"), role);
        context.AddRange(
            new IdentityUserRole<string> { UserId = FullUser, RoleId = role.Id },
            new IdentityUserLogin<string> { UserId = FullUser, LoginProvider = "Google", ProviderKey = "g-1" },
            new IdentityUserToken<string> { UserId = FullUser, LoginProvider = "[AspNetUserStore]", Name = "AuthenticatorKey", Value = "ABCDEF" },
            new UserFinancialProfile
            {
                UserId = FullUser,
                UpdatedAtUtc = updated,
                ProfileJson = """{"age":29,"monthlyIncome":25000,"monthlyEssentials":11000,"cashSavings":35000,"horizon":"3_to_5","liquidityRisk":"maybe","goldPreference":"not","halalOnly":true,"experienceMode":"hands_off","behavioralScores":[0,5,10,5,5,7,10]}""",
                FavoritesJson = """["ABUK","GONE",{"slug":"old-fund"},"ABUK"]""",
                CompletedLessonsJson = """["inflation"]"""
            },
            new UserFinancialProfile { UserId = BareUser, UpdatedAtUtc = updated, ProfileJson = "not json" },
            new UserPortfolioHolding { UserId = FullUser, Bucket = "gold", AssetName = "a", CurrentValueEgp = 5000, UpdatedAtUtc = updated },
            new UserPortfolioHolding { UserId = FullUser, Bucket = "gold", AssetName = "b", CurrentValueEgp = 1500, UpdatedAtUtc = updated },
            new UserPortfolioHolding { UserId = FullUser, Bucket = "what", AssetName = "c", CurrentValueEgp = 10, UpdatedAtUtc = updated });

        var stock = new Stock { Ticker = "ABUK", NameAr = "أبو قير" };
        var fund = new Fund { Code = "PHF", Slug = "old-fund", NameAr = "صندوق", DisplayName = "اسم كتبه المشرف", IsNameManuallyEdited = true, SndukId = 1, PublicId = "p1" };
        context.AddRange(stock, fund);
        await context.SaveChangesAsync();
        context.Add(new StockShariahMetrics { StockId = stock.Id, SpHaramEarningPercentage = 40, LoansPercentage = 10, HaramRevenuePercentageOverride = 4, FetchedAt = updated });
        if (await context.FundClassificationNodes.SingleOrDefaultAsync(x => x.Slug == "gold") is not { } node) context.Add(node = new FundClassificationNode { Slug = "gold", NameAr = "ذهب", NameEn = "Gold" });
        context.Add(new FundClassificationOverride { FundId = fund.Id, Node = node, Action = ClassificationOverrideAction.Include, CreatedBy = "admin" });
        await SetAsync(context, "ASSISTANT_INFLATION_RATE", "12.5");
        await SetAsync(context, "SOME_OLD_SWITCH", "secret-value");
        if (!await context.JobSettings.AnyAsync(x => x.JobKey == "LiveDaily")) context.Add(new JobSetting { JobKey = "LiveDaily", Enabled = true });
        context.LearningLessons.RemoveRange(context.LearningLessons);
        context.Add(new LearningLesson
        {
            Slug = "inflation",
            TrackKey = "basics",
            TrackTitleAr = "أساسيات",
            TrackOrder = 1,
            LessonOrder = 2,
            TitleAr = "التضخم",
            SummaryAr = "ملخص",
            ContentMarkdown = "# التضخم",
            UpdatedAtUtc = updated,
            QuizJson = """{"question":"إيه هو؟","options":["غلا","رخص"],"correctIndex":0}"""
        });
        await context.SaveChangesAsync();
    }

    private static async Task SetAsync(ApplicationDbContext context, string key, string value)
    {
        if (await context.SystemSettings.SingleOrDefaultAsync(x => x.Key == key) is not { } setting) context.Add(setting = new SystemSetting { Key = key });
        setting.Value = value;
    }

    private static ApplicationUser NewUser(string id, string email)
    {
        var user = new ApplicationUser { Id = id, UserName = email, NormalizedUserName = email.ToUpperInvariant(), Email = email, NormalizedEmail = email.ToUpperInvariant(), EmailConfirmed = true, FullName = "Mona Ahmed" };
        user.PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(user, Password);
        return user;
    }
}
