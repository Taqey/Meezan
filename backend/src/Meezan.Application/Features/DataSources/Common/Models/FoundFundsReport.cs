using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Models;

/// <param name="ToRemember">What changed since the last check, to be stored.</param>
/// <param name="Reported">Codes that are reported now, for the first time.</param>
/// <param name="Notes">One line for each of them.</param>
/// <param name="Waiting">Reported before, and nobody has decided yet.</param>
public sealed record FoundFundsReport(IReadOnlyList<FoundFund> ToRemember, IReadOnlyList<string> Reported, IReadOnlyList<string> Notes, int Waiting);
