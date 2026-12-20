namespace Meezan.Domain.Services;

public sealed class AutoCategoryRule
{
    public string[] Keywords { get; set; } = [];
    public string Field { get; set; } = "name"; // name, description, strategy, type, all
    public string? RuleType { get; set; }        // "islamic", "active", null for keyword match
}
