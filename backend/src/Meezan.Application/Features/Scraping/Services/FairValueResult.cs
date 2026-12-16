using Meezan.Domain.Enums;

namespace Meezan.Application.Features.Scraping.Services;

public record FairValueResult(
    decimal? FairValue,
    PriceComparison Comparison,
    decimal? DiffAbs,
    decimal? DiffPct,
    int MethodsUsedCount,
    int MethodsExcludedCount,
    ValuationConfidence Confidence,
    List<FairValueMethodResult> Methods
)
{
    public static FairValueResult Unavailable(
        int methodsUsed = 0,
        int methodsExcluded = 0,
        List<FairValueMethodResult>? methods = null) => new(
        FairValue: null,
        Comparison: PriceComparison.Unavailable,
        DiffAbs: null,
        DiffPct: null,
        MethodsUsedCount: methodsUsed,
        MethodsExcludedCount: methodsExcluded,
        Confidence: ValuationConfidence.None,
        Methods: methods ?? []
    );

    public static FairValueResult Empty() => Unavailable();
}
