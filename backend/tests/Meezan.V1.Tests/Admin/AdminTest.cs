using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Entities.Stocks;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.V1.Tests.Support;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Meezan.V1.Tests.Admin;

/// <summary>Tests of /api/v1/admin. Every test makes its own stocks, so they do not depend on each other.</summary>
public abstract class AdminTest(ApiHost host) : ApiTest(host)
{
    private const string Role = "Admin";

    protected MeezanMongoContext Mongo => Host.Services.GetRequiredService<MeezanMongoContext>();

    protected async Task<ApiCaller> AdminAsync()
    {
        var email = NewEmail();
        var caller = await SignUpAsync(email);
        await using var context = TestDatabases.NewContext();
        if (await context.Roles.SingleOrDefaultAsync(x => x.Name == Role) is not { } role) context.Roles.Add(role = new IdentityRole(Role) { NormalizedName = Role.ToUpperInvariant() });
        context.UserRoles.Add(new IdentityUserRole<string> { RoleId = role.Id, UserId = (await context.Users.SingleAsync(x => x.Email == email)).Id });
        await context.SaveChangesAsync();
        caller.Use((await caller.PostAsync("/auth/login", new { email, password = Password })).Ok().Data.GetProperty("session"));
        return caller;
    }

    protected static string NewTicker() => "T" + Guid.NewGuid().ToString("N")[..9].ToUpperInvariant();

    protected static async Task<Stock> AddStockAsync(Action<Stock>? change = null)
    {
        await using var context = TestDatabases.NewContext();
        var ticker = NewTicker();
        var stock = new Stock { Ticker = ticker, OfficialNameAr = "شركة " + ticker, OfficialNameEn = "Company " + ticker };
        change?.Invoke(stock);
        context.Add(stock);
        await context.SaveChangesAsync();
        return stock;
    }

    /// <summary>Hidden from the app, so the lists other tests read stay the same.</summary>
    protected static async Task<string> AddFundAsync(Action<Fund>? change = null)
    {
        await using var context = TestDatabases.NewContext();
        var code = NewTicker();
        var fund = new Fund { Code = code, OfficialNameAr = "صندوق " + code, OfficialNameEn = "Fund " + code, AssetManagerId = (await context.AssetManagers.SingleAsync(x => x.Code == "M")).Id, IsActive = false };
        change?.Invoke(fund);
        context.Add(fund);
        await context.SaveChangesAsync();
        return code;
    }

    protected static async Task<Stock> ReadStockAsync(string ticker)
    {
        await using var context = TestDatabases.NewContext();
        return await context.Stocks.Include(x => x.Quote).Include(x => x.Fundamentals).Include(x => x.Valuation).Include(x => x.Levels).Include(x => x.Shariah).SingleAsync(x => x.Ticker == ticker);
    }

    /// <summary>Waits for the outbox: the audit record is the last thing a write leaves.</summary>
    /// <param name="text">Set it when the same thing was changed twice, to wait for the second record.</param>
    protected async Task<string?> AuditOfAsync(string entity, string id, string text = "")
    {
        for (var i = 0; i < 100; i++)
        {
            if (await Mongo.AuditLogs.Find(x => x.Entity == entity && x.EntityId == id).SortByDescending(x => x.ChangedAt).FirstOrDefaultAsync() is { } log && (log.After ?? "").Contains(text)) return log.After;
            await Task.Delay(100);
        }

        throw new TimeoutException($"No audit record for {entity} {id}.");
    }

    /// <summary>Caches a value under a tag and says later whether it was evicted.</summary>
    protected async Task<Func<Task<bool>>> WatchAsync(string tag)
    {
        var (cache, key) = (Host.Services.GetRequiredService<IAppCache>(), Guid.NewGuid().ToString());
        await Read(1);
        return async () =>
        {
            for (var i = 0; i < 30; i++)
            {
                if (await Read(2) == 2) return true;
                await Task.Delay(100);
            }

            return false;
        };

        async Task<int> Read(int value) => await cache.GetOrCreateAsync(key, CachePolicy.Detail, [tag], _ => Task.FromResult(value));
    }
}
