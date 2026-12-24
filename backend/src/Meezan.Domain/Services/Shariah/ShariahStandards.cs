using Meezan.Domain.Enums.Shariah;

namespace Meezan.Domain.Services.Shariah;

/// <summary>The six standards of the product spec, on the two ratios the sources publish.</summary>
public static class ShariahStandards
{
    public const string ScholarsKey = "scholars";

    public static IReadOnlyList<ShariahStandard> All { get; } =
    [
        new("egx33", 10, 33), new("dfm", 10, 30), new("aaoifi", 5, 30), new("sp", 5, 33), new("klsi", 20, 33), new(ScholarsKey, null, 50)
    ];

    /// <summary>Unknown when a ratio is missing. The scholars' higher debt limit helps only a share that passes some standard's income limit.</summary>
    public static IReadOnlyList<ShariahStandardCheck> Check(decimal? prohibitedIncomePct, decimal? interestDebtPct)
    {
        var widestIncomeLimit = All.Max(x => x.MaxIncome);
        return [.. All.Select(standard =>
        {
            var income = Within(prohibitedIncomePct, standard.MaxIncome ?? widestIncomeLimit!.Value);
            var debt = Within(interestDebtPct, standard.MaxDebt);
            return new ShariahStandardCheck(standard, income, debt, Both(income, debt));
        })];
    }

    private static OpinionState Within(decimal? value, decimal limit) =>
        value is null ? OpinionState.Unknown : value <= limit ? OpinionState.Compliant : OpinionState.NonCompliant;

    private static OpinionState Both(OpinionState income, OpinionState debt) =>
        income == OpinionState.Unknown || debt == OpinionState.Unknown ? OpinionState.Unknown
        : income == OpinionState.Compliant && debt == OpinionState.Compliant ? OpinionState.Compliant
        : OpinionState.NonCompliant;
}
