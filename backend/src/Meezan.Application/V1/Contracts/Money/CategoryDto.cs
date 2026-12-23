namespace Meezan.Application.V1.Contracts.Money;

public sealed record CategoryDto(
    int Id,
    string Slug,
    string Name,
    bool IsEssential,
    int? ParentId = null,
    IReadOnlyList<string>? Keywords = null);
