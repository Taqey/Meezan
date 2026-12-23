namespace Meezan.Domain.Money.Rules;

public sealed record NextStepResult(
    StepCode Code,
    decimal? Amount = null,
    string? Name = null,
    double? Rate = null,
    DateOnly? On = null,
    decimal? SavingsExpected = null,
    decimal? SavingsTarget = null);
