namespace Meezan.Application.Common.Events;

/// <summary>What the source said about a fund when it was added. A description an admin wrote stays.</summary>
public sealed record FundDetailsFetched(string Code, string? DescriptionAr, string? DescriptionEn, DateTime FetchedAt) : OutboxEvent;
