using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Features.DataSources.Common.Models;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.DataSources.Gold;

internal sealed class GoldSource(GoldPageClient client, ILogger<GoldSource> logger) : IGoldSource
{
    public async Task<SourceGold?> GetAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetAsync(cancellationToken) is { } html ? GoldPageParser.Read(html) : null;
        }
        catch (Exception exception) when (exception is HttpRequestException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogWarning("The gold page gave nothing ({Error}).", exception.GetType().Name);
            return null;
        }
    }
}
