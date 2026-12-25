using Meezan.Application.Features.Assistant.Common.Models;
using Meezan.Domain.Constants;

namespace Meezan.Application.Features.Settings.Queries.GetAssumptions;

/// <summary>The constants the decision tools name in their result: the name in the API, and the key the admin sets.</summary>
internal static class ToolRates
{
    private static readonly (string Name, string Key)[] Known =
    [
        ("inflation", AssumptionKeys.Inflation), ("safeReturn", AssumptionKeys.RiskFreeNet), ("fixedIncome", AssumptionKeys.ReturnPrefix + "fi"),
        ("certificate", AssumptionKeys.Certificate), ("schoolFees", AssumptionKeys.SchoolFees),
        .. new[] { 91, 182, 273, 364 }.Select(days => ($"bill{days}", $"{AssumptionKeys.BillPrefix}{days}")),
        .. new[] { "usd", "eur", "sar", "aed", "kwd" }.Select(currency => (currency, AssumptionKeys.CurrencyPrefix + currency)),
    ];

    /// <summary>One the admin has not set is left out, never sent as zero.</summary>
    public static IReadOnlyDictionary<string, RateDto> Of(AssumptionSet set) =>
        Known.Where(x => set.Dated.ContainsKey(x.Key)).ToDictionary(x => x.Name, x => new RateDto(set.Dated[x.Key].Value, set.Dated[x.Key].AsOf));
}
