using Meezan.Infrastructure.BackgroundJobs;

namespace Meezan.Infrastructure.DataSources.Http;

/// <summary>The one switch between us and the real sources. While jobs are off no request leaves the machine, whoever asks.</summary>
internal sealed class SourceGate(JobOptions jobs) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        jobs.IsOn ? base.SendAsync(request, cancellationToken) : throw new HttpRequestException("Sources are off on this machine.");
}
