namespace Meezan.Application.Features.Assistant.Models.Candidates;

public sealed record ScoredCandidate(
    CandidateRaw Raw,
    decimal? MajorityPeriodReturnPct,
    decimal FairScore,
    string LongTermLabelAr,
    decimal? LongTermReturnPct,
    bool IsNewFund);
