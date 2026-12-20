namespace Meezan.Application.Features.Shariah.Commands.RecomputeVerdicts;

public record RecomputeVerdictsResult(
    bool Success,
    int TotalStocks,
    int RecomputedCount,
    int ChangedCount,
    int FailedCount,
    string? Message);
