namespace Meezan.Application.V1.Contracts.Market;

public sealed record FundCategoryDto(
    string Slug,
    string Name,
    int Count,
    int ShariahCount,
    string? Parent = null,
    string? Note = null);
