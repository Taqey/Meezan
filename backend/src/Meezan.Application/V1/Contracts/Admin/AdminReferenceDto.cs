namespace Meezan.Application.V1.Contracts.Admin;

/// <summary>The numbers every plan and calculator starts from.</summary>
public sealed record AdminReferenceDto(IReadOnlyList<AdminAssumptionDto> Assumptions, IReadOnlyList<AdminGoldDto> Gold);
