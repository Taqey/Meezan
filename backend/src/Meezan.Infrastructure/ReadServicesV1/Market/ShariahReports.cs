using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Domain.Market;
using Meezan.Infrastructure.NoSqlV1.Documents;
using Meezan.Infrastructure.ReadServicesV1.Market.Rows;
using System.Text.Json;

namespace Meezan.Infrastructure.ReadServicesV1.Market;

internal static class ShariahReports
{
    public static ShariahReportDto Build(VerdictRow verdict, IReadOnlyList<OpinionRow> opinions, IReadOnlyList<ShariahStandardResult> standards) => verdict.HasBoard == true ? OfBoard(verdict) : new(
        verdict.State ?? ShariahState.Unknown,
        Deciders(verdict, opinions),
        false,
        [.. standards.Select(s => new ShariahStandardDto(s.Key, Result(s.Result), (decimal?)s.MaxIncome, (decimal?)s.MaxDebt))],
        [.. opinions.Select(o => new ShariahOpinionDto(Name(o.Source), o.State, o.Note))],
        verdict.ActivityOk,
        verdict.ProhibitedIncomePct,
        verdict.InterestDebtPct);

    /// <summary>The company's own board settles it, so nobody else's opinion or standard is shown.</summary>
    private static ShariahReportDto OfBoard(VerdictRow verdict) => new(verdict.State ?? ShariahState.Compliant, [], true, [], []);

    /// <summary>The sources that said compliant, or the standards when no source did.</summary>
    private static List<string> Deciders(VerdictRow verdict, IReadOnlyList<OpinionRow> opinions)
    {
        var keys = JsonSerializer.Deserialize<List<string>>(verdict.DecidedBy ?? "[]")!;
        var sources = keys.Where(key => opinions.Any(o => o.Source == key)).ToList();
        return (sources.Count > 0 ? sources : keys).ConvertAll(Name);
    }

    private static StandardResult Result(string result) => result switch { "pass" => StandardResult.Pass, "fail" => StandardResult.Fail, _ => StandardResult.NoData };

    private static string Name(string key) => Messages.Find($"Source_{key}") ?? Messages.Find($"Standard_{key}") ?? key;
}
