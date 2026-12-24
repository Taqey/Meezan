using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;

namespace Meezan.Infrastructure.DataSources.Http;

/// <summary>Keeps every answer of a source as it came, for 30 days, so a wrong number can be traced. Sign-in answers are never kept.</summary>
internal sealed class RawImportHandler(MeezanMongoContext mongo, TimeProvider time, ILogger<RawImportHandler> logger) : DelegatingHandler
{
    /// <summary>A MongoDB document holds 16 MB; no answer of ours comes near this.</summary>
    private const int LongestBody = 5_000_000;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);
        var address = request.RequestUri!;
        if (address.AbsolutePath.Contains("login", StringComparison.OrdinalIgnoreCase) || address.AbsolutePath.Contains("auth", StringComparison.OrdinalIgnoreCase)) return response;

        await response.Content.LoadIntoBufferAsync(cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        try
        {
            await mongo.RawImports.InsertOneAsync(new RawImportDocument
            {
                Id = Guid.NewGuid().ToString("N"),
                Source = address.Host,
                FetchedAt = time.GetUtcNow().UtcDateTime,
                Payload = new BsonDocument { { "path", address.AbsolutePath }, { "status", (int)response.StatusCode }, { "body", body[..Math.Min(body.Length, LongestBody)] } }
            }, cancellationToken: cancellationToken);
        }
        catch (MongoDB.Driver.MongoException exception)
        {
            logger.LogWarning("The answer of {Host} was used but not kept ({Error}).", address.Host, exception.GetType().Name);
        }

        return response;
    }
}
