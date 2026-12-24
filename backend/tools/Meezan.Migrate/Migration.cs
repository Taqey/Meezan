using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Migrate.Moves;
using Meezan.Migrate.Old;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace Meezan.Migrate;

/// <summary>One run. Counting and writing go through the same code; only the last step differs. Running it again moves only what is not there yet.</summary>
public sealed class Migration(MigrateOptions options)
{
    public async Task<MoveReport> RunAsync(CancellationToken cancellationToken = default)
    {
        options.EnsureSafe();
        var report = new MoveReport(options.Write);
        var old = await OldDatabase.ReadAsync(options.OldSql, cancellationToken);
        await using var context = new MeezanDbContext(new DbContextOptionsBuilder<MeezanDbContext>().UseMeezanSqlServer(options.New.Sql).Options);
        if (!await context.Stocks.AnyAsync(cancellationToken) || !await context.Funds.AnyAsync(cancellationToken)) throw new InvalidOperationException("The new database has no market data. Run Meezan.Seed first.");

        var now = DateTime.UtcNow;
        var newcomers = await new UserMove(context, report).RunAsync(old, cancellationToken);
        await new PersonalMove(context, report, now).RunAsync(old, newcomers, cancellationToken);
        await new FundMove(context, report, now).RunAsync(old, cancellationToken);
        await new ShariahMove(context, report, now).RunAsync(old, cancellationToken);
        await new SettingMove(context, report, now).RunAsync(old, cancellationToken);
        var lessons = new LessonMove(new MeezanMongoContext(new MongoClient(options.New.Mongo), options.New.MongoDatabase), report);
        await lessons.PlanAsync(old, cancellationToken);
        if (!options.Write) return report;

        // SaveChanges is one transaction: all of SQL moves or none of it. Lessons are written by slug, so a second run repairs a stop between the two.
        await context.SaveChangesAsync(cancellationToken);
        await lessons.WriteAsync(cancellationToken);
        return report;
    }
}
