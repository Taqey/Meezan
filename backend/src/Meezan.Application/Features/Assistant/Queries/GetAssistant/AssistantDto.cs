using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Assistant.Queries.GetAssistant;

public sealed record AssistantDto(
    NextStepDto Step,
    IReadOnlyList<PathItemDto> Path,
    decimal SavingsTotal);
