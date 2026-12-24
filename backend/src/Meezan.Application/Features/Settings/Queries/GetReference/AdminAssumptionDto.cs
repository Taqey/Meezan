namespace Meezan.Application.Features.Settings.Queries.GetReference;

/// <param name="Value">Percent points a year.</param>
public sealed record AdminAssumptionDto(string Key, decimal Value, DateOnly AsOf, DateTime UpdatedAt, string? Source, string? UpdatedBy);
