namespace Meezan.Application.Common.Services.Shariah;

public sealed record CriterionResult(
    string Id,
    string NameEn,
    bool Passed,
    bool HasData,
    List<RatioCheck> Ratios);
