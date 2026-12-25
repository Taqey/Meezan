using Meezan.Application.Common.Models;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Driver;

namespace Meezan.Publish;

/// <summary>Adds the index closes of this machine that the server does not have. A day the server recorded itself stays, so running it again changes nothing.</summary>
internal sealed class IndexPublisher(MeezanMongoContext from, MeezanMongoContext to)
{
    public async Task RunAsync(bool write, TextWriter output, CancellationToken cancellationToken)
    {
        var (ours, theirs) = (new PriceSeriesStore(from), new PriceSeriesStore(to));
        var codes = await (await from.PriceSeries.DistinctAsync(x => x.Code, Builders<PriceSeriesDocument>.Filter.Eq(x => x.Kind, "index"), cancellationToken: cancellationToken)).ToListAsync(cancellationToken);
        foreach (var code in codes)
        {
            var held = (await theirs.ReadAsync(PriceSeriesKind.Index, code, DateOnly.MinValue, DateOnly.MaxValue, cancellationToken)).Select(x => x.Day).ToHashSet();
            var missing = (await ours.ReadAsync(PriceSeriesKind.Index, code, DateOnly.MinValue, DateOnly.MaxValue, cancellationToken)).Where(x => !held.Contains(x.Day)).ToList();
            if (write) await theirs.UpsertAsync(PriceSeriesKind.Index, code, missing, cancellationToken);
            output.WriteLine($"  {code}: {held.Count} days there, {missing.Count} {(write ? "added" : "to add")}");
        }

        output.WriteLine(write ? "Done. The API shows them within half an hour, or at once after a restart." : "Nothing was written.");
    }
}
