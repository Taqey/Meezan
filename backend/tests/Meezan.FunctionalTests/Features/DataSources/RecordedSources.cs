using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.DataSources.Indices.Values;
using System.Net;
using System.Text;

namespace Meezan.FunctionalTests.Features.DataSources;

/// <summary>Stands where the internet would be. It answers with recorded text and 404 for the rest.</summary>
public sealed class RecordedSources : HttpMessageHandler, IIndexValueSocket, IStockHistorySource, IIndexHistorySource
{
    private readonly Dictionary<string, string> _answers = [];

    public List<string> Asked { get; } = [];
    public Dictionary<string, IndexSocketValue> Socket { get; } = [];

    /// <summary>The site says no to everything.</summary>
    public bool Refuse { get; set; }
    public Dictionary<string, SourceStockHistory> Histories { get; } = [];

    public void Answer(string urlPart, string body) => _answers[urlPart] = body;

    public Task<IndexSocketValue?> GetAsync(string symbol, CancellationToken cancellationToken) => Task.FromResult(Socket.GetValueOrDefault(symbol));

    public Task<SourceStockHistory> GetAsync(string ticker, int years, CancellationToken cancellationToken = default) => Task.FromResult(Histories.GetValueOrDefault(ticker) ?? new(StockHistoryOutcome.Unknown, [], "not recorded"));

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var url = request.RequestUri!.ToString();
        lock (Asked) Asked.Add(url);
        if (Refuse) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden) { RequestMessage = request });
        var body = _answers.FirstOrDefault(x => url.Contains(x.Key)).Value;
        return Task.FromResult(new HttpResponseMessage(body is null ? HttpStatusCode.NotFound : HttpStatusCode.OK) { Content = new StringContent(body ?? "", Encoding.UTF8), RequestMessage = request });
    }

    protected override void Dispose(bool disposing) { }
}
