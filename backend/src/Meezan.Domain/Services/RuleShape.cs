namespace Meezan.Domain.Services;

public sealed class RuleShape
{
    public string[] Keywords { get; set; } = [];
    public string Field { get; set; } = "name";
    public string? RuleType { get; set; }
}
