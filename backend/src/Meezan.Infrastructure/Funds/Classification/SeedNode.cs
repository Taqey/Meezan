namespace Meezan.Infrastructure.Funds.Classification;

public sealed record SeedNode(
    string Slug,
    string NameAr,
    string NameEn,
    int Level,
    string? ParentSlug,
    int DisplayOrder,
    bool IsVisible,
    bool RequiresChildSelection,
    string ChildrenLabelAr,
    string ChildrenLabelEn,
    string AutoRuleJson);
