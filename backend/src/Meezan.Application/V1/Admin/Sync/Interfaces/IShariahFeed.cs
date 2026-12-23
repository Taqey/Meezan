namespace Meezan.Application.V1.Admin.Sync.Interfaces;

public interface IShariahFeed
{
    /// <summary>Every stock of the feed. Empty when it fails.</summary>
    Task<IReadOnlyList<SourceShariah>> GetAsync(CancellationToken cancellationToken = default);
}
