namespace Meezan.Application.Features.Funds.Common.Dtos;

public sealed record FundCategoryDto(
    string Slug,
    string Name,
    int Count,
    int ShariahCount,
    string? Parent = null,
    string? Note = null);
