namespace Meezan.Application.V1.Contracts.Assistant;

public sealed record AssistantDto(
    NextStepDto Step,
    IReadOnlyList<PathItemDto> Path,
    decimal SavingsTotal);
