using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Models;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Driver;

namespace Meezan.Infrastructure.DataSources.Funds;

internal sealed class FoundFunds(MeezanMongoContext mongo) : IFoundFunds
{
    public async Task<IReadOnlyList<FoundFund>> GetAsync(CancellationToken cancellationToken = default) =>
        [.. (await mongo.SourceFunds.Find(FilterDefinition<SourceFundDocument>.Empty).ToListAsync(cancellationToken)).Select(x => new FoundFund(x.Id, x.Code, x.Name, Enum.Parse<FoundFundState>(x.State), x.OurCode))];
}
