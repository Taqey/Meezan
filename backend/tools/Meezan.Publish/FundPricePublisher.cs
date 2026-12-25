using Meezan.Application.Common.Events;
using Meezan.Application.Common.Models;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Seed.Market;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Meezan.Publish;

/// <summary>Hands the days of <see cref="FundPriceGap"/> to the server's own outbox: the API there stores them, counts the returns and the rank again and empties its cache.</summary>
internal sealed class FundPricePublisher(MeezanDbContext target, string targetSql, MeezanMongoContext mongo)
{
    private const string Insert = "INSERT app.OutboxMessages (Type, Payload, OccurredAt, Attempts, AvailableAt) VALUES (N'prices.recorded', @payload, SYSUTCDATETIME(), 0, SYSUTCDATETIME())";

    public async Task RunAsync(bool write, TextWriter output, CancellationToken cancellationToken)
    {
        var gap = FundPriceGap.Read(Repository());
        var known = await target.Funds.Where(x => gap.Codes.Contains(x.Code)).Select(x => x.Code).ToListAsync(cancellationToken);
        var prices = new PriceSeriesStore(mongo);
        await using var to = new SqlConnection(targetSql);
        await to.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await to.BeginTransactionAsync(cancellationToken);
        var (funds, days) = (0, 0);
        foreach (var code in known)
        {
            var missing = gap.Missing(code, await prices.ReadAsync(PriceSeriesKind.Fund, code, DateOnly.MinValue, DateOnly.MaxValue, cancellationToken));
            if (missing.Count == 0) continue;
            (funds, days) = (funds + 1, days + missing.Count);
            if (!write) continue;
            await using var insert = new SqlCommand(Insert, to, transaction);
            insert.Parameters.AddWithValue("@payload", JsonSerializer.Serialize(new PricesRecorded(PriceSeriesKind.Fund, code, missing)));
            await insert.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        output.WriteLine($"{funds} funds, {days} prices {(write ? "handed to the server" : "to add. Nothing was written")}.");
    }

    private static string Repository()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "backend", "Meezan.slnx"))) return folder.FullName;
        }

        throw new InvalidOperationException("Run the tool from inside the repository.");
    }
}
