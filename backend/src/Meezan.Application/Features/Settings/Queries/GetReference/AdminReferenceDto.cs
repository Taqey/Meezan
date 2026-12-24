namespace Meezan.Application.Features.Settings.Queries.GetReference;

/// <summary>The numbers every plan and calculator starts from.</summary>
public sealed record AdminReferenceDto(IReadOnlyList<AdminAssumptionDto> Assumptions, IReadOnlyList<AdminGoldDto> Gold);
