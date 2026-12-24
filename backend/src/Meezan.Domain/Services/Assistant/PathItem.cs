using Meezan.Domain.Enums.Assistant;

namespace Meezan.Domain.Services.Assistant;

/// <param name="IsMonthDone">This month's part is done.</param>
public sealed record PathItem(
    PathCode Code,
    PathState State,
    decimal? Amount = null,
    decimal? Target = null,
    bool? HasHighDebt = null,
    RiskBand? Band = null,
    bool? Started = null,
    bool? IsMonthDone = null);
