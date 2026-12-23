namespace Meezan.Infrastructure.ReadServicesV1.Account;

internal sealed class ExportedRow
{
    public DateOnly SpentOn { get; init; }
    public string Category { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string? Note { get; init; }
}
