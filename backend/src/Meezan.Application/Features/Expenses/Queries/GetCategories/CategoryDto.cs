namespace Meezan.Application.Features.Expenses.Queries.GetCategories;

public sealed record CategoryDto(
    int Id,
    string Slug,
    string Name,
    bool IsEssential,
    int? ParentId = null,
    IReadOnlyList<string>? Keywords = null);
