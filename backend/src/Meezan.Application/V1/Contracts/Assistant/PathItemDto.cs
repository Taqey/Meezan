using Meezan.Domain.Assistant.Rules;

namespace Meezan.Application.V1.Contracts.Assistant;

public sealed record PathItemDto(
    PathCode Code,
    PathState State,
    decimal? Amount = null,
    decimal? Target = null,
    bool? HasHighDebt = null,
    RiskBand? Band = null,
    bool? Started = null);
