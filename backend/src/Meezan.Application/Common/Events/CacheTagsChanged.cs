namespace Meezan.Application.Common.Events;

/// <summary>Evicts everything cached under these tags. Use <c>CacheTags</c> to build them.</summary>
public sealed record CacheTagsChanged(IReadOnlyList<string> Tags) : OutboxEvent;
