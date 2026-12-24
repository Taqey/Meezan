using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Models;
using Meezan.Infrastructure.DataSources.Catalog;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Driver;

namespace Meezan.Infrastructure.DataSources.Funds;

/// <summary>The catalog, and over it what the checks stored.</summary>
internal sealed class FoundFunds(MeezanMongoContext mongo) : IFoundFunds
{
    public async Task<IReadOnlyList<FoundFund>> GetAsync(CancellationToken cancellationToken = default)
    {
        var stored = (await mongo.SourceFunds.Find(FilterDefinition<SourceFundDocument>.Empty).ToListAsync(cancellationToken)).Select(x => new FoundFund(x.Id, x.Code, x.Name, Enum.Parse<FoundFundState>(x.State), x.OurCode, x.Page)).ToList();
        return [.. stored, .. FundPageCatalog.All.ExceptBy(stored.Select(x => x.Key), x => x.Key)];
    }
}
