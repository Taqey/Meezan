namespace Meezan.Domain.Entities.Assistant;

/// <summary>A number the calculations start from (inflation, expected returns), editable by the admin.</summary>
public sealed class Assumption
{
    public required string Key { get; set; }
    public decimal Value { get; set; }
    public DateOnly AsOf { get; set; }
    public string? Source { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
