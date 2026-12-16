using Meezan.Domain.Enums;

namespace Meezan.Application.Common.Services.Shariah;

public sealed record VerdictResult(
    ShariahStatus Status,
    bool ViaScholarsOnly,
    int PassedCount,
    int TotalCount,
    decimal? EffectiveRevenue,
    decimal? EffectiveDebt,
    decimal? EffectiveInvestments,
    decimal? EffectiveCash,
    List<string> MissingRatios,
    List<CriterionResult> Criteria);
