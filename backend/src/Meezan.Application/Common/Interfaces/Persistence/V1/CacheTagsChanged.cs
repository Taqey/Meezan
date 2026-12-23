namespace Meezan.Application.Common.Interfaces.Persistence.V1;

/// <summary>Evicts everything cached under these tags. Use <c>CacheTags</c> to build them.</summary>
public sealed record CacheTagsChanged(IReadOnlyList<string> Tags) : OutboxEvent;
