namespace Meezan.Domain.Assistant.Rules;

public sealed record PathItem(
    PathCode Code,
    PathState State,
    decimal? Amount = null,
    decimal? Target = null,
    bool? HasHighDebt = null,
    RiskBand? Band = null,
    bool? Started = null);
