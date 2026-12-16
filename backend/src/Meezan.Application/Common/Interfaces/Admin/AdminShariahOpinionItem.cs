using Meezan.Application.Common.Results;

namespace Meezan.Application.Common.Interfaces.Admin;

public sealed record AdminShariahOpinionItem(
    int Id,
    string SourceKey,
    string? Status,
    decimal? Percentage,
    string? Note,
    DateTime? SourceLastUpdated,
    DateTime FetchedAt);
