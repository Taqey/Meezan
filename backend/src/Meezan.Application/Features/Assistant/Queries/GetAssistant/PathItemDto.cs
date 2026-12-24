using Meezan.Domain.Enums.Assistant;

namespace Meezan.Application.Features.Assistant.Queries.GetAssistant;

public sealed record PathItemDto(
    PathCode Code,
    PathState State,
    decimal? Amount = null,
    decimal? Target = null,
    bool? HasHighDebt = null,
    RiskBand? Band = null,
    bool? Started = null,
    bool? IsMonthDone = null);
