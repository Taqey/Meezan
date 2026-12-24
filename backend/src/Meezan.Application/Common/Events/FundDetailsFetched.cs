using Meezan.Application.Common.Models;

namespace Meezan.Application.Common.Events;

/// <summary>What the source says about a fund. A description an admin wrote stays.</summary>
public sealed record FundDetailsFetched(string Code, string? DescriptionAr, string? DescriptionEn, FundScores? Analysis, IReadOnlyList<string> Similar, DateTime FetchedAt) : OutboxEvent;
