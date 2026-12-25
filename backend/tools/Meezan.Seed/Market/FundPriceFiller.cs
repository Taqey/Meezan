using Meezan.Application.Common.Models;
using Meezan.Domain.Services.Funds;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Sql;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace Meezan.Seed.Market;

/// <summary>Adds the days of <see cref="FundPriceGap"/> to a filled local database and counts the numbers of those funds again.</summary>
internal sealed class FundPriceFiller(SeedOptions options)
{
    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        options.EnsureOwnDatabases();
        await using var sql = new MeezanDbContext(new DbContextOptionsBuilder<MeezanDbContext>().UseMeezanSqlServer(options.Storage.Sql).Options);
        var prices = new PriceSeriesStore(new MeezanMongoContext(new MongoClient(options.Storage.Mongo), options.Storage.MongoDatabase));
        var gap = FundPriceGap.Read(options.Repository);
        var (funds, days) = (0, 0);
        foreach (var fund in await sql.Funds.Include(x => x.Performance).Where(x => gap.Codes.Contains(x.Code)).ToListAsync(cancellationToken))
        {
            var stored = await prices.ReadAsync(PriceSeriesKind.Fund, fund.Code, DateOnly.MinValue, DateOnly.MaxValue, cancellationToken);
            var missing = gap.Missing(fund.Code, stored);
            await prices.UpsertAsync(PriceSeriesKind.Fund, fund.Code, missing, cancellationToken);
            var all = gap.Fill(fund.Code, stored);
            FundNumbers.Refresh(fund.Performance ??= new(), [.. all.Select(x => x.Day)], [.. all.Select(x => x.Price)], DateTime.UtcNow, fund.InceptionOn);
            (funds, days) = (funds + 1, days + missing.Count);
        }

        await sql.SaveChangesAsync(cancellationToken);
        Console.WriteLine($"{funds} funds, {days} prices written.");
    }
}
