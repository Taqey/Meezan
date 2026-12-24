using Meezan.Domain.Assistant.Rules;

namespace Meezan.Application.Features.Assistant.Queries.GetAssistant;

public sealed record PathItemDto(
    PathCode Code,
    PathState State,
    decimal? Amount = null,
    decimal? Target = null,
    bool? HasHighDebt = null,
    RiskBand? Band = null,
    bool? Started = null);
