using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Models;
using Meezan.Infrastructure.DataSources.Catalog;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Driver;

namespace Meezan.Infrastructure.DataSources.Funds;

/// <summary>What the checks stored, and the catalog. A fund of the catalog is ours whatever an older check said about it.</summary>
internal sealed class FoundFunds(MeezanMongoContext mongo) : IFoundFunds
{
    public async Task<IReadOnlyList<FoundFund>> GetAsync(CancellationToken cancellationToken = default)
    {
        var stored = (await mongo.SourceFunds.Find(FilterDefinition<SourceFundDocument>.Empty).ToListAsync(cancellationToken)).Select(x => new FoundFund(x.Id, x.Code, x.Name, Enum.Parse<FoundFundState>(x.State), x.OurCode, x.Page)).ToList();
        var ours = stored.Where(x => x.State == FoundFundState.Ours).ToList();
        var catalog = FundPageCatalog.All.ExceptBy(ours.Select(x => x.Key), x => x.Key).ToList();
        return [.. ours, .. catalog, .. stored.Except(ours).ExceptBy(catalog.Select(x => x.Key), x => x.Key)];
    }
}
