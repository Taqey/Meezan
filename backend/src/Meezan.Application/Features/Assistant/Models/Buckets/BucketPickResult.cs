using Meezan.Application.Features.Assistant.Models.Candidates;

namespace Meezan.Application.Features.Assistant.Models.Buckets;

public sealed record BucketPickResult(
    ScoredCandidate? Primary,
    List<ScoredCandidate> Alternatives,
    string ReasonAr,
    string? ShariahReviewNote);
