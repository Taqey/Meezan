using Meezan.Infrastructure.BackgroundJobs;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.DataSources.Indices.Values;

internal sealed class IndexValueSocket(JobOptions jobs, ILogger<IndexValueSocket> logger) : IIndexValueSocket
{
    public Task<IndexSocketValue?> GetAsync(string symbol, CancellationToken cancellationToken) =>
        !jobs.IsOn ? Task.FromResult<IndexSocketValue?>(null) : IndexSocketClient.TryFetchAsync(symbol, logger, cancellationToken);
}
