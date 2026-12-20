namespace Meezan.Domain.Services;

public sealed record DefaultCategory(
    string Slug,
    string NameAr,
    string NameEn,
    string AutoRuleJson,
    int DisplayOrder);
