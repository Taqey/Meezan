using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Infrastructure.AdminV1.Sources;
using System.Net;
using System.Text;

namespace Meezan.V1.Tests.Admin.Sync;

/// <summary>Stands where the internet would be. It answers with recorded text and 404 for the rest.</summary>
public sealed class RecordedSources : HttpMessageHandler, IIndexSocket
{
    private readonly Dictionary<string, string> _answers = [];

    public List<string> Asked { get; } = [];
    public Dictionary<string, MarketSnapshotQuote> Socket { get; } = [];

    public void Answer(string urlPart, string body) => _answers[urlPart] = body;

    public Task<MarketSnapshotQuote?> GetAsync(string symbol, CancellationToken cancellationToken) => Task.FromResult(Socket.GetValueOrDefault(symbol));

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var url = request.RequestUri!.ToString();
        lock (Asked) Asked.Add(url);
        var body = _answers.FirstOrDefault(x => url.Contains(x.Key)).Value;
        return Task.FromResult(new HttpResponseMessage(body is null ? HttpStatusCode.NotFound : HttpStatusCode.OK) { Content = new StringContent(body ?? "", Encoding.UTF8), RequestMessage = request });
    }

    protected override void Dispose(bool disposing) { }
}
